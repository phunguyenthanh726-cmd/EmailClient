# Hướng dẫn review EmailClient

Điểm nên xem đầu tiên là [GmailTransport.cs](EmailClient.Core/Services/GmailTransport.cs). Bản cũ có hai hàm IMAP tên gần giống nhau. `AuthenticateImapAsync` gọi `ConnectAuthImapAsync`, ngắt kết nối trong `finally` rồi trả về chính client đã đóng. Hàm gọi bỏ qua đối tượng này nên nó cũng không được `Dispose`.

Bản mới dùng `VerifyCredentialsAsync` để kiểm tra SMTP rồi IMAP. Hàm trả về `Task`, chỉ hoàn thành thành công khi cả hai bước đều thành công. Từng client nằm trong một phạm vi `using`. Không có client nào được chuyển ra ngoài.

## 1. Đọc theo luồng thao tác

### Đăng nhập

1. [MainForm](EmailClient/UI/MainForm.cs) tạo `MailCredentials` từ hai ô nhập và tạm khóa thao tác đăng nhập.
2. [EmailService.SignInAsync](EmailClient.Core/Services/EmailService.cs) gọi [CredentialsValidator](EmailClient.Core/Validators/CredentialsValidator.cs). Dữ liệu không hợp lệ sẽ dừng ngay trước bước kết nối.
3. [GmailTransport.VerifyCredentialsAsync](EmailClient.Core/Services/GmailTransport.cs) lần lượt xác thực SMTP và IMAP. Nếu SMTP thất bại, ứng dụng bỏ qua IMAP. Nếu IMAP thất bại, toàn bộ đăng nhập thất bại.
4. Khi cả hai bước thành công, form giữ `_credentials` để gửi thư, xóa ô mật khẩu và bật nút soạn thư. Đăng xuất bỏ tham chiếu này. Mật khẩu là chuỗi .NET nên việc bỏ tham chiếu không bảo đảm xóa tức thì mọi bản sao trong bộ nhớ.

### Gửi thư

1. [ComposeMailForm.CreateDraft](EmailClient/UI/ComposeMailForm.cs) sao chép danh sách đường dẫn khi bấm Gửi. Những thay đổi sau đó trên form không sửa bản nháp đang được gửi.
2. [EmailService.SendAsync](EmailClient.Core/Services/EmailService.cs) kiểm tra thông tin người gửi và gọi [MailDraftValidator](EmailClient.Core/Validators/MailDraftValidator.cs). Tiêu đề và nội dung vẫn có thể để trống như bản gốc.
3. [MailMessageFactory.CreateAsync](EmailClient.Core/Services/MailMessageFactory.cs) chỉ nhận địa chỉ gửi và bản nháp. Nó tạo nội dung MIME bằng MimeKit, đọc tệp bằng `AddAsync` và gắn ảnh nội tuyến bằng `ContentId`. Nội dung HTML tham chiếu ảnh qua `cid:`.
4. [GmailTransport.SendAsync](EmailClient.Core/Services/GmailTransport.cs) mở một phiên SMTP, xác thực và gửi đúng một lần. `EmailService` giữ `MimeMessage` trong `using` đến khi thao tác gửi hoàn tất.
5. [MailOperation.RunAsync](EmailClient/UI/MailOperation.cs) hiển thị kết quả bằng AntdUI. Đóng form sẽ yêu cầu hủy tác vụ. Máy chủ có thể đã nhận thư trước khi yêu cầu hủy hoặc mất kết nối. Hãy kiểm tra Thư đã gửi trước khi gửi lại.

### Phân biệt tên các hàm mạng

| Tên | Trách nhiệm | Vòng đời |
| --- | --- | --- |
| `SignInAsync` | Kiểm tra dữ liệu và trả kết quả đăng nhập cho form | Không trả về kết nối |
| `VerifyCredentialsAsync` | Kiểm tra hai giao thức | Tạo và giải phóng từng client |
| `RunAuthenticatedAsync` | Kết nối, xác thực, chạy thao tác tùy chọn, ngắt kết nối | Dùng client do bên gọi cung cấp |
| `DisconnectSafelyAsync` | Gửi QUIT hoặc LOGOUT nếu còn kết nối | Chờ tối đa 5 giây với token riêng cho bước đóng |

Nếu bổ sung chức năng đọc hộp thư sau này, hãy thực hiện thao tác IMAP bên trong phạm vi client còn mở và trả về dữ liệu thư. Đối với một thư mục cụ thể, chỉ dùng lại UID khi UIDVALIDITY vẫn khớp.

## 2. Bảng đối chiếu tên

| Tên trong LAB gốc | Tên hiện tại | Lý do |
| --- | --- | --- |
| `MailConfig` | [MailCredentials](EmailClient.Core/Entities/MailCredentials.cs) | Chứa email và mật khẩu ứng dụng. Host, cổng và TLS nằm ở [GmailServer](EmailClient.Core/Services/GmailServer.cs). |
| `MailDraft.To`, `Content` | [Recipient, Body](EmailClient.Core/Entities/MailDraft.cs) | Phân biệt một người nhận với nội dung thư. |
| `AttachmentsPaths` | `AttachmentPaths` | Danh sách các đường dẫn, theo cách đặt tên C# thông dụng. |
| `MailReferences` | [ImapMessageReference](EmailClient.Core/Entities/ImapMessageReference.cs) | Gom UID và UIDVALIDITY thành một cặp. |
| `MailSummary.mailReferences`, `IsSeen` | [ImapReference, IsRead](EmailClient.Core/Entities/MailSummary.cs) | Thuộc tính viết PascalCase. Giá trị null của `IsRead` nghĩa là chưa biết. |
| `new ServiceResult(true, "")` | [MailResult.Success](EmailClient.Core/Entities/MailResult.cs) | Thể hiện trực tiếp ý nghĩa của kết quả. |
| `new ServiceResult(false, message)` | `MailResult.Failure(message)` | Tránh kết quả thất bại có thông báo rỗng. |
| `LoginValidation.ValidationLogin` | `CredentialsValidator.Validate` | Tên lớp cho biết đối tượng cần kiểm tra. |
| `ComposeValidation.ValidateDraft` | `MailDraftValidator.Validate` | Dùng cùng quy ước với kiểm tra đăng nhập. |
| `AuthService.SignInAsync` | `EmailService.SignInAsync` | Gom hai thao tác mà form cần vào một service. |
| `MailService.SendEmailAsync` | `EmailService.SendAsync` và `GmailTransport.SendAsync` | Bên ngoài nhận bản nháp, bên trong nhận thư MIME. Tránh trùng tên với `MailKit.MailService`. |
| `AuthenticateSmtpAsync`, `AuthenticateImapAsync` | `GmailTransport.VerifyCredentialsAsync` | Diễn đạt mục tiêu kiểm tra tài khoản. |
| `ConnectAuthImapAsync` và phần SMTP lặp | `RunAuthenticatedAsync` | Dùng chung vòng đời kết nối thông qua `IMailService`. |
| `DisconnectSafelyAsync(IMailService smtp)` | `DisconnectSafelyAsync(IMailService client)` | Tên tham số dùng được cho cả IMAP và SMTP. |
| `MailMessageFactory.Create` | `MailMessageFactory.CreateAsync` | Đọc tệp bất đồng bộ, không bọc việc đọc tệp bằng `Task.Run`. |
| `mailConfig_`, `mailConfig` | `credentials`, `_credentials` | Tham số dùng camelCase, field riêng có tiền tố gạch dưới. |
| `UpdateSessionUI` | `UpdateSessionControls` | Cập nhật các nút, ô nhập và nhãn trạng thái. |
| `AddAttachmentChip` và phần tạo nút ảnh riêng | `AddFileChip` | Dùng chung cách tạo và gỡ tệp. Phân loại theo tham số thay vì dò chữ “cid” trong tên tệp. |
| `UI Decoration/*FormUi.Apply` | `EmailClient/UI/*Form.Theme.cs`, `ApplyTheme` | Dùng trực tiếp field của Designer qua partial class. |

## 3. Những thay đổi cần lưu ý

- **Cấu trúc solution.** Tệp `EmailClient.slnx` vẫn ở thư mục gốc. Project WinForms chuyển vào `EmailClient/`. Hai project mới tách nghiệp vụ và kiểm thử ra khỏi Windows. API của các lớp đã đổi, vì vậy nên mở cả solution mới khi đối chiếu.
- **Giao diện.** Giữ ba form, bố cục và phong cách vẽ cũ. Thay thông báo lỗi bằng tiếng Việt, cập nhật nhãn HTML, ẩn lại mật khẩu và chặn bấm gửi lặp trong khi chờ. Các ô máy chủ chỉ đọc vì bản gốc luôn dùng Gmail. POP3, làm mới, lọc thư và giới hạn tải được vô hiệu hóa trên form chính vì chưa có xử lý tương ứng.
- **Địa chỉ.** Đăng nhập yêu cầu địa chỉ thuần. Người nhận có thể kèm tên hiển thị, ví dụ `Ngọc Anh <anh@example.org>`. Ứng dụng vẫn hỗ trợ một người nhận mỗi thư và một ảnh nội tuyến.
- **Xử lý lỗi.** Lỗi đọc tệp được tách khỏi lỗi kết nối. Lỗi giao thức, I/O hoặc hết thời gian chờ khi đóng phiên không làm kết quả gửi thành thất bại. Ứng dụng không tự gửi lại.
- **Thư viện.** Giữ AntdUI 2.5.1, MailKit 5.2.0 và MimeKit.Core 5.2.0. Bỏ tham chiếu trực tiếp tới MimeKit tổng hợp, MimeKit.Cryptography và BouncyCastle vì dự án không gọi API ký hoặc mã hóa nội dung thư. Cấu hình TLS cho SMTP và IMAP vẫn được giữ.
- **Giao diện đọc thư.** `ReadMailForm` và `MailSummary` vẫn là phần chuẩn bị cho chức năng đọc thư. Xác thực được IMAP chưa có nghĩa là ứng dụng đã tải danh sách thư.

## 4. Kết quả kiểm tra

Kiểm tra bằng .NET SDK 11.0.101 trên Linux. Lệnh build và test nằm trong [README](README.md).

| Kiểm tra | Kết quả |
| --- | --- |
| Build Release bản gốc | 0 lỗi, 8 cảnh báo về null trong handler và hộp thoại chọn tệp |
| Build Release bản mới, bật `-warnaserror` | 0 lỗi, 0 cảnh báo |
| [MailValidationTests](EmailClient.Tests/MailValidationTests.cs) | 17 ca về thông tin đăng nhập, người nhận, tệp và HTML |
| [MailMessageFactoryTests](EmailClient.Tests/MailMessageFactoryTests.cs) | 2 ca ghi và đọc lại MIME, kiểm tra tiếng Việt, nội dung tệp và liên kết CID |
| [EmailServiceTests](EmailClient.Tests/EmailServiceTests.cs) | 12 ca về kết nối, xác thực, hủy, gửi và giải phóng tài nguyên |
| Xuất bản Windows x64 | Tạo được `EmailClient.exe` dạng GUI, cần .NET 11 Desktop Runtime trên máy chạy |

Tổng cộng 31/31 ca đạt. Kiểm thử mạng dùng client giả lập. Chưa chạy cửa sổ WinForms trên Windows và chưa kết nối Gmail thật.

### Các bước kiểm tra thủ công trên Windows

- Mở từng form trong Designer, kiểm tra thanh tiêu đề, vị trí các nút và phần hiển thị tệp ở các mức DPI.
- Thử đăng nhập với ô trống rồi với tài khoản thử nghiệm. Kiểm tra trạng thái các nút và việc ẩn lại mật khẩu.
- Chọn cùng tệp hai lần rồi gỡ tệp. Thử thay ảnh nội tuyến và tắt HTML để xem cảnh báo.
- Nếu thử gửi thật, dùng địa chỉ do bạn quản lý. Kiểm tra tiếng Việt, tệp đính kèm và ảnh nội tuyến trong thư nhận được.
- Đăng xuất rồi xác nhận không thể mở cửa sổ soạn thư trước lần đăng nhập tiếp theo.
