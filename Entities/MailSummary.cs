using System;
using System.Collections.Generic;
using System.Text;
using System.Timers;
namespace EmailClient.Entities
{
    /// <summary>
    /// Chứa thông tin tóm tắt của thư
    /// </summary>
    public class MailSummary
    {
        public MailReferences mailReferences {  get; set; } =
            new MailReferences();
        public string From { get; set; } = string.Empty;
        public string Subject { get; set; } = string.Empty;
        public DateTimeOffset Date { get; set; }
        public bool? IsSeen {  get; set; }
    } 
}
