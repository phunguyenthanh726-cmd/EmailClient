# Hướng dẫn review EmailClient

Dự án được tổ chức theo 3 project tách biệt hoàn toàn giữa giao diện WinForms (`EmailClient`), tầng nghiệp vụ thuần (`EmailClient.Core`) và bộ kiểm thử tự động (`EmailClient.Tests`). Mọi thao tác mạng đều dùng `async/await` với **MailKit & MimeKit**, mỗi lệnh mở kết nối riêng, thực thi, ngắt kết nối an toàn và `Dispose` trước khi trả về.

## 1. Luồng thao tác chính

### Đăng nhập & chuyển giao thức (IMAP / POP3)

1. [MainForm](EmailClient/UI/MainForm.cs) quản lý vòng đời trạng thái rõ ràng (`SignedOut`, `SigningIn`, `SignedInIdle`, `SignedInBusy`). Người dùng chọn **IMAP (`imap.gmail.com:993`)** hoặc **POP3 (`pop.gmail.com:995`)** trước khi đăng nhập; hộp chọn lọc chưa đọc tự bật với IMAP và vô hiệu hóa với POP3.
2. [EmailService.SignInAsync](EmailClient.Core/Services/EmailService.cs) xác thực qua [CredentialsValidator](EmailClient.Core/Validators/CredentialsValidator.cs) rồi [GmailTransport.VerifyCredentialsAsync](EmailClient.Core/Services/GmailTransport.cs) kiểm tra lần lượt **SMTP** và giao thức nhận đang chọn (**IMAP** hoặc **POP3**).
3. Chỉ khi xác thực đủ hai giao thức, `MainForm` mới tạo [MailSession](EmailClient.Core/Entities/MailSession.cs) (có `Id` phiên riêng), xóa ô mật khẩu, ẩn lại mật khẩu và tự động tải danh sách thư lần đầu.
4. Đăng xuất chỉ thực hiện ở trạng thái `SignedInIdle` (và không có cửa sổ con đang mở), xóa sạch `_session`, `txtAppPassword`, `lvEmails` và khóa toàn bộ nút thao tác.

### Tải danh sách, lọc trên server & mở thư chi tiết

1. [EmailService.GetInboxSummariesAsync](EmailClient.Core/Services/EmailService.cs) kiểm tra giới hạn tải (`1..200`), gắn `SessionId` vào từng [MailMessageReference](EmailClient.Core/Entities/MailMessageReference.cs) (IMAP lưu `UID + UIDVALIDITY`, POP3 lưu `UIDL`), tuyệt đối không dùng chỉ số dòng `ListView` làm khóa thư.
2. Nhánh **IMAP** mở hộp thư `ReadOnly`, lọc trực tiếp trên máy chủ bằng `SearchQuery.NotSeen` hoặc `SearchQuery.All` rồi tải tối đa `limit` thư mới nhất. Nhánh **POP3** lấy danh sách `UIDL` và duyệt ngược từ chỉ số cao nhất.
3. Khi mở thư, [InboxRequestValidator](EmailClient.Core/Validators/InboxRequestValidator.cs) xác minh **đúng phiên (`SessionId`), đúng giao thức và UID/UIDVALIDITY hợp lệ** trước khi mở kết nối.
4. Nhánh **IMAP** mở `ReadWrite`, kiểm tra `UIDVALIDITY` khớp, tải thư và gắn cờ `MessageFlags.Seen` (`silent: true`); nếu gắn cờ lỗi thì vẫn trả nội dung thư kèm cảnh báo (`WarningMessage`). Nhánh **POP3** tra lại chỉ số theo `UIDL` rồi tải nội dung và ngắt kết nối trước khi mở [ReadMailForm](EmailClient/UI/ReadMailForm.cs).
5. [HtmlMailSanitizer](EmailClient.Core/Services/HtmlMailSanitizer.cs) làm sạch HTML bằng bộ quét thẻ tuyến tính $O(n)$: chặn thẻ nguy hiểm (`<script>`, `<iframe>`, `<object>`, `<embed>`, `<svg>`, chú thích có điều kiện IE), chặn `on*`, chặn `javascript:`/`vbscript:`/tài nguyên mạng ngoài, chuẩn hóa và lọc CSS độc hại, đồng thời giải mã ảnh nội tuyến `cid:` sang `data:image/...;base64,...` an toàn. `WebBrowser` trong `ReadMailForm` chặn toàn bộ điều hướng ngoài và cửa sổ mới.
6. Tệp đính kèm được giải mã sẵn thành [MailAttachment](EmailClient.Core/Entities/MailAttachment.cs) và lưu đĩa qua `SaveFileDialog` + [EmailService.SaveAttachmentAsync](EmailClient.Core/Services/EmailService.cs).

### Soạn thư, đính kèm, ảnh nhúng `cid:`, trả lời RFC 5322 & `smtp.log`

1. [ComposeMailForm](EmailClient/UI/ComposeMailForm.cs) sao chép bản nháp [MailDraft](EmailClient.Core/Entities/MailDraft.cs) tại thời điểm bấm Gửi, khóa toàn bộ ô nhập/nút Hủy và chặn đóng form khi đang gửi.
2. Chế độ trả lời đi qua [EmailService.CreateReplyContext](EmailClient.Core/Services/EmailService.cs) -> [MailMessageFactory.CreateReplyContext](EmailClient.Core/Services/MailMessageFactory.cs) để tạo mô hình thuần [MailReplyContext](EmailClient.Core/Entities/MailReplyContext.cs): ưu tiên `Reply-To` (rồi `From`) đã chuẩn hóa theo RFC 5322, thêm tiền tố `Re:` duy nhất nếu thiếu, gán `In-Reply-To` và sao chép `References` + `Message-ID` gốc.
3. [MailMessageFactory.CreateAsync](EmailClient.Core/Services/MailMessageFactory.cs) dựng `MimeMessage` bằng `BodyBuilder` (tiếng Việt UTF-8 / RFC 2047, tệp đính kèm `AddAsync`, ảnh nội tuyến `LinkedResources.AddAsync` với `ContentId = MimeUtils.GenerateMessageId()` chèn đúng vào trong `<body>`).
4. [GmailTransport.SendAsync](EmailClient.Core/Services/GmailTransport.cs) gửi qua `new SmtpClient(new ProtocolLogger("smtp.log", append: true) { RedactSecrets = true })`, đảm bảo `DisconnectAsync(true)` và `Dispose` ngay cả khi lỗi mà không làm ghi đè kết quả gửi.

## 2. Phân tách trách nhiệm các lớp lõi

Kiến trúc phụ thuộc một chiều chặt chẽ: `UI (EmailClient)` -> `Services` -> `Validators` -> `Entities` (`Entities` hoàn toàn thuần dữ liệu, không phụ thuộc `Services`, `Validators`, `MailKit` hay `MimeKit`).

| Lớp | Trách nhiệm |
| --- | --- |
| [EmailService](EmailClient.Core/Services/EmailService.cs) | Mặt tiền (facade) duy nhất cho UI: điều phối kiểm tra đầu vào, bất biến phiên, tạo ngữ cảnh trả lời RFC 5322, thao tác mạng và ánh xạ ngoại lệ sang thông báo tiếng Việt thân thiện |
| [GmailTransport](EmailClient.Core/Services/GmailTransport.cs) | Quản lý vòng đời kết nối MailKit (SMTP + `ProtocolLogger`, IMAP, POP3), luôn đóng và giải phóng client |
| [GmailServer](EmailClient.Core/Services/GmailServer.cs) | Thông số máy chủ Gmail chuẩn (`smtp:587 StartTls`, `imap:993 SslOnConnect`, `pop:995 SslOnConnect`) |
| [MailMessageFactory](EmailClient.Core/Services/MailMessageFactory.cs) | Tạo `MimeMessage` tiếng Việt, tệp đính kèm, ảnh `cid:`, `MailReplyContext` và header trả lời RFC 5322 |
| [MailMessageParser](EmailClient.Core/Services/MailMessageParser.cs) | Chuyển đổi dữ liệu MailKit/MimeKit sang `MailSummary`, `MailDetail`, `MailAttachment` thuần |
| [HtmlMailSanitizer](EmailClient.Core/Services/HtmlMailSanitizer.cs) | Quét thẻ HTML tuyến tính $O(n)$, giải mã `cid:` an toàn và chống script/CSS/tracking bên ngoài |
| [MailOperation](EmailClient/UI/MailOperation.cs) | Bọc tác vụ bất đồng bộ tại tầng Form, hủy qua `CancellationToken` khi đóng form và hiển thị thông báo `AntdUI.Message` |

## 3. Kiểm thử

Chạy toàn bộ build (`-warnaserror`) và kiểm thử đơn vị (không cần tài khoản Gmail thật):

```powershell
dotnet build EmailClient.slnx -c Debug -warnaserror --no-restore
dotnet build EmailClient.slnx -c Release -warnaserror --no-restore
dotnet test EmailClient.Tests/EmailClient.Tests.csproj -c Release --no-build
```

Các nhóm kiểm thử trong `EmailClient.Tests`:
- [MailValidationTests](EmailClient.Tests/MailValidationTests.cs): Xác thực đăng nhập, người nhận, tệp đính kèm, ảnh `cid:` và chế độ HTML.
- [MailMessageFactoryTests](EmailClient.Tests/MailMessageFactoryTests.cs): Round-trip MIME tiếng Việt, tách biệt đính kèm/ảnh `cid:`, chèn `cid:` trong tài liệu HTML đầy đủ, header `In-Reply-To`/`References`.
- [MailMessageParserTests](EmailClient.Tests/MailMessageParserTests.cs): Phân tích IMAP/POP3/MIME, `cid:` (`image/jpg` -> `image/jpeg`), chặn SVG, tên hiển thị chứa ký tự đặc biệt RFC 5322, tiêu đề rỗng khi Reply.
- [HtmlMailSanitizerTests](EmailClient.Tests/HtmlMailSanitizerTests.cs): Chặn thẻ nguy hiểm, thuộc tính ngăn cách `/`, thẻ lồng nhau, chú thích điều kiện IE, CSS mã hóa/thoát ký tự, giải mã `cid:` có khoảng trắng, giữ nguyên nội dung chứa `</body>`.
- [EmailServiceTests](EmailClient.Tests/EmailServiceTests.cs) & [InboxAndReceiveServiceTests](EmailClient.Tests/InboxAndReceiveServiceTests.cs): SMTP/IMAP/POP3, lọc chưa đọc, đánh dấu `Seen` & fallback warning, `UIDVALIDITY`, `UIDL`, bất biến `SessionId`, tải đính kèm, giải phóng file handle `smtp.log`, xử lý lỗi mạng và hủy tác vụ.
