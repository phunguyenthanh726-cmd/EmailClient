namespace EmailClient.Services;

/// <summary>Báo hiệu thư không còn tồn tại hoặc UIDVALIDITY đã thay đổi trên máy chủ.</summary>
internal sealed class MailMessageNotFoundException(string message) : Exception(message);
