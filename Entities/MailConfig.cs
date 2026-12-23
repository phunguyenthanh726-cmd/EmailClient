using System;
using System.Collections.Generic;
using System.Text;

namespace EmailClient.Entities
{
    /// <summary>
    ///  Chứa thông tin của phiên đăng nhập
    /// </summary>
    public class MailConfig
    {
        public string Email { get; set; } = string.Empty;
        public string AppPassword { get; set; } = string.Empty;
    }
}
