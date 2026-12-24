    using System;
using System.Collections.Generic;
using System.Text;

namespace EmailClient.Entities
{
    /// <summary>
    /// Chứa dữ liệu của email đang được soạn
    /// </summary>
    public class MailDraft
    {
        public string To { get; set; } = string.Empty;
        public string Subject { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public bool IsHtml { get; set; }
        public List<string> AttachmentsPaths { get; set; } =
            new List<string>();
        public string? InlineImagePath { get; set; } = null;
    }
}
