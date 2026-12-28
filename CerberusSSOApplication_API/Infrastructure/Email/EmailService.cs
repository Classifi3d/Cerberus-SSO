using Application.Email.Abstraction;
using Application.Email.Contracts;

namespace Infrastructure.Email;

public class EmailService : IEmailService
{
    private readonly IEmailEventProducer _producer;

    public EmailService(IEmailEventProducer producer)
    {
        _producer = producer;
    }

    public Task SendSignUpVerificationEmailAsync(string toEmail, string verificationCode, TimeSpan expiresIn, CancellationToken cancellationToken)
    {
        var emailEvent = new EmailMessageEvent
        {
            RecipientEmail = toEmail,
            RecipientName = toEmail,
            Subject = "Verify your email address",
            TemplateName = "ValidateSignUpTemplate",
            TemplatePayload = new Dictionary<string, string>
            {
                ["Email"] = toEmail,
                ["VerificationCode"] = verificationCode,
                ["CodeExpiryMinutes"] = ((int)expiresIn.TotalMinutes).ToString(),
                ["Year"] = DateTime.UtcNow.Year.ToString()
            }
        };

        return _producer.QueueEmailEventAsync(emailEvent, cancellationToken);
    }

    public Task SendWelcomeEmailAsync(string toEmail, CancellationToken cancellationToken)
    {
        var emailEvent = new EmailMessageEvent
        {
            RecipientEmail = toEmail,
            RecipientName = toEmail,
            Subject = "Welcome to Cerberus",
            TemplateName = "WelcomeTemplate",
            TemplatePayload = new Dictionary<string, string>()
        };

        return _producer.QueueEmailEventAsync(emailEvent, cancellationToken);
    }
}
