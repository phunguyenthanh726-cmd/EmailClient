using System.Diagnostics;
using EmailClient.Entities;

namespace EmailClient.UI;

/// <summary>Hiển thị kết quả trên form khởi tạo thao tác và hủy yêu cầu khi đóng form.</summary>
internal static class MailOperation
{
    public static async Task<bool> RunAsync(
        Form owner, Func<CancellationToken, Task<MailResult>> operation, string successMessage)
    {
        using var cancellation = new CancellationTokenSource();
        void CancelOnClose(object? sender, FormClosedEventArgs e) => cancellation.Cancel();

        owner.FormClosed += CancelOnClose;
        try
        {
            var result = await operation(cancellation.Token);
            if (cancellation.IsCancellationRequested || owner.IsDisposed)
            {
                return false;
            }

            if (!result.IsSuccess)
            {
                AntdUI.Message.error(owner, result.ErrorMessage);
                return false;
            }

            AntdUI.Message.success(owner, successMessage);
            return true;
        }
        catch (OperationCanceledException) when (cancellation.IsCancellationRequested)
        {
            return false;
        }
        catch (Exception ex)
        {
            // Không ghi nội dung thư hoặc thông tin xác thực trong thông báo ngoại lệ.
            Debug.WriteLine(ex.GetType().Name);
            if (!owner.IsDisposed && !cancellation.IsCancellationRequested)
            {
                AntdUI.Message.error(owner, "Đã xảy ra lỗi ngoài dự kiến. Vui lòng kiểm tra lại.");
            }

            return false;
        }
        finally
        {
            owner.FormClosed -= CancelOnClose;
        }
    }
}
