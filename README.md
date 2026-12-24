# EmailClient · NT106 Mail Quest

Ứng dụng WinForms (C# / .NET 11) thực hành lập trình mạng với Gmail sử dụng **MailKit** & **MimeKit**, hoàn thiện đầy đủ nội dung **Lab 5 (Bài 1–6)** và bài tập thực hành **Chương 5**.

**Mở [EmailClient.slnx](EmailClient.slnx)** để làm việc với toàn bộ solution gồm 3 project.

## Tính năng chính

| Thành phần | Mô tả |
| --- | --- |
| **SMTP & Nhật ký phiên (`smtp.log`)** | Xác thực và gửi thư qua `smtp.gmail.com:587` (`StartTls`), ghi phiên SMTP bằng `ProtocolLogger("smtp.log")` với `RedactSecrets = true`. |
| **Soạn thư & Trả lời chuẩn RFC 5322** | Hỗ trợ tiếng Việt có dấu (UTF-8 / RFC 2047), văn bản thuần, HTML, nhiều tệp đính kèm, ảnh nhúng nội tuyến (`cid:`) và trả lời giữ nguyên chuỗi hội thoại (`In-Reply-To`, `References`, tiền tố `Re:`). |
| **IMAP (`imap.gmail.com:993`)** | Đăng nhập SSL/TLS, tải tối đa `limit` thư mới nhất, lọc thư chưa đọc trực tiếp trên máy chủ (`SearchQuery.NotSeen`), mở thư an toàn và tự động gắn cờ `MessageFlags.Seen` đồng bộ lên Gmail. |
| **POP3 (`pop.gmail.com:995`)** | Chuyển đổi linh hoạt IMAP / POP3 trước khi đăng nhập, tự động điền host/cổng, vô hiệu hóa lọc chưa đọc với POP3, tải `limit` thư mới nhất theo chiều ngược và mở thư qua `UIDL` ổn định. |
| **Đọc thư an toàn & Tải tệp đính kèm** | Làm sạch HTML (chặn `<script>`, `<iframe>`, `on*`, `javascript:`, tài nguyên mạng ngoài), giải mã ảnh `cid:` nội tuyến sang `data:` URI an toàn, chặn điều hướng `WebBrowser`, tải tệp đính kèm qua `SaveFileDialog`. |

## Kiến trúc hệ thống

| Project | Trách nhiệm |
| --- | --- |
| [EmailClient](EmailClient/) | Tầng giao diện WinForms (`MainForm`, `ComposeMailForm`, `ReadMailForm`), vòng đời trạng thái UI, `MailOperation`, `CartoonTheme`. Không chứa logic kết nối MailKit trực tiếp. |
| [EmailClient.Core](EmailClient.Core/) | Tầng nghiệp vụ thuần (.NET 11, không phụ thuộc WinForms/AntdUI): Entities (`MailCredentials`, `MailSession`, `MailMessageReference`, `MailSummary`, `MailDetail`, `MailAttachment`, `MailDraft`, `MailReplyContext`, `MailResult`), Validators (`CredentialsValidator`, `MailDraftValidator`, `InboxRequestValidator`), Services (`EmailService`, `GmailTransport`, `GmailServer`, `MailMessageFactory`, `MailMessageParser`, `HtmlMailSanitizer`). |
| [EmailClient.Tests](EmailClient.Tests/) | Kiểm thử đơn vị bằng xUnit & NSubstitute cho xác thực, SMTP/IMAP/POP3, lọc/đánh dấu đã đọc, mở thư, tải tệp đính kèm, làm sạch HTML, MIME tiếng Việt/`cid:` và RFC 5322 Reply. |

## Chạy trên Windows

Cài .NET 11 SDK (cùng workload **.NET desktop development** nếu dùng Visual Studio). Đặt **EmailClient** làm startup project và nhấn F5, hoặc chạy lệnh:

```powershell
dotnet restore EmailClient.slnx
dotnet build EmailClient.slnx -c Release -warnaserror --no-restore
dotnet run --project EmailClient/EmailClient.csproj -c Release --no-build
```

### Lưu ý bảo mật

- Sử dụng [Mật khẩu ứng dụng (App Password) của Google](https://support.google.com/accounts/answer/185833?hl=vi); tuyệt đối không lưu mật khẩu trong mã nguồn hay commit tệp `smtp.log`.
- Tệp `*.log` (bao gồm `smtp.log`) đã được loại trừ trong `.gitignore`.

## Kiểm thử tự động

```powershell
dotnet test EmailClient.Tests/EmailClient.Tests.csproj -c Release
```

Bộ kiểm thử chạy độc lập không cần tài khoản Gmail hay kết nối Internet (dùng MailKit giả lập bằng NSubstitute kết hợp MimeKit thật trong bộ nhớ).
