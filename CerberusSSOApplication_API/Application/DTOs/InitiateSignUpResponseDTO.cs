namespace Application.DTOs;

public class InitiateSignUpResponseDTO
{
    public string Message { get; set; } = string.Empty;
    public DateTimeOffset ExpiresAt { get; set; }
}
