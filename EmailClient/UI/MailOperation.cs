using System.Diagnostics;
using EmailClient.Entities;

namespace EmailClient.UI;

/// <summary>Hiển thị kết quả trên form khởi tạo thao tác và hủy yêu cầu khi đóng form.</summary>
internal static class MailOperation
{
    public static async Task<bool> RunAsync(
        Form owner,
        Func<CancellationToken, Task<MailResult>> operation,
        string? successMessage = null,
        Form? successOwner = null)
    {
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

    public static async Task<(bool Succeeded, T? Value)> RunAsync<T>(
        Form owner,
        Func<CancellationToken, Task<MailResult<T>>> operation,
        string? successMessage = null,
        Form? successOwner = null)
    {
        using var cancellation = new CancellationTokenSource();
        void CancelOnClose(object? sender, FormClosedEventArgs e) => cancellation.Cancel();

        owner.FormClosed += CancelOnClose;
        try
        {
            var result = await operation(cancellation.Token);
            if (cancellation.IsCancellationRequested || owner.IsDisposed)
            {
                return (false, default);
            }

            if (!result.IsSuccess)
            {
                AntdUI.Message.error(owner, result.ErrorMessage);
                return (false, default);
            }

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
            return (false, default);
        }
        catch (Exception ex)
        {
            // Không ghi nội dung thư hoặc thông tin xác thực trong thông báo ngoại lệ.
            Debug.WriteLine(ex.GetType().Name);
            if (!owner.IsDisposed && !cancellation.IsCancellationRequested)
            {
                AntdUI.Message.error(owner, "Đã xảy ra lỗi ngoài dự kiến. Vui lòng kiểm tra lại.");
            }

            return (false, default);
        }
        finally
        {
            owner.FormClosed -= CancelOnClose;
        }
    }
}
