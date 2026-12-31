using Application.Abstraction;
using Application.Abstraction.CQRS;
using Application.Abstraction.Services;
using Application.DTOs;
using Application.Email.Abstraction;
using CSharpFunctionalExtensions;
using Domain.Entities.User;
using Microsoft.Extensions.Configuration;

namespace Application.CommandsAndQueries.Users;

public sealed record InitiateSignUpCommand(InitiateSignUpRequestDTO initiateSignUpRequestDto) : ICommand<InitiateSignUpResponseDTO>;

public sealed class InitiateSignUpCommandHandler : ICommandHandler<InitiateSignUpCommand, InitiateSignUpResponseDTO>
{
    private static readonly string _responseMessage = "If this email is eligible for registration, a verification code has been sent.";

    private readonly TimeSpan _verificationCodeLifespan;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ISecurityService _securityService;
    private readonly IEmailService _emailService;
    public InitiateSignUpCommandHandler(
    IUnitOfWork unitOfWork,
    ISecurityService securityService,
    IEmailService emailService,
    IConfiguration configuration)
    {
        _unitOfWork = unitOfWork;
        _securityService = securityService;
        _emailService = emailService;
        _verificationCodeLifespan = configuration.GetValue<TimeSpan>(
            "Sso:UserPolicies:SignUp:VerificationCodeLifespan");
    }

    public async Task<Result<InitiateSignUpResponseDTO>> Handle(InitiateSignUpCommand request, CancellationToken cancellationToken)
    {
        var normalizedEmail = request.initiateSignUpRequestDto.Email.Trim().ToLowerInvariant();
        DateTimeOffset now = DateTimeOffset.UtcNow;
        DateTimeOffset expiresAt = now.Add(_verificationCodeLifespan);

        var activeUser = await _unitOfWork.Repository<User>()
            .GetByPropertyAsync(u => u.Email, normalizedEmail, cancellationToken);

        if (activeUser is not null)
        {
            return Result.Success(new InitiateSignUpResponseDTO { Message = _responseMessage, ExpiresAt = expiresAt });
        }

        var hashedPassword = _securityService.HashPassword(request.initiateSignUpRequestDto.Password);

        (var verificationCode, var hasnedVerificationCodes) = _securityService.GenerateVerificationCode();

        var existingPendingUser = await _unitOfWork.Repository<PendingUser>()
            .GetByPropertyAsync(u => u.Email, normalizedEmail, cancellationToken);

        if (existingPendingUser is null)
        {
            var toBeAddedPendingUser = PendingUser.Create(normalizedEmail, hashedPassword, verificationCode, now, expiresAt);
            await _unitOfWork.Repository<PendingUser>().AddAsync(toBeAddedPendingUser, cancellationToken);
        }
        else
        {
            existingPendingUser.RefreshChallange(hashedPassword, hashedPassword, now, expiresAt);
            _unitOfWork.Repository<PendingUser>().Update(existingPendingUser);
        }

        await _emailService.SendSignUpVerificationEmailAsync(normalizedEmail, verificationCode, _verificationCodeLifespan, cancellationToken);

        return Result.Success(new InitiateSignUpResponseDTO { Message = _responseMessage, ExpiresAt = expiresAt });

    }
}
