namespace Application.Email.Abstraction;

public interface IEmailService
{
    Task SendSignUpVerificationEmailAsync(string toEmail, string verificationCode, TimeSpan expiresIn, CancellationToken cancellationToken);

    Task SendWelcomeEmailAsync(string toEmail, CancellationToken cancellationToken);

    //Task SendPasswordResetEmailAsync(string toEmail, string toName, string resetLink, CancellationToken cancellationToken);
}
