using System.Diagnostics;
using EmailClient.Entities;

namespace EmailClient.UI;

/// <summary>
/// Hàm tiện ích bọc mọi tác vụ bất đồng bộ (<c>async</c>) được gọi từ các Form WinForms:
/// tự động hủy yêu cầu khi người dùng đóng Form, chặn lỗi ngoài dự kiến và hiển thị
/// thông báo bằng <c>AntdUI.Message</c>.
/// </summary>
internal static class MailOperation
{
    /// <summary>
    /// Thực thi một tác vụ trả về <see cref="MailResult"/> (không kèm dữ liệu) và báo kết quả trên giao diện.
    /// </summary>
    /// <param name="owner">Form đã khởi tạo thao tác (dùng để theo dõi sự kiện đóng form và hiện thông báo lỗi).</param>
    /// <param name="operation">Hàm bất đồng bộ nhận <see cref="CancellationToken"/> và trả về <see cref="MailResult"/>.</param>
    /// <param name="successMessage">Thông báo thành công muốn hiện (tùy chọn).</param>
    /// <param name="successOwner">Form đích để hiện thông báo thành công (hữu ích khi form con sắp đóng sau khi gửi thư).</param>
    /// <returns><c>true</c> nếu thao tác hoàn tất thành công và form chưa bị đóng.</returns>
    public static async Task<bool> RunAsync(
        Form owner,
        Func<CancellationToken, Task<MailResult>> operation,
        string? successMessage = null,
        Form? successOwner = null)
    {
        // Tái sử dụng phiên bản generic RunAsync<bool> để tránh lặp lại cùng một logic xử lý lỗi/hủy.
        var (succeeded, _) = await RunAsync(
            owner,
            async token =>
            {
                var result = await operation(token);
                return result.IsSuccess
                    ? MailResult<bool>.Success(true)
                    : MailResult<bool>.Failure(result.ErrorMessage);
            },
            successMessage,
            successOwner);

        return succeeded;
    }

    /// <summary>
    /// Thực thi một tác vụ bất đồng bộ trả về <see cref="MailResult{T}"/> (có kèm dữ liệu),
    /// tự hủy qua <see cref="CancellationToken"/> khi form đóng và hiện thông báo thành công/cảnh báo/lỗi.
    /// </summary>
    /// <typeparam name="T">Kiểu dữ liệu trả về khi thao tác thành công.</typeparam>
    /// <param name="owner">Form khởi tạo thao tác.</param>
    /// <param name="operation">Hàm bất đồng bộ thực thi nghiệp vụ (gọi xuống <c>EmailService</c>).</param>
    /// <param name="successMessage">Lời nhắn hiển thị khi thành công và không có cảnh báo (tùy chọn).</param>
    /// <param name="successOwner">Form đích dùng để hiện thông báo thành công/cảnh báo nếu <paramref name="owner"/> sắp đóng.</param>
    /// <returns>Cặp giá trị gồm cờ <c>Succeeded</c> và dữ liệu <c>Value</c> trả về.</returns>
    public static async Task<(bool Succeeded, T? Value)> RunAsync<T>(
        Form owner,
        Func<CancellationToken, Task<MailResult<T>>> operation,
        string? successMessage = null,
        Form? successOwner = null)
    {
        using var cancellation = new CancellationTokenSource();

        // Hàm cục bộ tự động phát tín hiệu hủy ngay khi người dùng đóng form.
        void CancelOnClose(object? sender, FormClosedEventArgs e) => cancellation.Cancel();

        owner.FormClosed += CancelOnClose;
        try
        {
            var result = await operation(cancellation.Token);

            // Nếu form đã bị đóng hoặc yêu cầu đã bị hủy trong lúc chờ mạng thì bỏ qua, không cập nhật UI nữa.
            if (cancellation.IsCancellationRequested || owner.IsDisposed)
            {
                return (false, default);
            }

            if (!result.IsSuccess)
            {
                AntdUI.Message.error(owner, result.ErrorMessage);
                return (false, default);
            }

            // Ưu tiên hiện thông báo thành công trên successOwner nếu form đó còn mở (ví dụ MainForm khi đóng ComposeMailForm).
            Form target = successOwner is { IsDisposed: false } ? successOwner : owner;
            if (result.HasWarning)
            {
                AntdUI.Message.warn(target, result.WarningMessage!);
            }
            else if (!string.IsNullOrWhiteSpace(successMessage))
            {
                AntdUI.Message.success(target, successMessage);
            }

            return (true, result.Value);
        }
        catch (OperationCanceledException) when (cancellation.IsCancellationRequested)
        {
            // Bỏ qua êm ái khi chính người dùng đóng form làm hủy tác vụ.
            return (false, default);
        }
        catch (Exception ex)
        {
            // Chỉ ghi tên loại ngoại lệ vào Debug; tuyệt đối không in nội dung thư hay mật khẩu.
            Debug.WriteLine(ex.GetType().Name);
            if (!owner.IsDisposed && !cancellation.IsCancellationRequested)
            {
                AntdUI.Message.error(owner, "Đã xảy ra lỗi ngoài dự kiến. Vui lòng kiểm tra lại.");
            }

            return (false, default);
        }
        finally
        {
            // Luôn gỡ đăng ký sự kiện để tránh rò rỉ bộ nhớ tham chiếu giữ Form không thu hồi được.
            owner.FormClosed -= CancelOnClose;
        }
    }
}
