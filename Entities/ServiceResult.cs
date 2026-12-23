using System;
using System.Collections.Generic;
using System.Text;

namespace EmailClient.Entities
{
    /// <summary>
    /// Chứa kết quả và thông báo của kiểm tra dữ liệu 
    /// </summary>
    public class ServiceResult
    {
        public bool IsSuccess { get;  }
        public string ErrorMessage { get;} = string.Empty;
        public ServiceResult(bool isValid, string errorMessage)
        {
            IsSuccess = isValid;
            ErrorMessage = errorMessage;
        }

    }
}
