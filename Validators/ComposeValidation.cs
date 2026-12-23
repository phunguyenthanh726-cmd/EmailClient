using EmailClient.Entities;
using MimeKit;
using System;
using System.Collections.Generic;
using System.Text;

namespace EmailClient.Validators
{
    /// <summary>
    /// Kiểm tra tính hợp lệ của dữ liệu soạn thư 
    /// </summary>
    public static class ComposeValidation
    {
        public static ServiceResult ValidateRecipient(string recipient)
        {
            if (string.IsNullOrWhiteSpace(recipient))
            {
                return new ServiceResult(false, "Nhập người gửi đi kìa thằng ml");
            }
            if(!MailboxAddress.TryParse(recipient, out MailboxAddress? mailboxAddress) 
                || mailboxAddress is null)
            {
                return new ServiceResult(false, "Mỗi cái email nhập cũng ngu");
            }
            if(!mailboxAddress.Address.Contains("@"))
            {
                return new ServiceResult(false, "Mày thấy email có ai không viết @ không?");
            }
            return new ServiceResult(true, "");
        }
        public static ServiceResult ValidateDraft(MailDraft draft)
        {
            ServiceResult result = ValidateRecipient(draft.To);
            if (!result.IsSuccess)
            {
                return result;
            }
            foreach(string path in draft.AttachmentsPaths)
            {
                if(!File.Exists(path))
                {
                    return new ServiceResult(false, "Tệp đính kèo đéo tồn tại");
                }
            }   
            if(draft.InlineImagePath is not null)
            {
                if (!draft.IsHtml)
                {
                    return new ServiceResult(false, "Bật html lên đcmm");
                }
                if(!File.Exists(draft.InlineImagePath))
                {
                    return new ServiceResult(false, "Đéo có ảnh này");
                }
            }
            return new ServiceResult(true, string.Empty);
        }
    }
}
