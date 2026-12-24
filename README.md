# EmailClient · NT106 Mail Quest

Ứng dụng WinForms thực hành lập trình mạng với Gmail. Bạn có thể đăng nhập, đăng xuất và gửi thư cho một người nhận. Thư hỗ trợ tiếng Việt, văn bản thuần, HTML, nhiều tệp đính kèm và một ảnh nội tuyến.

**Mở [EmailClient.slnx](EmailClient.slnx)** để làm việc với cả solution. Xem [bảng đổi tên và giải thích refactor](REVIEW.md) nếu bạn đang đối chiếu với bản gốc.

## Chạy trên Windows

Cài .NET 11 SDK. Nếu dùng Visual Studio, chọn bản hỗ trợ .NET 11 và cài workload **.NET desktop development**. Đặt **EmailClient** làm startup project và nhấn F5. Bạn cũng có thể chạy các lệnh sau trong thư mục chứa solution.

```powershell
dotnet restore EmailClient.slnx
dotnet build EmailClient.slnx -c Release --no-restore
dotnet run --project EmailClient/EmailClient.csproj -c Release --no-build
```

Nhập địa chỉ Gmail và mật khẩu ứng dụng của tài khoản đủ điều kiện. Đọc [hướng dẫn tạo mật khẩu ứng dụng của Google](https://support.google.com/accounts/answer/185833?hl=vi) nếu cần. Tránh ghi mật khẩu vào mã nguồn, ảnh chụp hoặc tệp cấu hình.

Chọn **Soạn thư mới**, nhập một địa chỉ người nhận rồi soạn nội dung. Bật **Gửi dạng HTML** khi dùng ảnh nội tuyến. Bấm vào tên tệp đã chọn để bỏ tệp. Nút **Gửi thư** thực hiện gửi thật.

## Phạm vi

| Thành phần | Hoạt động hiện tại |
| --- | --- |
| SMTP | Xác thực và gửi qua `smtp.gmail.com`, cổng 587, bắt buộc STARTTLS |
| IMAP | Kiểm tra đăng nhập qua `imap.gmail.com`, cổng 993, TLS ngay khi kết nối |
| Hộp thư và POP3 | Bản gốc mới có giao diện. Tải, lọc, đọc và trả lời thư chưa được triển khai. Các điều khiển chưa hoạt động trên màn hình chính được vô hiệu hóa. |

Ứng dụng chỉ dùng máy chủ Gmail. Các ô máy chủ và cổng hiển thị cấu hình đang dùng. Sau khi xác thực, ứng dụng giữ thông tin đăng nhập trong bộ nhớ để gửi thư và mở kết nối SMTP riêng mỗi lần gửi.

## Kiểm thử

```powershell
dotnet test EmailClient.Tests/EmailClient.Tests.csproj -c Release
```

Các bài kiểm thử chạy trên Windows hoặc Linux với .NET 11. Chúng dùng MailKit giả lập và MimeKit thật để kiểm tra nội dung thư trong bộ nhớ. Không cần tài khoản Gmail.

| Project | Vai trò |
| --- | --- |
| [EmailClient](EmailClient/) | WinForms, sự kiện, trạng thái đăng nhập và giao diện |
| [EmailClient.Core](EmailClient.Core/) | Dữ liệu, kiểm tra đầu vào, tạo MIME, giao tiếp với Gmail |
| [EmailClient.Tests](EmailClient.Tests/) | xUnit và NSubstitute, kiểm tra các luồng thành công, thất bại và hủy |
