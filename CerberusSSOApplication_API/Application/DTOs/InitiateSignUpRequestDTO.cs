namespace Application.DTOs;

public class InitiateSignUpRequestDTO
{
    public string RequestId { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}
