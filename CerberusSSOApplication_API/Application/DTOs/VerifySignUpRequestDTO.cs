namespace Application.DTOs;

public class VerifySignUpRequestDTO
{
    public string RequestId { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string TotpDigitCode { get; set; } = string.Empty;
}
