namespace EmailClient;

/// <summary>
/// Lớp chứa điểm khởi chạy (entry point) của ứng dụng WinForms EmailClient.
/// </summary>
internal static class Program
{
    /// <summary>
    /// Hàm <c>Main</c> đầu tiên được .NET gọi khi người dùng mở ứng dụng.
    /// </summary>
    /// <remarks>
    /// Thuộc tính <c>[STAThread]</c> (Single-Threaded Apartment) là bắt buộc với WinForms
    /// để các thành phần Windows như hộp thoại chọn tệp (<c>OpenFileDialog</c>), Clipboard
    /// và trình duyệt <c>WebBrowser</c> hoạt động ổn định.
    /// </remarks>
    [STAThread]
    private static void Main()
    {
        // Thiết lập cấu hình mặc định (hỗ trợ màn hình DPI cao, font chuẩn, visual styles).
        ApplicationConfiguration.Initialize();

        // Mở cửa sổ chính MainForm và bắt đầu vòng lặp xử lý sự kiện chuột/bàn phím.
        Application.Run(new MainForm());
    }
}
