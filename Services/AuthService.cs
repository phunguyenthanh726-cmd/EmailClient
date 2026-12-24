using EmailClient.Entities;
using EmailClient.Validators;
using MailKit.Security;
using System;
using System.Collections.Generic;
using System.Net.Sockets;
using System.Text;
using MailKit.Net.Smtp;
namespace EmailClient.Services
{
    /// <summary>
    ///  Điều phối nghiệp vụ xác thực tài khoản và đăng nhập.
    /// </summary>
    public class AuthService
    {
        private readonly MailService mailService = new MailService();
        public async Task<ServiceResult> SignInAsync(
            string email,
            string appPassword)
        {
            ServiceResult result = LoginValidation.ValidationLogin(email, appPassword);
            if (!result.IsSuccess)
            {
                return result;
            }
            try 
            {
                await mailService.AuthenticateSmtpAsync(email, appPassword);
                await mailService.AuthenticateImapAsync(email, appPassword);
            }
            catch (AuthenticationException)
            {
                return new ServiceResult(false, "Xác thực tài khoản thất bại rồi ní");
            }
            catch (SocketException)
            {
                return new ServiceResult(false, "Không thể kết nối với máy chủ ní ơi");
            }
            catch (IOException)
            {
                return new ServiceResult(false, "Kết nối bị gián đoạn á ní");
            }
            catch (SmtpProtocolException)
            {
                return new ServiceResult(false,"Máy chủ SMTP đã ngắt kết nối.");
            }
            return new ServiceResult(true,string.Empty);
            
        }
    }
}
