using Application.Email.Abstraction;
using Application.Email.Contracts;
using Microsoft.Extensions.Configuration;

namespace Infrastructure.Email;

public class EmailService : IEmailService
{
    private readonly IEmailEventProducer _producer;
    private readonly IConfiguration _configuration;

    public EmailService(IEmailEventProducer producer, IConfiguration configuration)
    {
        _producer = producer;
        _configuration = configuration;
    }

    public Task SendSignUpVerificationEmailAsync(string toEmail, string verificationCode, TimeSpan expiresIn, CancellationToken cancellationToken)
    {
        var expiryMinutes = (int)expiresIn.TotalMinutes;

        var emailEvent = new EmailMessageEvent
        {
            RecipientEmail = toEmail,
            RecipientName = toEmail,
            Subject = $"{verificationCode} is your Cerberus verification code",
            TemplateName = "ValidateSignUpTemplate",
            PlainTextBody =
                "Verify your email address\n" +
                "\n" +
                "Thanks for signing up. Enter this code to confirm that\n" +
                $"{toEmail} belongs to you and activate your account.\n" +
                "\n" +
                $"{verificationCode}\n" +
                "\n" +
                $"This code expires in {expiryMinutes} minutes.\n" +
                "\n" +
                "Never share this code with anyone - Cerberus will never ask for it.\n" +
                "\n" +
                "Didn't request this? Someone may have entered your email address by\n" +
                "mistake. You can ignore this message - no account will be created\n" +
                "without this code.\n",
            TemplatePayload = new Dictionary<string, string>
            {
                ["Email"] = toEmail,
                ["VerificationCode"] = verificationCode,
                ["CodeExpiryMinutes"] = expiryMinutes.ToString(),
                ["Year"] = DateTime.UtcNow.Year.ToString()
            }
        };

        return _producer.QueueEmailEventAsync(emailEvent, cancellationToken);
    }

    public Task SendWelcomeEmailAsync(string toEmail, CancellationToken cancellationToken)
    {
        var accountUrl = _configuration["OAuth:LoginUrl"] ?? string.Empty;

        var emailEvent = new EmailMessageEvent
        {
            RecipientEmail = toEmail,
            RecipientName = toEmail,
            Subject = "Welcome to Cerberus",
            TemplateName = "WelcomeTemplate",
            TemplatePayload = new Dictionary<string, string>
            {
                ["ActionUrl"] = accountUrl,
                ["Year"] = DateTime.UtcNow.Year.ToString()
            }
        };

        return _producer.QueueEmailEventAsync(emailEvent, cancellationToken);
    }
}
