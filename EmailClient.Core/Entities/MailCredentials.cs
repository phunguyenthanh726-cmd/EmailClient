namespace EmailClient.Entities;

/// <summary>
/// Lưu thông tin đăng nhập Gmail của người dùng cho phiên làm việc hiện tại.
/// </summary>
/// <remarks>
/// Lớp dùng cú pháp <b>primary constructor</b> của C# để nhận trực tiếp <paramref name="email"/>
/// và <paramref name="appPassword"/>, đồng thời tự động cắt khoảng trắng thừa ở hai đầu bằng <c>.Trim()</c>.
/// Tuyệt đối không ghi mật khẩu vào tệp log hay thông báo lỗi; dùng Mật khẩu ứng dụng (App Password) của Google
/// thay cho mật khẩu tài khoản chính.
/// </remarks>
/// <param name="email">Địa chỉ Gmail dùng để đăng nhập và làm địa chỉ người gửi.</param>
/// <param name="appPassword">Mật khẩu ứng dụng (App Password) 16 ký tự do Google cấp.</param>
public sealed class MailCredentials(string email, string appPassword)
{
    /// <summary>Địa chỉ email đăng nhập đã được loại bỏ khoảng trắng thừa hai đầu.</summary>
    public string Email { get; } = email.Trim();

    /// <summary>
    /// Mật khẩu ứng dụng đã cắt khoảng trắng thừa.
    /// Đặt mức <c>internal</c> để tầng giao diện (<c>EmailClient</c>) không vô tình đọc hoặc in ra mật khẩu.
    /// </summary>
    internal string AppPassword { get; } = appPassword.Trim();
}
