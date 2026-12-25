namespace EmailClient.Entities;

/// <summary>
/// Kết quả trả về của một thao tác không kèm dữ liệu (theo mẫu <b>Result Pattern</b>).
/// </summary>
/// <remarks>
/// Thay vì ném ngoại lệ (<c>throw Exception</c>) cho các lỗi dự đoán được như sai mật khẩu hay mất mạng,
/// các hàm nghiệp vụ trả về <see cref="MailResult"/> để tầng giao diện dễ dàng kiểm tra
/// <see cref="IsSuccess"/> và hiển thị thông báo tiếng Việt thân thiện.
/// </remarks>
public sealed class MailResult
{
    /// <summary>
    /// Constructor riêng tư để chỉ cho phép tạo kết quả qua <see cref="Success"/> hoặc <see cref="Failure"/>.
    /// </summary>
    /// <param name="errorMessage">Thông báo lỗi (chuỗi rỗng nghĩa là thao tác thành công).</param>
    private MailResult(string errorMessage) => ErrorMessage = errorMessage;

    /// <summary>Thông báo lỗi dành cho người dùng; bằng chuỗi rỗng nếu thao tác thành công.</summary>
    public string ErrorMessage { get; }

    /// <summary>Cho biết thao tác có thành công hay không (<c>true</c> khi không có thông báo lỗi).</summary>
    public bool IsSuccess => ErrorMessage.Length == 0;

    /// <summary>Đối tượng dùng chung biểu diễn trạng thái thành công, tránh cấp phát bộ nhớ lặp lại.</summary>
    public static MailResult Success { get; } = new(string.Empty);

    /// <summary>
    /// Tạo kết quả thất bại kèm thông báo lỗi rõ ràng.
    /// </summary>
    /// <param name="errorMessage">Nội dung lỗi (không được rỗng hoặc chỉ chứa khoảng trắng).</param>
    /// <returns>Đối tượng <see cref="MailResult"/> ở trạng thái thất bại.</returns>
    public static MailResult Failure(string errorMessage)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(errorMessage);
        return new MailResult(errorMessage);
    }
}

/// <summary>
/// Kết quả trả về có kèm dữ liệu kiểu <typeparamref name="T"/> và cảnh báo tùy chọn.
/// </summary>
/// <remarks>
/// Ví dụ: khi mở thư IMAP thành công nhưng bước đánh dấu đã đọc lên máy chủ bị lỗi mạng,
/// hàm vẫn trả về <see cref="Success"/> kèm nội dung thư và gán thêm <see cref="WarningMessage"/>
/// để người dùng đọc được thư mà vẫn biết trạng thái chưa đồng bộ.
/// </remarks>
/// <typeparam name="T">Kiểu dữ liệu trả về khi thao tác thành công.</typeparam>
public sealed class MailResult<T>
{
    /// <summary>
    /// Constructor riêng tư để đảm bảo trạng thái thành công/thất bại luôn nhất quán.
    /// </summary>
    /// <param name="value">Giá trị dữ liệu khi thành công (hoặc giá trị mặc định khi thất bại).</param>
    /// <param name="errorMessage">Thông báo lỗi (rỗng khi thành công).</param>
    /// <param name="warningMessage">Thông báo cảnh báo nhẹ khi thao tác chính thành công nhưng có lỗi phụ.</param>
    private MailResult(T? value, string errorMessage, string? warningMessage)
    {
        Value = value;
        ErrorMessage = errorMessage;
        WarningMessage = warningMessage;
    }

    /// <summary>Dữ liệu kết quả khi <see cref="IsSuccess"/> là <c>true</c>.</summary>
    public T? Value { get; }

    /// <summary>Thông báo lỗi dành cho người dùng; bằng chuỗi rỗng nếu thành công.</summary>
    public string ErrorMessage { get; }

    /// <summary>Thông báo cảnh báo không nghiêm trọng (nếu có) dù thao tác chính đã thành công.</summary>
    public string? WarningMessage { get; }

    /// <summary>Cho biết thao tác chính có thành công hay không.</summary>
    public bool IsSuccess => ErrorMessage.Length == 0;

    /// <summary>Cho biết kết quả có kèm cảnh báo cần hiển thị cho người dùng hay không.</summary>
    public bool HasWarning => !string.IsNullOrWhiteSpace(WarningMessage);

    /// <summary>
    /// Tạo kết quả thành công kèm dữ liệu <paramref name="value"/> và cảnh báo tùy chọn.
    /// </summary>
    /// <param name="value">Dữ liệu kết quả cần trả về.</param>
    /// <param name="warningMessage">Lời cảnh báo phụ cần báo cho người dùng (nếu có).</param>
    /// <returns>Đối tượng <see cref="MailResult{T}"/> ở trạng thái thành công.</returns>
    public static MailResult<T> Success(T value, string? warningMessage = null)
        => new(value, string.Empty, warningMessage);

    /// <summary>
    /// Tạo kết quả thất bại kèm thông báo lỗi rõ ràng.
    /// </summary>
    /// <param name="errorMessage">Nội dung lỗi (không được rỗng hoặc chỉ chứa khoảng trắng).</param>
    /// <returns>Đối tượng <see cref="MailResult{T}"/> ở trạng thái thất bại.</returns>
    public static MailResult<T> Failure(string errorMessage)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(errorMessage);
        return new(default, errorMessage, null);
    }
}
