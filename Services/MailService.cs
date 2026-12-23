    using System;
    using System.Collections.Generic;
    using System.Text;
    using MimeKit;
    using MailKit.Net.Smtp;
    using MailKit.Security;
    using MailKit;
    using System.Diagnostics;

    namespace EmailClient.Services
    {
        /// <summary>
        /// Class thực hiện giao tiếp mạng
        /// </summary>
        internal class MailService
        {


            public MimeMessage CreatePlainTextMessage(
                string fromEmail,
                string toEmail,
                string subject,
                string content)
            {
                MimeMessage message = new MimeMessage();
                MailboxAddress sender = new MailboxAddress("", fromEmail);
                message.From.Add(sender);
                MailboxAddress receiver = MailboxAddress.Parse(toEmail);
                message.To.Add(receiver);
                message.Subject=subject;
                TextPart body = new TextPart();
                body.Text =content;
                message.Body =body;
                return message;
            }


            public async Task SendEmailAsync(
                MimeMessage message,
                string authorEmail,
                string appPassword)
            {
                using SmtpClient smtp = new SmtpClient();
                try
                {
                    await smtp.ConnectAsync(
                        "smtp.gmail.com",
                        587,
                        SecureSocketOptions.StartTls);
                    await smtp.AuthenticateAsync(authorEmail, appPassword);
                    SendRequest request = new SendRequest(message);
                    await smtp.SendAsync(request);
                }
                finally
                {
                    await DisconnectSafelyAsync(smtp);
                }
            }


            public async Task AuthenticateSmtpAsync(
                string email,
                string appPassword)
            {
                using SmtpClient smtp = new SmtpClient();
                try
                {
                    await smtp.ConnectAsync("smtp.gmail.com", 587,SecureSocketOptions.StartTls);
                    await smtp.AuthenticateAsync(email, appPassword);
                }
                finally
                {
                    await DisconnectSafelyAsync(smtp);
                }
            }
            private async Task DisconnectSafelyAsync(SmtpClient smtp)
            {
                if (!smtp.IsConnected)
                {
                    return;
                }
                try
                {
                await smtp.DisconnectAsync(true);
                }
                catch(Exception ex)
                {
                    Debug.WriteLine(ex.GetType().Name);
                }
            }
        }
    }
