namespace EmailClient.Entities;

/// <summary>
/// Thông tin tóm tắt của một thư dùng để hiển thị từng dòng trong danh sách hộp thư đến.
/// </summary>
public sealed class MailSummary
{
    /// <summary>Khóa định danh ổn định để tải đúng thư này khi người dùng mở đọc chi tiết.</summary>
    public required MailMessageReference Reference { get; init; }

    /// <summary>Tên và/hoặc địa chỉ email của người gửi đã định dạng để dễ đọc.</summary>
    public string From { get; init; } = string.Empty;

    /// <summary>Tiêu đề thư (có chuỗi mặc định nếu thư gốc không ghi tiêu đề).</summary>
    public string Subject { get; init; } = string.Empty;

    /// <summary>Thời điểm gửi hoặc nhận thư kèm thông tin múi giờ.</summary>
    public DateTimeOffset Date { get; init; }

    /// <summary>
    /// Trạng thái đã đọc của thư: <c>true</c> là đã đọc, <c>false</c> là chưa đọc,
    /// và <c>null</c> khi giao thức không hỗ trợ cờ Seen (ví dụ POP3).
    /// </summary>
    public bool? IsRead { get; init; }
}
