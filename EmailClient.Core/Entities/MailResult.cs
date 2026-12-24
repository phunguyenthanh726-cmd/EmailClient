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

public sealed class MailResult<T>
{
    private MailResult(T? value, string errorMessage, string? warningMessage)
    {
        Value = value;
        ErrorMessage = errorMessage;
        WarningMessage = warningMessage;
    }

    public T? Value { get; }
    public string ErrorMessage { get; }
    public string? WarningMessage { get; }
    public bool IsSuccess => ErrorMessage.Length == 0;
    public bool HasWarning => !string.IsNullOrWhiteSpace(WarningMessage);

    public static MailResult<T> Success(T value, string? warningMessage = null)
        => new(value, string.Empty, warningMessage);

    public static MailResult<T> Failure(string errorMessage)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(errorMessage);
        return new(default, errorMessage, null);
    }
}
