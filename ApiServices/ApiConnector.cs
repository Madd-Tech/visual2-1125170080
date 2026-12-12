using System;
using System.Collections.Generic;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using visual2_1125170080.Models;

namespace visual2_1125170080.ApiServices
{
    public class ApiConnector : IDisposable
    {
        private readonly HttpClient httpClient;
        private readonly JsonSerializerOptions serializerOptions = new()
        {
            PropertyNameCaseInsensitive = true
        };

        public ApiConnector(ApiSetting settings)
        {
            httpClient = new HttpClient
            {
                BaseAddress = new Uri(settings.BaseUrl),
                Timeout = TimeSpan.FromSeconds(settings.TimeoutSeconds)
            };
        }

        public async Task<ApiResult<TResponse>> GetAsync<TResponse>(string endpoint, CancellationToken cancellationToken = default)
        {
            try
            {
                var response = await httpClient.GetAsync(endpoint, cancellationToken);
                return await BuildResult<TResponse>(response, cancellationToken);
            }
            catch (TaskCanceledException ex)
            {
                return new ApiResult<TResponse>
                {
                    IsSuccess = false,
                    StatusCode = 408,
                    Message = $"Request timeout or canceled: {ex.Message}"
                };
            }
            catch (Exception ex)
            {
                return new ApiResult<TResponse>
                {
                    IsSuccess = false,
                    StatusCode = 500,
                    Message = ex.Message
                };
            }
        }

        public async Task<ApiResult<TResponse>> PostAsync<TRequest, TResponse>(string endpoint, TRequest request, CancellationToken cancellationToken = default)
        {
            try
            {
                var response = await httpClient.PostAsJsonAsync(endpoint, request, serializerOptions, cancellationToken);
                return await BuildResult<TResponse>(response, cancellationToken);
            }
            catch (TaskCanceledException ex)
            {
                return new ApiResult<TResponse>
                {
                    IsSuccess = false,
                    StatusCode = 408,
                    Message = $"Request timeout or canceled: {ex.Message}"
                };
            }
            catch (Exception ex)
            {
                return new ApiResult<TResponse>
                {
                    IsSuccess = false,
                    StatusCode = 500,
                    Message = ex.Message
                };
            }
        }

        private async Task<ApiResult<TResponse>> BuildResult<TResponse>(HttpResponseMessage response, CancellationToken cancellationToken)
        {
            var content = await response.Content.ReadAsStringAsync(cancellationToken);

            var result = new ApiResult<TResponse>
            {
                IsSuccess = response.IsSuccessStatusCode,
                StatusCode = (int)response.StatusCode,
                RawResponse = content,
                Message = response.ReasonPhrase ?? string.Empty
            };

            if (string.IsNullOrWhiteSpace(content))
            {
                return result;
            }

            try
            {
                result.Data = JsonSerializer.Deserialize<TResponse>(content, serializerOptions);
            }
            catch (JsonException)
            {
                result.Message = "Response received but failed to parse JSON.";
            }

            return result;
        }

        public void Dispose()
        {
            httpClient.Dispose();
        }
    }
}
