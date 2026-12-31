namespace Application.Abstraction.Services;

public interface ISecurityService
{
    public string CreateJSONWebToken(Guid userId);
    public string GenerateEncodedMfaKey();
    public byte[]? GenerateQRCode(string encodedMfaKey, string userEmail);
    public bool CheckMfaTotp(string MfaKey, string TotpCode);
    public string HashPassword(string plainPassword);
    public bool CheckPassword(string plainPassword, string hashPassword);
    public (string verificationCode, string hashedVerificationCode) GenerateVerificationCode();
    public bool CheckVerificationCode(string verificationCode, string hashedVerificationCode);
    public string HashSecret(string plainSecret);
    public bool CheckSecret(string plainSecret, string hashedSecret);

}
