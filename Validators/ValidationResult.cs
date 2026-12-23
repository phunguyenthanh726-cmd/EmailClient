using System;
using System.Collections.Generic;
using System.Text;

namespace EmailClient.Validators
{
    /// <summary>
    /// Chứa kết quả và thông báo của kiểm tra dữ liệu 
    /// </summary>
    public class ValidationResult
    {
        public bool IsValid { get;  }
        public string ErrorMessage { get;} = string.Empty;
        public ValidationResult(bool isValid, string errorMessage)
        {
            IsValid = isValid;
            ErrorMessage = errorMessage;
        }

    }
}
