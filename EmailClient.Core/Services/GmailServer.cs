using EmailClient.Entities;
using MailKit.Security;

namespace EmailClient.Services;

/// <summary>Thông số cố định dùng chung cho màn hình đăng nhập và MailKit.</summary>
public sealed record GmailServer(string Host, int Port, SecureSocketOptions Security)
{
    public static GmailServer Smtp { get; } = new("smtp.gmail.com", 587, SecureSocketOptions.StartTls);
    public static GmailServer Imap { get; } = new("imap.gmail.com", 993, SecureSocketOptions.SslOnConnect);
    public static GmailServer Pop3 { get; } = new("pop.gmail.com", 995, SecureSocketOptions.SslOnConnect);

    public static GmailServer ForReceive(ReceiveProtocol protocol) =>
        protocol == ReceiveProtocol.Pop3 ? Pop3 : Imap;
}
