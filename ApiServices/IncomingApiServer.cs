using System;
using System.Collections.Generic;
using System.Net;
using System.Text;
using System.Text.Json;
using visual2_1125170080.Data;
using visual2_1125170080.Services;
using visual2_1125170080.Models;
using Microsoft.EntityFrameworkCore;

namespace visual2_1125170080.ApiServices
{
    public class IncomingApiServer : IDisposable
    {
        private readonly HttpListener listener;
        private readonly CancellationTokenSource cancellationTokenSource = new();
        private Task? worker;

        public IncomingApiServer(string prefix)
        {
            listener = new HttpListener();
            listener.Prefixes.Add(prefix);
        }

        public void Start()
        {
            if (listener.IsListening)
            {
                return;
            }

            listener.Start();
            worker = Task.Run(() => ListenAsync(cancellationTokenSource.Token));
        }

        private async Task ListenAsync(CancellationToken cancellationToken)
        {
            while (!cancellationToken.IsCancellationRequested)
            {
                HttpListenerContext context;
                try
                {
                    context = await listener.GetContextAsync();
                }
                catch (HttpListenerException)
                {
                    break;
                }
                catch (ObjectDisposedException)
                {
                    break;
                }

                _ = Task.Run(() => HandleRequestAsync(context, cancellationToken), cancellationToken);
            }
        }

        private static async Task HandleRequestAsync(HttpListenerContext context, CancellationToken cancellationToken)
        {
            var path = context.Request.Url?.AbsolutePath ?? string.Empty;
            if (!string.Equals(path, "/transfer/incoming", StringComparison.OrdinalIgnoreCase))
            {
                await WriteJsonAsync(context, HttpStatusCode.NotFound, new TransferResponseDto
                {
                    Status = "Failed",
                    Message = "Endpoint not found."
                }, cancellationToken);
                return;
            }

            if (!string.Equals(context.Request.HttpMethod, "POST", StringComparison.OrdinalIgnoreCase))
            {
                await WriteJsonAsync(context, HttpStatusCode.MethodNotAllowed, new TransferResponseDto
                {
                    Status = "Failed",
                    Message = "Method not allowed."
                }, cancellationToken);
                return;
            }

            try
            {
                using var reader = new StreamReader(context.Request.InputStream, context.Request.ContentEncoding);
                var requestBody = await reader.ReadToEndAsync();

                var transferRequest = JsonSerializer.Deserialize<TransferRequestDto>(requestBody, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                if (transferRequest == null || string.IsNullOrWhiteSpace(transferRequest.DestinationAccountNumber) || transferRequest.Amount <= 0)
                {
                    await WriteJsonAsync(context, HttpStatusCode.BadRequest, new TransferResponseDto
                    {
                        Status = "Failed",
                        Message = "Invalid transfer request payload."
                    }, cancellationToken);
                    return;
                }

                using var db = new AppDbContext();
                var destinationAccount = await db.Accounts
                    .Include(a => a.User)
                    .FirstOrDefaultAsync(a => a.AccountNumber == transferRequest.DestinationAccountNumber && !a.IsDeleted, cancellationToken);

                if (destinationAccount == null)
                {
                    await WriteJsonAsync(context, HttpStatusCode.NotFound, new TransferResponseDto
                    {
                        Status = "Failed",
                        Message = "Destination account not found."
                    }, cancellationToken);
                    return;
                }

                var operatorUser = destinationAccount.User ?? await db.Users.FirstOrDefaultAsync(cancellationToken);
                if (operatorUser == null)
                {
                    await WriteJsonAsync(context, HttpStatusCode.InternalServerError, new TransferResponseDto
                    {
                        Status = "Failed",
                        Message = "No operator user available for audit trail."
                    }, cancellationToken);
                    return;
                }

                var balanceService = new BalanceService(db, operatorUser);
                var incomingNote = string.IsNullOrWhiteSpace(transferRequest.Note)
                    ? $"Incoming transfer from {transferRequest.SourceAccountNumber}"
                    : transferRequest.Note;

                var updatedBalance = await balanceService.credit(
                    destinationAccount,
                    transferRequest.Amount,
                    "Incoming Transfer",
                    incomingNote);

                await WriteJsonAsync(context, HttpStatusCode.OK, new TransferResponseDto
                {
                    ReferenceNumber = $"IN-{DateTime.UtcNow:yyyyMMddHHmmssfff}",
                    Status = "Success",
                    Message = "Incoming transfer received successfully.",
                    RemainingBalance = updatedBalance.Amount
                }, cancellationToken);
            }
            catch (Exception ex)
            {
                await WriteJsonAsync(context, HttpStatusCode.InternalServerError, new TransferResponseDto
                {
                    Status = "Failed",
                    Message = ex.Message
                }, cancellationToken);
            }
        }

        private static async Task WriteJsonAsync(HttpListenerContext context, HttpStatusCode statusCode, TransferResponseDto payload, CancellationToken cancellationToken)
        {
            var json = JsonSerializer.Serialize(payload);
            var buffer = Encoding.UTF8.GetBytes(json);

            context.Response.StatusCode = (int)statusCode;
            context.Response.ContentType = "application/json";
            context.Response.ContentEncoding = Encoding.UTF8;
            context.Response.ContentLength64 = buffer.Length;
            await context.Response.OutputStream.WriteAsync(buffer, cancellationToken);
            context.Response.Close();
        }

        public void Dispose()
        {
            cancellationTokenSource.Cancel();

            if (listener.IsListening)
            {
                listener.Stop();
            }

            listener.Close();
            cancellationTokenSource.Dispose();
        }
    }
}
