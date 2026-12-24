namespace EmailClient.Entities;

/// <summary>Dữ liệu tệp đính kèm đã giải mã sẵn trong bộ nhớ sau khi ngắt kết nối máy chủ.</summary>
public sealed class MailAttachment
{
    public required string FileName { get; init; }
    public required string ContentType { get; init; }
    public required byte[] Content { get; init; }
    public long SizeBytes => Content.LongLength;
}
