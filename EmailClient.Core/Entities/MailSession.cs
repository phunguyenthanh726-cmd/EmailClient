namespace EmailClient.Entities;

/// <summary>Phiên làm việc đã xác thực thành công trên giao diện.</summary>
public sealed class MailSession(MailCredentials credentials, ReceiveProtocol protocol)
{
    public Guid Id { get; } = Guid.NewGuid();
    public MailCredentials Credentials { get; } = credentials;
    public ReceiveProtocol Protocol { get; } = protocol;
}
