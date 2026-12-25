using System.Drawing.Drawing2D;

namespace EmailClient.UI;

// Tệp phụ (partial class) của CartoonTheme chuyên vẽ thanh banner tím, linh vật và các nhãn badge trên đầu mỗi Form.
internal static partial class CartoonTheme
{
    /// <summary>
    /// Gắn sự kiện vẽ cho thanh banner đầu cửa sổ gồm nền tím có họa tiết mờ, linh vật, tiêu đề đổ bóng và phụ đề tùy chọn.
    /// </summary>
    /// <param name="banner">Panel nền của banner.</param>
    /// <param name="iconPanel">Panel dùng để vẽ linh vật bên trái.</param>
    /// <param name="titleLabel">Nhãn tiêu đề chính.</param>
    /// <param name="subtitleLabel">Nhãn phụ đề dạng viên thuốc mờ cạnh tiêu đề (có thể là <c>null</c>).</param>
    /// <param name="iconKind">Loại biểu tượng linh vật muốn vẽ.</param>
    public static void StyleHeroBanner(
        Panel banner,
        Panel iconPanel,
        Label titleLabel,
        Label? subtitleLabel,
        HeroIconKind iconKind)
    {
        banner.Paint += (_, e) =>
        {
            Graphics graphics = e.Graphics;
            int width = banner.Width;
            int height = banner.Height;

            using (SolidBrush background = new(HeroPurple))
            {
                graphics.FillRectangle(background, 0, 0, width, height - 4);
            }

            graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using (SolidBrush shapeLight = new(Color.FromArgb(24, 255, 255, 255)))
            {
                if (iconKind == HeroIconKind.EnvelopeBuddy)
                {
                    graphics.FillEllipse(shapeLight, width - 340, -18, 72, 72);
                    graphics.FillEllipse(shapeLight, 430, 26, 46, 46);
                    PointF[] diamond = { new(width - 430, 14), new(width - 414, 30), new(width - 430, 46), new(width - 446, 30) };
                    graphics.FillPolygon(shapeLight, diamond);
                    PointF[] triangle = { new(540, 10), new(562, 42), new(518, 42) };
                    graphics.FillPolygon(shapeLight, triangle);
                }
                else if (iconKind == HeroIconKind.OpenLetter)
                {
                    graphics.FillEllipse(shapeLight, width - 280, -14, 62, 62);
                    PointF[] diamond = { new(360, 10), new(374, 24), new(360, 38), new(346, 24) };
                    graphics.FillPolygon(shapeLight, diamond);
                }
                else
                {
                    graphics.FillEllipse(shapeLight, width - 260, -14, 62, 62);
                    PointF[] triangle = { new(360, 10), new(380, 38), new(340, 38) };
                    graphics.FillPolygon(shapeLight, triangle);
                }
            }

            using (SolidBrush ledge = new(HeroPurpleLedge))
            {
                graphics.FillRectangle(ledge, 0, height - 4, width, 4);
            }
        };

        iconPanel.Paint += (_, e) => PaintHeroIcon(e.Graphics, iconKind);

        titleLabel.Paint += (_, e) =>
        {
            Graphics graphics = e.Graphics;
            graphics.Clear(HeroPurple);
            Rectangle shadowRect = new(0, 2, titleLabel.Width, titleLabel.Height);
            TextRenderer.DrawText(graphics, titleLabel.Text, titleLabel.Font, shadowRect, HeroPurpleLedge, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine);
            TextRenderer.DrawText(graphics, titleLabel.Text, titleLabel.Font, titleLabel.ClientRectangle, Color.White, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine);
        };

        if (subtitleLabel is not null)
        {
            subtitleLabel.Paint += (_, e) =>
            {
                Graphics graphics = e.Graphics;
                graphics.Clear(HeroPurple);
                graphics.SmoothingMode = SmoothingMode.AntiAlias;
                RectangleF rect = new(0.5f, 0.5f, subtitleLabel.Width - 1.5f, subtitleLabel.Height - 1.5f);
                using GraphicsPath path = CreateRoundedRectPath(rect, 11f);
                using SolidBrush background = new(Color.FromArgb(60, 255, 255, 255));
                graphics.FillPath(background, path);
                TextRenderer.DrawText(graphics, subtitleLabel.Text, subtitleLabel.Font, subtitleLabel.ClientRectangle, Color.White, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine);
            };
        }
    }

    /// <summary>
    /// Vẽ hình minh họa linh vật bằng các khối hình học GDI+ cơ bản (hình tròn, tam giác, đường cong).
    /// </summary>
    /// <param name="graphics">Đối tượng vẽ GDI+ của panel biểu tượng.</param>
    /// <param name="kind">Loại linh vật cần vẽ (phong bì cười, thư mở hoặc máy bay giấy).</param>
    private static void PaintHeroIcon(Graphics graphics, HeroIconKind kind)
    {
        graphics.Clear(HeroPurple);
        graphics.SmoothingMode = SmoothingMode.AntiAlias;
        graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;

        switch (kind)
        {
            case HeroIconKind.EnvelopeBuddy:
                {
                    using (GraphicsPath shadowPath = CreateRoundedRectPath(new RectangleF(4, 10, 38, 28), 7f))
                    using (SolidBrush shadowBrush = new(HeroPurpleLedge))
                    {
                        graphics.FillPath(shadowBrush, shadowPath);
                    }

                    using (GraphicsPath bodyPath = CreateRoundedRectPath(new RectangleF(4, 7, 38, 27), 7f))
                    using (SolidBrush whiteBrush = new(Color.White))
                    using (Pen outline = new(Color.FromArgb(49, 25, 118), 2f))
                    using (Pen flapPen = new(Color.FromArgb(203, 213, 225), 1.8f))
                    {
                        graphics.FillPath(whiteBrush, bodyPath);
                        graphics.DrawLine(flapPen, 8, 12, 23, 21);
                        graphics.DrawLine(flapPen, 38, 12, 23, 21);
                        graphics.DrawPath(outline, bodyPath);
                    }

                    using SolidBrush eyeBrush = new(TextPrimary);
                    using SolidBrush glintBrush = new(Color.White);
                    graphics.FillEllipse(eyeBrush, 13, 18, 5, 5.5f);
                    graphics.FillEllipse(eyeBrush, 28, 18, 5, 5.5f);
                    graphics.FillEllipse(glintBrush, 14.5f, 19, 1.8f, 1.8f);
                    graphics.FillEllipse(glintBrush, 29.5f, 19, 1.8f, 1.8f);

                    using SolidBrush cheekBrush = new(Color.FromArgb(140, 255, 128, 171));
                    graphics.FillEllipse(cheekBrush, 9, 23.5f, 5, 3);
                    graphics.FillEllipse(cheekBrush, 32, 23.5f, 5, 3);

                    using Pen smilePen = new(TextPrimary, 1.7f) { StartCap = LineCap.Round, EndCap = LineCap.Round };
                    graphics.DrawArc(smilePen, 19.5f, 22.5f, 7, 5, 15, 150);

                    using SolidBrush greenDot = new(DuoGreen);
                    using Pen greenOutline = new(Color.White, 1.6f);
                    graphics.FillEllipse(greenDot, 33, 2, 11, 11);
                    graphics.DrawEllipse(greenOutline, 33, 2, 11, 11);
                    break;
                }
            case HeroIconKind.OpenLetter:
                {
                    using (GraphicsPath paperPath = CreateRoundedRectPath(new RectangleF(8, 3, 22, 18), 4f))
                    using (SolidBrush paperBrush = new(DuoGold))
                    {
                        graphics.FillPath(paperBrush, paperPath);
                    }

                    using (GraphicsPath envelopePath = CreateRoundedRectPath(new RectangleF(4, 10, 30, 20), 5f))
                    using (SolidBrush envelopeBrush = new(Color.White))
                    using (Pen outline = new(HeroPurpleLedge, 2f))
                    {
                        graphics.FillPath(envelopeBrush, envelopePath);
                        graphics.DrawLine(outline, 7, 13, 19, 22);
                        graphics.DrawLine(outline, 31, 13, 19, 22);
                        graphics.DrawPath(outline, envelopePath);
                    }
                    break;
                }
            case HeroIconKind.PaperPlane:
                {
                    PointF[] shadow = { new(5, 19), new(35, 8), new(24, 31), new(18, 22) };
                    using (SolidBrush highlightBrush = new(HeroPurpleLedge))
                    {
                        graphics.FillPolygon(highlightBrush, shadow);
                    }

                    PointF[] plane = { new(4, 16), new(34, 5), new(23, 28), new(17, 19) };
                    using (SolidBrush whiteBrush = new(Color.White))
                    using (Pen outline = new(HeroPurpleLedge, 1.8f) { LineJoin = LineJoin.Round })
                    {
                        graphics.FillPolygon(whiteBrush, plane);
                        graphics.DrawPolygon(outline, plane);
                    }

                    PointF[] fold = { new(17, 19), new(34, 5), new(14, 26) };
                    using (SolidBrush faceBrush = new(DuoGold))
                    {
                        graphics.FillPolygon(faceBrush, fold);
                    }
                    break;
                }
        }
    }

    /// <summary>
    /// Trang trí một <see cref="Label"/> thành nhãn badge dạng "viên thuốc" 3D trên banner
    /// với màu sắc lấy động từ hàm <paramref name="colorProvider"/> mỗi lần vẽ lại.
    /// </summary>
    /// <param name="pill">Nhãn cần trang trí.</param>
    /// <param name="colorProvider">Hàm trả về bộ 3 màu (mặt trên, gờ nổi dưới, màu chữ) theo trạng thái hiện tại.</param>
    /// <param name="glossy"><c>true</c> để vẽ thêm vệt bóng phản quang phía trên nhãn.</param>
    public static void StyleHeroPill(
        Label pill,
        Func<(Color Top, Color Ledge, Color Text)> colorProvider,
        bool glossy = true)
    {
        pill.Paint += (_, e) =>
        {
            (Color top, Color ledge, Color textColor) = colorProvider();
            Graphics graphics = e.Graphics;
            graphics.Clear(HeroPurple);
            graphics.SmoothingMode = SmoothingMode.AntiAlias;
            graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;

            float faceHeight = pill.Height - 4f;
            float radius = glossy ? 12f : 11f;

            using (GraphicsPath ledgePath = CreateRoundedRectPath(new RectangleF(0.5f, 3.5f, pill.Width - 1.5f, faceHeight), radius))
            using (SolidBrush ledgeBrush = new(ledge))
            {
                graphics.FillPath(ledgeBrush, ledgePath);
            }

            using (GraphicsPath facePath = CreateRoundedRectPath(new RectangleF(0.5f, 0.5f, pill.Width - 1.5f, faceHeight), radius))
            using (SolidBrush faceBrush = new(top))
            {
                graphics.FillPath(faceBrush, facePath);
                if (glossy)
                {
                    using GraphicsPath shinePath = CreateRoundedRectPath(new RectangleF(8, 3, Math.Max(12, pill.Width - 16), 4.5f), 2.2f);
                    using SolidBrush highlightBrush = new(Color.FromArgb(55, 255, 255, 255));
                    graphics.FillPath(highlightBrush, shinePath);
                }
            }

            TextRenderer.DrawText(
                graphics,
                pill.Text,
                pill.Font,
                new Rectangle(0, 0, pill.Width, (int)Math.Round(faceHeight)),
                textColor,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine);
        };
    }
}
