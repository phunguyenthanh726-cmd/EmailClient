using System;
using System.Collections.Generic;
using System.Text;

namespace EmailClient.Validators
{
    /// <summary>
    /// Kiểm tra tính hợp lệ của dữ liệu đăng nhập 
    /// </summary>
    public static class LoginValidation
    {
        public static bool IsEmailEmpty(string email)
        {
            return string.IsNullOrWhiteSpace(email);
        }
        public static bool IsPasswordEmpty(string appPassword)
        {
            return string.IsNullOrWhiteSpace(appPassword);
        }
        public static ValidationResult ValidationLogin(string email, string appPassword)
        {
            if (IsEmailEmpty(email))
            {
                return new ValidationResult(false, "Email không được để trống");
            }
            if (IsPasswordEmpty(appPassword))
            {
                return new ValidationResult(false, "Mật khẩu ứng dụng không được để trống");
            }
            return new ValidationResult(true, string.Empty);
        }
    }
}
