namespace EmailClient.Entities;

/// <summary>
/// Cặp khóa định danh duy nhất của một thư trên máy chủ IMAP.
/// </summary>
/// <remarks>
/// Theo chuẩn IMAP, một <paramref name="Uid"/> chỉ đảm bảo trỏ đúng cùng một thư khi
/// <paramref name="UidValidity"/> của thư mục chưa thay đổi. Nếu máy chủ tạo lại chỉ mục
/// hộp thư thì <paramref name="UidValidity"/> sẽ đổi khác để tránh mở nhầm thư khác.
/// Kiểu <c>sealed record</c> giúp dữ liệu bất biến (không bị sửa nhầm) và so sánh theo giá trị.
/// </remarks>
/// <param name="Uid">Mã số định danh duy nhất của thư bên trong thư mục hiện tại.</param>
/// <param name="UidValidity">Mã thế hệ của thư mục trên máy chủ IMAP tại thời điểm lấy danh sách thư.</param>
public sealed record ImapMessageReference(uint Uid, uint UidValidity);
