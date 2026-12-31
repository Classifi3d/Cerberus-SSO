using Application.Abstraction;
using Application.Abstraction.CQRS;
using Application.Abstraction.Services;
using Application.DTOs;
using Application.Email.Abstraction;
using CSharpFunctionalExtensions;
using Domain.Entities.User;
using Microsoft.Extensions.Configuration;

namespace Application.CommandsAndQueries.Users;

public sealed record VerifySignUpCommand(VerifySignUpRequestDTO VerifySignUpRequestDto) : ICommand<VerifySignUpResponseDTO>;

public sealed class VerifySignUpCommandHandler : ICommandHandler<VerifySignUpCommand, VerifySignUpResponseDTO>
{
    private static readonly string _invalidCodeResponseMessage = "Invalid or expired verification code.";
    private readonly int _maxVerificationAttempts;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ISecurityService _securityService;
    private readonly IEmailService _emailService;
    private readonly UserMapper _mapper;


    public VerifySignUpCommandHandler(
        IUnitOfWork unitOfWork,
        ISecurityService securityService,
        IEmailService emailService,
        UserMapper mapper,
        IConfiguration configuration)

    {
        _unitOfWork = unitOfWork;
        _securityService = securityService;
        _emailService = emailService;
        _mapper = mapper;
        _maxVerificationAttempts = configuration.GetValue<int>(
            "Sso:UserPolicies:SignUp:MaxVerificationAttempts");
    }

    public async Task<Result<VerifySignUpResponseDTO>> Handle(VerifySignUpCommand request, CancellationToken cancellationToken)
    {
        var normalizedEmail = request.VerifySignUpRequestDto.Email.Trim().ToLowerInvariant();
        DateTimeOffset now = DateTimeOffset.UtcNow;

        var pendingUser = await _unitOfWork.Repository<PendingUser>()
            .GetByPropertyAsync(u => u.Email, normalizedEmail, cancellationToken);

        if (pendingUser is null)
        {
            return Result.Failure<VerifySignUpResponseDTO>(_invalidCodeResponseMessage);
        }

        if (pendingUser.AttemptCount >= _maxVerificationAttempts ||
            pendingUser.ExpiresAt <= now)
        {
            return Result.Failure<VerifySignUpResponseDTO>(_invalidCodeResponseMessage);
        }

        if (!_securityService.CheckVerificationCode(request.VerifySignUpRequestDto.TotpDigitCode, pendingUser.VerificationCode))
        {
            pendingUser.IncrementAttemptCount();
            _unitOfWork.Repository<PendingUser>().Update(pendingUser);
            await _unitOfWork.SaveChangesAsync();
            return Result.Failure<VerifySignUpResponseDTO>(_invalidCodeResponseMessage);
        }

        var user = _mapper.ToEntity(pendingUser);

        await _unitOfWork.Repository<User>().AddAsync(user, cancellationToken);
        _unitOfWork.Repository<PendingUser>().Delete(pendingUser);
        _unitOfWork.AddOutboxEvent(_mapper.ToUpsertEvent(user));
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        await _emailService.SendWelcomeEmailAsync(user.Email, cancellationToken);

        return Result.Success(new VerifySignUpResponseDTO { Message = "YEY" });
    }

}
