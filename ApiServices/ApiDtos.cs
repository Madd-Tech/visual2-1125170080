using System;
using System.Collections.Generic;
using System.Text;

namespace visual2_1125170080.ApiServices
{
    public class InquiryRequestDto
    {
        public string AccountNumber { get; set; } = string.Empty;
    }

    public class InquiryResponseDto
    {
        public string AccountNumber { get; set; } = string.Empty;
        public string AccountName { get; set; } = string.Empty;
        public double Balance { get; set; }
    }

    public class TransferRequestDto
    {
        public string SourceAccountNumber { get; set; } = string.Empty;
        public string DestinationAccountNumber { get; set; } = string.Empty;
        public double Amount { get; set; }
        public string Note { get; set; } = string.Empty;
    }

    public class TransferResponseDto
    {
        public string ReferenceNumber { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public double RemainingBalance { get; set; }
    }
    public class ApiResult<T>
    {
        public bool IsSuccess { get; set; }
        public int StatusCode { get; set; }
        public string Message { get; set; } = string.Empty;
        public T? Data { get; set; }
        public string RawResponse { get; set; } = string.Empty;
    }

}
