namespace EmailClient.UI;

/// <summary>
/// Các hàm tiện ích căn chỉnh vị trí control tự động khi cửa sổ thay đổi kích thước hoặc vừa tạo handle.
/// </summary>
internal static class FormLayout
{
    /// <summary>
    /// Đăng ký gọi lại hàm <paramref name="arrange"/> ngay bây giờ, khi container tạo xong handle Win32
    /// và mỗi khi container thay đổi kích thước (Resize).
    /// </summary>
    /// <param name="container">Control cha chứa các phần tử cần căn chỉnh.</param>
    /// <param name="arrange">Hàm callback thực hiện tính toán lại vị trí/kích thước các control con.</param>
    public static void ArrangeOnResize(Control container, Action arrange)
    {
        container.HandleCreated += (_, _) => arrange();
        container.Resize += (_, _) =>
        {
            arrange();
            container.Invalidate();
        };
        arrange();
    }

    /// <summary>
    /// Căn giữa theo chiều dọc một hoặc nhiều control trong vùng có chiều cao <paramref name="height"/>.
    /// </summary>
    /// <param name="height">Chiều cao khả dụng của vùng chứa (tính theo pixel).</param>
    /// <param name="minimumTop">Khoảng cách lề trên tối thiểu để control không dính sát mép trên.</param>
    /// <param name="controls">Danh sách các control cần căn giữa theo trục Y.</param>
    public static void CenterVertically(int height, int minimumTop, params Control[] controls)
    {
        foreach (Control control in controls)
        {
            control.Top = Math.Max(minimumTop, (height - control.Height) / 2);
        }
    }

    /// <summary>
    /// Căn chỉnh toàn bộ thành phần bên trong thanh banner đầu cửa sổ (biểu tượng, tiêu đề, phụ đề và các nhãn badge góc phải).
    /// </summary>
    /// <param name="banner">Panel nền của banner.</param>
    /// <param name="icon">Panel vẽ biểu tượng linh vật bên trái.</param>
    /// <param name="title">Nhãn tiêu đề chính.</param>
    /// <param name="badge">Nhãn badge chính nằm sát mép phải banner.</param>
    /// <param name="subtitle">Nhãn phụ đề cạnh tiêu đề (tùy chọn).</param>
    /// <param name="secondaryBadge">Nhãn badge phụ nằm ngay bên trái <paramref name="badge"/> (tùy chọn).</param>
    public static void ArrangeBanner(
        Panel banner, Panel icon, Label title, Label badge, Label? subtitle = null, Label? secondaryBadge = null)
    {
        ArrangeOnResize(banner, () =>
        {
            // Trừ 4px phần gờ bóng 3D ở cạnh dưới banner để tâm chữ khớp đúng mặt trên banner.
            int height = banner.ClientSize.Height - 4;
            CenterVertically(height, 4, icon, title, badge);
            badge.Left = banner.ClientSize.Width - badge.Width - 18;

            if (subtitle is not null)
            {
                subtitle.Left = title.Right + 14;
                CenterVertically(height, 4, subtitle);
            }

            if (secondaryBadge is not null)
            {
                secondaryBadge.Left = badge.Left - secondaryBadge.Width - 10;
                CenterVertically(height, 4, secondaryBadge);
            }
        });
    }
}
