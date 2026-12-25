using System.Drawing.Drawing2D;
using System.Reflection;

namespace EmailClient.UI;

/// <summary>
/// Các bảng màu nút bấm 3D kiểu hoạt hình (có gờ nổi phía dưới giống nút bấm đồ chơi).
/// </summary>
internal enum ToyButtonStyle
{
    /// <summary>Nút xanh lá dùng cho hành động chính (Đăng nhập, Soạn thư, Gửi).</summary>
    Green,

    /// <summary>Nút xanh da trời dùng cho hành động hỗ trợ (Làm mới, Trả lời).</summary>
    Sky,

    /// <summary>Nút đỏ san hô dùng cho hành động đăng xuất.</summary>
    Coral,

    /// <summary>Nút tím hoa lan dùng cho chèn ảnh nội tuyến (<c>cid:</c>).</summary>
    Orchid,

    /// <summary>Nút trắng mây có viền nhạt dùng cho hành động trung tính (Hủy, Đính kèm tệp).</summary>
    Cloud
}

/// <summary>
/// Các loại biểu tượng linh vật được vẽ bằng GDI+ trên thanh banner của từng cửa sổ.
/// </summary>
internal enum HeroIconKind
{
    /// <summary>Linh vật phong bì có mắt cười (dùng ở <c>MainForm</c>).</summary>
    EnvelopeBuddy,

    /// <summary>Biểu tượng bức thư đang mở (dùng ở <c>ReadMailForm</c>).</summary>
    OpenLetter,

    /// <summary>Biểu tượng máy bay giấy (dùng ở <c>ComposeMailForm</c>).</summary>
    PaperPlane
}

/// <summary>
/// Thư viện tự vẽ giao diện phong cách Cartoon/3D bằng GDI+ cho toàn bộ ứng dụng WinForms.
/// Lớp được tách thành nhiều tệp <c>partial class</c> (<c>Banner</c>, <c>Buttons</c>,
/// <c>FileChips</c>, <c>Inputs</c>, <c>MailList</c>) để mỗi nhóm thành phần dễ đọc và bảo trì.
/// </summary>
internal static partial class CartoonTheme
{
    // Bảng màu Cartoon đồng bộ — nhóm màu nền chung, banner tím và thẻ trắng bo góc.
    private static readonly Color CanvasBg = Color.FromArgb(238, 245, 255);
    private static readonly Color HeroPurple = Color.FromArgb(108, 60, 233);
    private static readonly Color HeroPurpleLedge = Color.FromArgb(74, 33, 184);
    /// <summary>Màu nền trắng của thẻ nội dung chính.</summary>
    public static readonly Color CardBg = Color.White;
    /// <summary>Màu viền xanh xám bao quanh thẻ và khung danh sách thư.</summary>
    public static readonly Color CardBorder = Color.FromArgb(211, 223, 239);
    private static readonly Color CardLedge = Color.FromArgb(195, 212, 235);

    // Nhóm màu vàng kem dùng cho thẻ tệp đính kèm khi đọc thư.
    /// <summary>Màu nền vàng kem dịu của thẻ chứa tệp đính kèm đã nhận.</summary>
    public static readonly Color CreamGoldBg = Color.FromArgb(255, 251, 235);
    /// <summary>Màu viền vàng của thẻ tệp đính kèm đã nhận.</summary>
    public static readonly Color CreamGoldBorder = Color.FromArgb(246, 210, 101);
    /// <summary>Màu gờ nổi phía dưới thẻ tệp đính kèm đã nhận.</summary>
    public static readonly Color CreamGoldLedge = Color.FromArgb(229, 184, 59);

    /// <summary>Màu nền dải phụ hiển thị danh sách chip tệp đã chọn khi soạn thư.</summary>
    public static readonly Color SoftStripBg = Color.FromArgb(245, 248, 255);
    /// <summary>Màu đường kẻ mảnh phân tách vùng tùy chọn và dải chip tệp.</summary>
    public static readonly Color SubtleDivider = Color.FromArgb(224, 234, 247);

    // Nhóm màu ô nhập liệu (bình thường, đang focus, vô hiệu hóa).
    private static readonly Color InputBg = Color.FromArgb(248, 251, 255);
    private static readonly Color InputBorder = Color.FromArgb(208, 221, 236);
    private static readonly Color InputFocusBorder = Color.FromArgb(28, 176, 246);
    private static readonly Color InputDisabledBg = Color.FromArgb(241, 245, 249);
    private static readonly Color InputCrease = Color.FromArgb(226, 236, 247);

    // Nhóm màu nút bấm nổi bật (xanh lá, xanh da trời, đỏ san hô, vàng, tím, trắng mây).
    private static readonly Color DuoGreen = Color.FromArgb(88, 204, 2);
    private static readonly Color DuoGreenHover = Color.FromArgb(101, 221, 12);
    private static readonly Color DuoGreenLedge = Color.FromArgb(70, 163, 2);
    private static readonly Color DuoGreenShine = Color.FromArgb(137, 226, 25);

    /// <summary>Màu xanh da trời chủ đạo cho badge giao thức và nút phụ.</summary>
    public static readonly Color DuoSky = Color.FromArgb(28, 176, 246);
    private static readonly Color DuoSkyHover = Color.FromArgb(55, 188, 250);
    /// <summary>Màu gờ nổi 3D dưới các thành phần xanh da trời.</summary>
    public static readonly Color DuoSkyLedge = Color.FromArgb(20, 140, 201);

    private static readonly Color DuoCoral = Color.FromArgb(255, 75, 75);
    private static readonly Color DuoCoralHover = Color.FromArgb(255, 100, 100);
    private static readonly Color DuoCoralLedge = Color.FromArgb(214, 40, 40);

    /// <summary>Màu vàng nổi bật dùng cho badge thư mới và chế độ HTML.</summary>
    public static readonly Color DuoGold = Color.FromArgb(255, 200, 0);
    /// <summary>Màu gờ nổi dưới badge màu vàng.</summary>
    public static readonly Color DuoGoldLedge = Color.FromArgb(217, 155, 0);
    /// <summary>Màu chữ nâu đậm tương phản tốt trên nền vàng.</summary>
    public static readonly Color DuoGoldText = Color.FromArgb(89, 58, 0);

    /// <summary>Màu tím hoa lan dùng cho ảnh nội tuyến (<c>cid:</c>) và nhãn HTML.</summary>
    public static readonly Color OrchidPurple = Color.FromArgb(168, 85, 247);
    private static readonly Color OrchidHover = Color.FromArgb(185, 117, 249);
    /// <summary>Màu gờ nổi dưới thành phần tím hoa lan.</summary>
    public static readonly Color OrchidLedge = Color.FromArgb(126, 34, 206);
    private static readonly Color OrchidSoftBg = Color.FromArgb(243, 232, 255);
    private static readonly Color OrchidSoftHover = Color.FromArgb(233, 213, 255);
    private static readonly Color OrchidTextDark = Color.FromArgb(107, 33, 168);

    private static readonly Color CloudBorder = Color.FromArgb(203, 213, 225);
    private static readonly Color CloudLedge = Color.FromArgb(186, 200, 218);
    private static readonly Color CloudHover = Color.FromArgb(241, 245, 249);

    private static readonly Color DisabledTop = Color.FromArgb(229, 231, 235);
    private static readonly Color DisabledLedge = Color.FromArgb(203, 213, 225);
    private static readonly Color DisabledText = Color.FromArgb(156, 163, 175);

    /// <summary>Màu nền xám nhạt của badge khi ở trạng thái trung tính (0 thư mới / văn bản thuần).</summary>
    public static readonly Color NeutralPillBg = Color.FromArgb(241, 245, 249);
    /// <summary>Màu gờ nổi của badge trung tính.</summary>
    public static readonly Color NeutralPillLedge = Color.FromArgb(190, 204, 224);
    /// <summary>Màu chữ xám đậm trên badge trung tính.</summary>
    public static readonly Color NeutralPillText = Color.FromArgb(71, 85, 105);

    // Nhóm màu cho bảng danh sách email và văn bản.
    private static readonly Color TableHeaderBg = Color.FromArgb(91, 53, 213);
    private static readonly Color TableHeaderDivider = Color.FromArgb(120, 86, 232);
    /// <summary>Màu đường kẻ phân cách giữa các dòng thư trong danh sách.</summary>
    public static readonly Color RowDivider = Color.FromArgb(230, 238, 249);
    private static readonly Color RowUnreadBg = Color.FromArgb(255, 252, 235);
    private static readonly Color RowSelectedBg = Color.FromArgb(223, 242, 255);
    private static readonly Color RowHoverBg = Color.FromArgb(245, 249, 255);

    private static readonly Color TextPrimary = Color.FromArgb(30, 27, 75);
    private static readonly Color TextBody = Color.FromArgb(51, 65, 85);
    private static readonly Color TextMuted = Color.FromArgb(148, 163, 184);
    private static readonly Color TextDateUnread = Color.FromArgb(74, 33, 184);
    private static readonly Color TextDateRead = Color.FromArgb(100, 116, 139);

    // Nhóm màu chấm trạng thái và thanh tiến trình dưới đáy cửa sổ chính.
    /// <summary>Màu xanh lá báo hiệu đã kết nối / đăng nhập thành công.</summary>
    public static readonly Color StatusConnected = Color.FromArgb(88, 204, 2);
    /// <summary>Màu cam báo hiệu ứng dụng đang xử lý tác vụ mạng.</summary>
    public static readonly Color StatusLoading = Color.FromArgb(255, 150, 0);
    /// <summary>Màu xám báo hiệu chưa đăng nhập.</summary>
    public static readonly Color StatusDisconnected = Color.FromArgb(148, 163, 184);
    private static readonly Color StatusBarBorder = Color.FromArgb(203, 216, 234);
    private static readonly Color ProgressTrackBg = Color.FromArgb(207, 221, 240);

    /// <summary>Bộ 4 cặp màu (mặt trên, bóng dưới) xoay vòng cho avatar chữ cái đầu của người gửi.</summary>
    private static readonly (Color Top, Color Shade)[] AvatarPalette =
    {
        (Color.FromArgb(108, 60, 233), Color.FromArgb(74, 33, 184)),
        (Color.FromArgb(88, 204, 2), Color.FromArgb(70, 163, 2)),
        (Color.FromArgb(255, 150, 0), Color.FromArgb(204, 119, 0)),
        (Color.FromArgb(28, 176, 246), Color.FromArgb(20, 140, 201))
    };

    /// <summary>
    /// Bật kỹ thuật <b>DoubleBuffered</b> (vẽ lên bộ đệm ảnh tạm trước rồi mới đẩy ra màn hình)
    /// cho danh sách control nhằm triệt tiêu hiện tượng nhấp nháy khi tự vẽ bằng GDI+.
    /// </summary>
    /// <remarks>
    /// Vì thuộc tính <c>DoubleBuffered</c> của <see cref="Control"/> là <c>protected</c> nên
    /// hàm dùng Reflection để bật từ bên ngoài mà không phải tạo lớp con cho từng Panel/ListView.
    /// </remarks>
    /// <param name="controls">Các control cần bật bộ đệm kép.</param>
    public static void EnableDoubleBuffer(params Control[] controls)
    {
        PropertyInfo? doubleBuffered = typeof(Control).GetProperty("DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic);
        if (doubleBuffered is null) return;

        foreach (Control control in controls)
        {
            doubleBuffered.SetValue(control, true);
        }
    }

    /// <summary>
    /// Tô nền xanh pastel kèm các chấm màu trang trí nhẹ kiểu confetti cho vùng chứa chính của cửa sổ.
    /// </summary>
    /// <param name="container">Panel nền chính.</param>
    /// <param name="compact"><c>true</c> để vẽ ít chấm hơn cho các cửa sổ nhỏ (Đọc thư / Soạn thư).</param>
    public static void StyleConfettiCanvas(Panel container, bool compact = false)
    {
        container.Paint += (_, e) =>
        {
            Graphics graphics = e.Graphics;
            graphics.Clear(CanvasBg);
            graphics.SmoothingMode = SmoothingMode.AntiAlias;

            using SolidBrush skyDot = new(Color.FromArgb(40, 28, 176, 246));
            using SolidBrush purpleDot = new(Color.FromArgb(30, 168, 85, 247));
            using SolidBrush goldDot = new(Color.FromArgb(55, 255, 200, 0));

            int width = container.Width;
            int height = container.Height;
            graphics.FillEllipse(skyDot, 10, 6, 18, 18);
            graphics.FillEllipse(purpleDot, width - 28, 10, 20, 20);

            if (compact)
            {
                graphics.FillEllipse(goldDot, 8, height - 16, 14, 14);
            }
            else
            {
                using SolidBrush greenDot = new(Color.FromArgb(35, 88, 204, 2));
                graphics.FillEllipse(goldDot, 8, height / 2, 16, 16);
                graphics.FillEllipse(greenDot, width - 22, height / 2 + 40, 18, 18);
                graphics.FillEllipse(goldDot, width / 2 - 120, height - 14, 14, 14);
                graphics.FillEllipse(skyDot, 220, height - 12, 10, 10);
            }
        };
        container.Resize += (_, _) => container.Invalidate();
    }

    /// <summary>
    /// Vẽ thẻ bo góc kiểu 3D ("chunky card") gồm mặt trên có viền rõ và gờ bóng nổi dày 4px ở cạnh dưới.
    /// </summary>
    /// <param name="card">Panel cần biến thành thẻ bo góc.</param>
    /// <param name="fill">Màu nền mặt thẻ (để <c>null</c> sẽ dùng trắng).</param>
    /// <param name="border">Màu viền thẻ (để <c>null</c> sẽ dùng <see cref="CardBorder"/>).</param>
    /// <param name="ledge">Màu gờ nổi bên dưới (để <c>null</c> sẽ dùng màu mặc định).</param>
    public static void StyleChunkyCard(Panel card, Color? fill = null, Color? border = null, Color? ledge = null)
    {
        Color fillColor = fill ?? CardBg;
        Color borderColor = border ?? CardBorder;
        Color ledgeColor = ledge ?? CardLedge;

        card.Paint += (_, e) =>
        {
            Graphics graphics = e.Graphics;
            graphics.Clear(CanvasBg);
            graphics.SmoothingMode = SmoothingMode.AntiAlias;
            graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;

            const float ledgeDepth = 4f;
            const float radius = 15f;

            using (GraphicsPath ledgePath = CreateRoundedRectPath(new RectangleF(1f, ledgeDepth + 1f, card.Width - 2.5f, card.Height - ledgeDepth - 2f), radius))
            using (SolidBrush ledgeBrush = new(ledgeColor))
            {
                graphics.FillPath(ledgeBrush, ledgePath);
            }

            using (GraphicsPath facePath = CreateRoundedRectPath(new RectangleF(1f, 1f, card.Width - 2.5f, card.Height - ledgeDepth - 2f), radius))
            using (SolidBrush faceBrush = new(fillColor))
            using (Pen borderPen = new(borderColor, 2f))
            {
                graphics.FillPath(faceBrush, facePath);
                graphics.DrawPath(borderPen, facePath);
            }
        };
        card.Resize += (_, _) => card.Invalidate();
    }

    /// <summary>
    /// Vẽ đường kẻ ngăn cách phía trên thanh trạng thái và chấm tròn báo trạng thái kết nối có điểm sáng bóng.
    /// </summary>
    /// <param name="bar">Panel thanh trạng thái dưới đáy form.</param>
    /// <param name="dotPanel">Panel nhỏ hiển thị chấm màu trạng thái (lấy màu từ <c>dotPanel.ForeColor</c>).</param>
    public static void StyleStatusBar(Panel bar, Panel dotPanel)
    {
        bar.Paint += (_, e) =>
        {
            using Pen pen = new(StatusBarBorder, 2f);
            e.Graphics.DrawLine(pen, 0, 1, bar.Width, 1);
        };

        dotPanel.Paint += (_, e) =>
        {
            Graphics graphics = e.Graphics;
            graphics.Clear(bar.BackColor);
            graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using SolidBrush brush = new(dotPanel.ForeColor);
            graphics.FillEllipse(brush, 1, 1, 11, 11);
            using SolidBrush shine = new(Color.FromArgb(140, 255, 255, 255));
            graphics.FillEllipse(shine, 3.5f, 3f, 3.5f, 3.5f);
        };
    }

    /// <summary>
    /// Vẽ thanh tiến trình bo tròn ở góc phải thanh trạng thái dựa trên phần trăm lưu trong <c>progressPanel.Tag</c>.
    /// </summary>
    /// <param name="progressPanel">Panel chứa thanh tiến trình.</param>
    /// <param name="parentBar">Panel thanh trạng thái cha (dùng lấy màu nền xóa khung).</param>
    public static void StyleProgressBar(Panel progressPanel, Panel parentBar)
    {
        progressPanel.Paint += (_, e) =>
        {
            Graphics graphics = e.Graphics;
            graphics.Clear(parentBar.BackColor);
            graphics.SmoothingMode = SmoothingMode.AntiAlias;

            float radius = (progressPanel.Height - 1f) / 2f;
            RectangleF track = new(0.5f, 0.5f, progressPanel.Width - 1.5f, progressPanel.Height - 1.5f);
            using GraphicsPath trackPath = CreateRoundedRectPath(track, radius);
            using SolidBrush trackBrush = new(ProgressTrackBg);
            graphics.FillPath(trackBrush, trackPath);

            if (progressPanel.Tag is int percent && percent > 0)
            {
                int clamped = Math.Clamp(percent, 0, 100);
                float fillWidth = Math.Max(18f, (progressPanel.Width - 1.5f) * (clamped / 100f));
                PaintGlossySegment(graphics, new RectangleF(0.5f, 0.5f, fillWidth, progressPanel.Height - 1.5f), radius);
            }
        };
    }

    /// <summary>
    /// Vẽ đoạn màu xanh lá bóng loáng của thanh tiến trình kèm vệt phản quang phía trên.
    /// </summary>
    /// <param name="graphics">Đối tượng vẽ GDI+.</param>
    /// <param name="rect">Hình chữ nhật giới hạn phần tiến trình đã chạy.</param>
    /// <param name="radius">Bán kính bo tròn hai đầu thanh.</param>
    private static void PaintGlossySegment(Graphics graphics, RectangleF rect, float radius)
    {
        using GraphicsPath fillPath = CreateRoundedRectPath(rect, radius);
        using SolidBrush fillBrush = new(DuoGreen);
        graphics.FillPath(fillBrush, fillPath);

        RectangleF shine = new(rect.X + 6f, rect.Y + 2.5f, Math.Max(8f, rect.Width - 12f), 4f);
        using GraphicsPath shinePath = CreateRoundedRectPath(shine, 2f);
        using SolidBrush shineBrush = new(DuoGreenShine);
        graphics.FillPath(shineBrush, shinePath);
    }

    /// <summary>
    /// Tạo đường dẫn đồ họa (<see cref="GraphicsPath"/>) cho hình chữ nhật bo tròn đều cả 4 góc.
    /// </summary>
    /// <param name="bounds">Khung bao hình chữ nhật.</param>
    /// <param name="radius">Bán kính bo góc (sẽ tự co lại nếu lớn hơn nửa cạnh ngắn nhất).</param>
    /// <returns>Đường dẫn <see cref="GraphicsPath"/> đã khép kín.</returns>
    public static GraphicsPath CreateRoundedRectPath(RectangleF bounds, float radius)
    {
        GraphicsPath path = new();
        if (bounds.Width <= 0 || bounds.Height <= 0)
        {
            return path;
        }

        float diameter = Math.Min(radius * 2f, Math.Min(bounds.Width, bounds.Height));
        path.AddArc(bounds.X, bounds.Y, diameter, diameter, 180, 90);
        path.AddArc(bounds.Right - diameter, bounds.Y, diameter, diameter, 270, 90);
        path.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0, 90);
        path.AddArc(bounds.X, bounds.Bottom - diameter, diameter, diameter, 90, 90);
        path.CloseFigure();
        return path;
    }

    /// <summary>
    /// Tạo đường dẫn hình chữ nhật chỉ bo tròn 2 góc trên (2 góc dưới vuông góc) để khớp vào nửa trên của thẻ.
    /// </summary>
    /// <param name="bounds">Khung bao hình chữ nhật.</param>
    /// <param name="radius">Bán kính bo 2 góc trên.</param>
    /// <returns>Đường dẫn <see cref="GraphicsPath"/> đã khép kín.</returns>
    public static GraphicsPath CreateTopRoundedPath(RectangleF bounds, float radius)
    {
        GraphicsPath path = new();
        if (bounds.Width <= 0 || bounds.Height <= 0)
        {
            return path;
        }

        float diameter = Math.Min(radius * 2f, Math.Min(bounds.Width, bounds.Height));
        path.AddArc(bounds.X, bounds.Y, diameter, diameter, 180, 90);
        path.AddArc(bounds.Right - diameter, bounds.Y, diameter, diameter, 270, 90);
        path.AddLine(bounds.Right, bounds.Bottom, bounds.X, bounds.Bottom);
        path.CloseFigure();
        return path;
    }

    /// <summary>
    /// Tạo đường dẫn hình chữ nhật chỉ bo tròn 2 góc dưới (2 góc trên vuông góc) để khớp vào nửa dưới của thẻ.
    /// </summary>
    /// <param name="bounds">Khung bao hình chữ nhật.</param>
    /// <param name="radius">Bán kính bo 2 góc dưới.</param>
    /// <returns>Đường dẫn <see cref="GraphicsPath"/> đã khép kín.</returns>
    public static GraphicsPath CreateBottomRoundedPath(RectangleF bounds, float radius)
    {
        GraphicsPath path = new();
        if (bounds.Width <= 0 || bounds.Height <= 0)
        {
            return path;
        }

        float diameter = Math.Min(radius * 2f, Math.Min(bounds.Width, bounds.Height));
        path.AddLine(bounds.X, bounds.Y, bounds.Right, bounds.Y);
        path.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0, 90);
        path.AddArc(bounds.X, bounds.Bottom - diameter, diameter, diameter, 90, 90);
        path.CloseFigure();
        return path;
    }
}
