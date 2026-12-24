namespace EmailClient.Entities;

public sealed class MailResult
{
    private MailResult(string errorMessage) => ErrorMessage = errorMessage;

    public string ErrorMessage { get; }
    public bool IsSuccess => ErrorMessage.Length == 0;

    public static MailResult Success { get; } = new(string.Empty);

    public static MailResult Failure(string errorMessage)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(errorMessage);
        return new MailResult(errorMessage);
    }
}
