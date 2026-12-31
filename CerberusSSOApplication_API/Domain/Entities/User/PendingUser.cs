using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.User;

[Index(nameof(Email), IsUnique = true)]
[Table("PendingUser")]
public class PendingUser
{
    [Key]
    public Guid Id { get; set; }
    [Required]
    [EmailAddress]
    [MaxLength(256)]
    public string Email { get; set; } = string.Empty;
    [Required]
    public string Password { get; set; } = string.Empty;
    [Required]
    public string VerificationCode { get; set; } = string.Empty;
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset ExpiresAt { get; set; }
    public int AttemptCount { get; private set; }

    public static PendingUser Create(
        string email,
        string password,
        string verificationCode,
        DateTimeOffset createdAt,
        DateTimeOffset expiresAt)
    {
        return new PendingUser
        {
            Id = Guid.NewGuid(),
            Email = email,
            Password = password,
            VerificationCode = verificationCode,
            CreatedAt = createdAt,
            ExpiresAt = expiresAt,
            AttemptCount = 0
        };
    }

    public void RefreshChallange(
        string password,
        string verificationCode,
        DateTimeOffset createdAt,
        DateTimeOffset expiresAt)
    {
        Password = password;
        VerificationCode = verificationCode;
        CreatedAt = createdAt;
        ExpiresAt = expiresAt;
        AttemptCount = 0;
    }

    public void IncrementAttemptCount() => AttemptCount++;
}
