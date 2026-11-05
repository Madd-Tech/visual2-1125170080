using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using visual2_1125170080.Data;
using visual2_1125170080.Models;

namespace visual2_1125170080.Services
{
    public interface IBalanceService
    {
        Task<Balance?> GetBalanceAsync();
        Task<List<BalanceHistory>> GetHistoriesAsync();
        Task<List<string>> GetTransactionNamesAsync();
        Task<BalanceHistory?> GetLastBalance();
        Task<BalanceHistory?> GetLastBalance(string transactionName);
    }

    public class BalanceService : IBalanceService
    {
        private readonly AppDbContext db;
        private readonly User? operatorUser;

        public BalanceService(AppDbContext dbPassing, User? operatorUserPassing)
        {
            db = dbPassing;
            operatorUser = operatorUserPassing;
        }

        // Saldo milik user yang login; kalau user belum punya saldo, pakai saldo dari data seed
        public async Task<Balance?> GetBalanceAsync()
        {
            Balance? balance = null;
            if (operatorUser != null)
            {
                balance = await db.Balances
                    .Include(b => b.User)
                    .FirstOrDefaultAsync(b => b.UserId == operatorUser.Id);
            }

            if (balance == null)
            {
                balance = await db.Balances
                    .Include(b => b.User)
                    .FirstOrDefaultAsync();
            }
            return balance;
        }

        public async Task<List<BalanceHistory>> GetHistoriesAsync()
        {
            Balance? balance = await GetBalanceAsync();
            if (balance == null)
            {
                return new List<BalanceHistory>();
            }

            return await db.BalanceHistories
                .Where(h => h.BalanceId == balance.Id && !h.IsDeleted)
                .OrderByDescending(h => h.CreateAt)
                .ToListAsync();
        }

        public async Task<List<string>> GetTransactionNamesAsync()
        {
            Balance? balance = await GetBalanceAsync();
            if (balance == null)
            {
                return new List<string>();
            }

            return await db.BalanceHistories
                .Where(h => h.BalanceId == balance.Id && !h.IsDeleted)
                .Select(h => h.TransactionName)
                .Distinct()
                .OrderBy(name => name)
                .ToListAsync();
        }

        // Polymorphism (method overloading): nama method sama, parameter berbeda

        // Versi 1: transaksi terakhir dari semua jenis transaksi
        public async Task<BalanceHistory?> GetLastBalance()
        {
            Balance? balance = await GetBalanceAsync();
            if (balance == null)
            {
                return null;
            }

            return await db.BalanceHistories
                .Where(h => h.BalanceId == balance.Id && !h.IsDeleted)
                .OrderByDescending(h => h.CreateAt)
                .FirstOrDefaultAsync();
        }

        // Versi 2: transaksi terakhir untuk nama transaksi tertentu
        public async Task<BalanceHistory?> GetLastBalance(string transactionName)
        {
            Balance? balance = await GetBalanceAsync();
            if (balance == null)
            {
                return null;
            }

            return await db.BalanceHistories
                .Where(h => h.BalanceId == balance.Id && !h.IsDeleted && h.TransactionName == transactionName)
                .OrderByDescending(h => h.CreateAt)
                .FirstOrDefaultAsync();
        }
    }
}
