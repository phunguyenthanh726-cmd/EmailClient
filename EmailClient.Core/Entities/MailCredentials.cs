namespace EmailClient.Entities;

/// <summary>Thông tin xác thực dùng trong phiên hiện tại. Không ghi mật khẩu vào log.</summary>
public sealed class MailCredentials(string email, string appPassword)
{
    public string Email { get; } = email.Trim();
    internal string AppPassword { get; } = appPassword.Trim();
}
