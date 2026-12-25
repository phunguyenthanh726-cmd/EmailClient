namespace EmailClient.Entities;

/// <summary>
/// Đại diện cho một tệp đính kèm đã được giải mã sẵn vào bộ nhớ (RAM).
/// </summary>
/// <remarks>
/// Nhờ lưu trực tiếp mảng byte <see cref="Content"/> ngay khi tải thư, người dùng có thể bấm lưu tệp
/// xuống ổ cứng bất kỳ lúc nào mà không cần giữ kết nối mạng mở với máy chủ Gmail.
/// </remarks>
public sealed class MailAttachment
{
    /// <summary>Tên tệp hiển thị khi liệt kê và làm tên mặc định trong hộp thoại lưu tệp.</summary>
    public required string FileName { get; init; }

    /// <summary>Loại nội dung MIME của tệp (ví dụ: <c>application/pdf</c>, <c>image/png</c>, <c>text/plain</c>).</summary>
    public required string ContentType { get; init; }

    /// <summary>Toàn bộ dữ liệu nhị phân đã giải mã của tệp đính kèm.</summary>
    public required byte[] Content { get; init; }

    /// <summary>Dung lượng tệp tính theo đơn vị byte, lấy từ độ dài mảng <see cref="Content"/>.</summary>
    public long SizeBytes => Content.LongLength;
}
