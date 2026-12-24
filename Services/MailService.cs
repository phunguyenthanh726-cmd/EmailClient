using EmailClient.Entities;
using MimeKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using MailKit;
using System.Diagnostics;
using MailKit.Net.Imap;
using MailKit.Search;


namespace EmailClient.Services
{
    /// <summary>
    /// Class thực hiện giao tiếp mạng
    /// </summary>
    internal class MailService
    {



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
                await smtp.ConnectAsync("smtp.gmail.com", 587, SecureSocketOptions.StartTls);
                await smtp.AuthenticateAsync(email, appPassword);
            }
            finally
            {
                await DisconnectSafelyAsync(smtp);
            }
        }
        private async Task DisconnectSafelyAsync(IMailService smtp)
        {
            if (!smtp.IsConnected)
            {
                return;
            }
            try
            {
                await smtp.DisconnectAsync(true);
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.GetType().Name);
            }
        }
        public async Task<ImapClient> AuthenticateImapAsync(string email,string password)
        {
            ImapClient imap = new ImapClient();
            try
            {
                await ConnectAuthImapAsync(imap,email,password);
            }
            finally
            {
                await DisconnectSafelyAsync(imap);
            }
            return imap;
        }
        private async Task ConnectAuthImapAsync(
            ImapClient imap,
            string email,
            string appPassword)
        {
            await imap.ConnectAsync("imap.gmail.com", 993,SecureSocketOptions.SslOnConnect);
            await imap.AuthenticateAsync(email, appPassword);
        }
     
    }
}
