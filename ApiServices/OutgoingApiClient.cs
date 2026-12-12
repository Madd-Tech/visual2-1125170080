using System;
using System.Collections.Generic;
using System.Text;
using visual2_1125170080.Models;

namespace visual2_1125170080.ApiServices
{
    public class OutgoingApiClient : IDisposable
    {
        private readonly ApiConnector apiClient;

        public OutgoingApiClient(ApiSetting apiSettings)
        {
            apiClient = new ApiConnector(apiSettings);
        }

        public async Task<ApiResult<InquiryResponseDto>> CheckBalanceAsync(string accountNumber, CancellationToken cancellationToken = default)
        {
            var endpoint = $"/balance/check?accountNumber={Uri.EscapeDataString(accountNumber)}";
            return await apiClient.GetAsync<InquiryResponseDto>(endpoint, cancellationToken);
        }

        public async Task<ApiResult<TransferResponseDto>> TransferFundsAsync(TransferRequestDto request, CancellationToken cancellationToken = default)
        {
            return await apiClient.PostAsync<TransferRequestDto, TransferResponseDto>("/transfer/incoming", request, cancellationToken);
        }

        public async Task<ApiResult<TransferResponseDto>> CheckBalanceThenTransferAsync(TransferRequestDto request, CancellationToken cancellationToken = default)
        {
            // Outgoing: validasi saldo dari rekening sumber dana (debit)
            var balanceResult = await CheckBalanceAsync(request.SourceAccountNumber, cancellationToken);

            if (!balanceResult.IsSuccess || balanceResult.Data == null)
            {
                return new ApiResult<TransferResponseDto>
                {
                    IsSuccess = false,
                    StatusCode = balanceResult.StatusCode,
                    Message = $"Check balance failed: {balanceResult.Message}"
                };
            }

            if (balanceResult.Data.Balance < request.Amount)
            {
                return new ApiResult<TransferResponseDto>
                {
                    IsSuccess = false,
                    StatusCode = 400,
                    Message = "Insufficient balance for transfer."
                };
            }
            //jika saldo outgoing cukup, lanjut kirim dana ke rekening tujuan (credit)
            return await TransferFundsAsync(request, cancellationToken);
        }

        public void Dispose()
        {
            apiClient.Dispose();
        }
    }
}
