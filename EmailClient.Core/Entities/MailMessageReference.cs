namespace EmailClient.Entities;

/// <summary>
/// Khóa định danh ổn định của một thư trên máy chủ: IMAP dùng cặp UID + UIDVALIDITY, còn POP3 dùng UIDL.
/// </summary>
/// <remarks>
/// Lớp áp dụng mẫu <b>Factory Method</b> (constructor để <c>private</c>, chỉ tạo qua
/// <see cref="ForImap"/> hoặc <see cref="ForPop3"/>) để đảm bảo một đối tượng không bao giờ
/// chứa lẫn lộn thông tin của cả hai giao thức cùng lúc.
/// Tuyệt đối không dùng chỉ số dòng trên giao diện làm khóa vì thứ tự thư có thể đổi khi có thư mới.
/// </remarks>
public sealed record MailMessageReference
{
    /// <summary>
    /// Constructor riêng tư dùng nội bộ để bảo đảm dữ liệu IMAP và POP3 luôn tách biệt đúng quy tắc.
    /// </summary>
    /// <param name="protocol">Giao thức mà thư này thuộc về (IMAP hoặc POP3).</param>
    /// <param name="imap">Thông tin định danh IMAP (chỉ khác <c>null</c> khi giao thức là IMAP).</param>
    /// <param name="pop3Uid">Chuỗi UIDL của POP3 (chỉ khác <c>null</c> khi giao thức là POP3).</param>
    /// <param name="sessionId">Mã phiên đăng nhập đã tải danh sách chứa thư này (nếu có).</param>
    private MailMessageReference(
        ReceiveProtocol protocol,
        ImapMessageReference? imap,
        string? pop3Uid,
        Guid? sessionId)
    {
        Protocol = protocol;
        Imap = imap;
        Pop3Uid = pop3Uid;
        SessionId = sessionId;
    }

    /// <summary>Giao thức nhận thư tương ứng với tham chiếu này.</summary>
    public ReceiveProtocol Protocol { get; }

    /// <summary>Bộ khóa UID và UIDVALIDITY nếu đây là thư IMAP; ngược lại là <c>null</c>.</summary>
    public ImapMessageReference? Imap { get; }

    /// <summary>Chuỗi định danh UIDL trên máy chủ nếu đây là thư POP3; ngược lại là <c>null</c>.</summary>
    public string? Pop3Uid { get; }

    /// <summary>Mã phiên đăng nhập đã phát hành tham chiếu này, dùng để chống mở chéo phiên.</summary>
    public Guid? SessionId { get; }

    /// <summary>
    /// Tạo tham chiếu định danh cho một thư lấy từ máy chủ IMAP.
    /// </summary>
    /// <param name="uid">UID của thư trong thư mục hiện tại.</param>
    /// <param name="uidValidity">UIDVALIDITY của thư mục tại thời điểm quét danh sách.</param>
    /// <param name="sessionId">Mã phiên đăng nhập gắn kèm (có thể để <c>null</c> rồi bổ sung sau bằng <see cref="WithSession"/>).</param>
    /// <returns>Đối tượng <see cref="MailMessageReference"/> dành cho giao thức IMAP.</returns>
    public static MailMessageReference ForImap(uint uid, uint uidValidity, Guid? sessionId = null)
        => new(ReceiveProtocol.Imap, new ImapMessageReference(uid, uidValidity), null, sessionId);

    /// <summary>
    /// Tạo tham chiếu định danh cho một thư lấy từ máy chủ POP3.
    /// </summary>
    /// <param name="uid">Chuỗi UIDL do máy chủ POP3 cấp (không được rỗng hoặc chỉ toàn khoảng trắng).</param>
    /// <param name="sessionId">Mã phiên đăng nhập gắn kèm (nếu có).</param>
    /// <returns>Đối tượng <see cref="MailMessageReference"/> dành cho giao thức POP3.</returns>
    public static MailMessageReference ForPop3(string uid, Guid? sessionId = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(uid);
        return new(ReceiveProtocol.Pop3, null, uid.Trim(), sessionId);
    }

    /// <summary>
    /// Trả về một bản sao của tham chiếu hiện tại nhưng được gắn thêm mã phiên đăng nhập.
    /// </summary>
    /// <param name="sessionId">Mã phiên đăng nhập đang hoạt động.</param>
    /// <returns>Bản sao <see cref="MailMessageReference"/> mới có <see cref="SessionId"/> bằng <paramref name="sessionId"/>.</returns>
    public MailMessageReference WithSession(Guid sessionId)
        => new(Protocol, Imap, Pop3Uid, sessionId);
}
