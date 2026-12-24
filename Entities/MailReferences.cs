using System;
using System.Collections.Generic;
using System.Text;

namespace EmailClient.Entities
{
    /// <summary>
    /// Chứa định danh email giúp truy xuất lại email trên máy chủ  
    /// </summary>
    public class MailReferences
    {
        public uint? ImapUid {  get; set; }
        public uint? ImapUidValidity {  get; set; }
    }
}
