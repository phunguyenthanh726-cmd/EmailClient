using EmailClient.Entities;

namespace EmailClient.Validators;

internal static class InboxRequestValidator
{
    public const int MinMessageLimit = 1;
    public const int MaxMessageLimit = 200;

    public static MailResult ValidateLimit(int maxMessageCount)
    {
        return maxMessageCount is < MinMessageLimit or > MaxMessageLimit
            ? MailResult.Failure($"Số thư tải phải nằm trong khoảng từ {MinMessageLimit} đến {MaxMessageLimit}.")
            : MailResult.Success;
    }

    public static MailResult ValidateReference(
        ReceiveProtocol activeProtocol,
        MailMessageReference? reference,
        Guid? activeSessionId = null)
    {
        if (reference is null)
        {
            return MailResult.Failure("Không xác định được thư cần mở. Vui lòng nhấn Làm mới.");
        }

        if (activeSessionId.HasValue && reference.SessionId != activeSessionId.Value)
        {
            return MailResult.Failure("Thư đã chọn không thuộc phiên đăng nhập hiện tại. Vui lòng nhấn Làm mới.");
        }

        if (reference.Protocol != activeProtocol)
        {
            return MailResult.Failure("Thư đã chọn không thuộc giao thức của phiên hiện tại. Vui lòng nhấn Làm mới.");
        }

        if (reference.Protocol == ReceiveProtocol.Imap)
        {
            if (reference.Imap is null || reference.Imap.Uid == 0 || reference.Imap.UidValidity == 0)
            {
                return MailResult.Failure("Mã định danh IMAP của thư không hợp lệ. Vui lòng nhấn Làm mới.");
            }

            return MailResult.Success;
        }

        return string.IsNullOrWhiteSpace(reference.Pop3Uid)
            ? MailResult.Failure("Mã định danh POP3 của thư không hợp lệ. Vui lòng nhấn Làm mới.")
            : MailResult.Success;
    }
}
