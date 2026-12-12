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
        Task<double> getLastBalance();
        Task<double> getLastBalance(string transactionName);
        Task<double> getLastBalance(Account account, string transactionName);
        Task<Balance> getBalanceByAccountId(Guid accountId);
        Task<Balance> credit(Account account, double amount, string transactionName, string note);
        Task<Balance> debit(Account account, double amount, string transactionName, string note);
        Task<List<BalanceHistory>> getBalanceHistory();
        Task<List<BalanceHistory>> getBalanceHistory(Account account);
        Task<List<BalanceHistory>> getBalanceHistory(Account account, string transactionName);
        Task<List<BalanceHistory>> getBalanceHistory(Account account, string transactionName,
            DateTime startDate, DateTime endDate);
        Task initiateBalance(Account account);
        Task saveBalanceHistory(string transactionName, Balance balance, double previousBalance,
            double amount, bool isOutgoing, string note);
        Task<BalanceHistory?> getBalanceHistoryById(Guid historyId);
        Task<Balance> updateTransaction(Guid historyId, double newAmount, string note);
        Task<Balance> deleteTransaction(Guid historyId);
    }

    public class BalanceService : IBalanceService
    {
        private readonly AppDbContext db;
        private readonly User operatorUser;
        public BalanceService(AppDbContext dbPassing, User operatorUserPassing)
        {
            db = dbPassing;
            operatorUser = operatorUserPassing;
        }

        public async Task<Balance> credit(Account account, double amount, string transactionName, string note)
        {
            double previousBalance = 0;
            double newBalance = 0;
            Balance balance = await getBalanceByAccountId(account.Id);
            previousBalance = balance.Amount;
            balance.Amount += amount;
            newBalance = balance.Amount;
            db.Balances.Update(balance);

            await saveBalanceHistory(transactionName, balance, previousBalance, amount, false, note);

            await db.SaveChangesAsync();
            return balance;
        }

        public async Task<Balance> debit(Account account, double amount, string transactionName, string note)
        {
            double previousBalance = 0;
            double newBalance = 0;
            if (amount <= 0)
                throw new ArgumentException("Nominal harus lebih dari 0");
            Balance balance = await getBalanceByAccountId(account.Id)
                ?? throw new InvalidOperationException("Saldo untuk account ini tidak ditemukan");
            if (amount > balance.Amount)
                throw new InvalidOperationException("Saldo tidak mencukupi");
            previousBalance = balance.Amount;
            balance.Amount -= amount;
            newBalance = balance.Amount;
            db.Balances.Update(balance);

            await saveBalanceHistory(transactionName, balance, previousBalance, amount, true, note);

            await db.SaveChangesAsync();
            return balance;
        }

        public async Task<Balance?> getBalanceByAccountId(Guid accountId)
        {
            return await db.Balances.Include(b => b.Account)
                .FirstOrDefaultAsync(b => b.AccountId == accountId
                    && !b.Account.IsDeleted);
        }

        public async Task<List<BalanceHistory>> getBalanceHistory()
        {
            return await db.BalanceHistories.Include(bh => bh.Balance)
                .Include(bh => bh.Balance.Account)
                .Where(bh => !bh.Balance.Account.IsDeleted)
                .ToListAsync();
        }

        public async Task<List<BalanceHistory>> getBalanceHistory(Account account)
        {
            return await db.BalanceHistories.Include(bh => bh.Balance)
                .Include(bh => bh.Balance.Account)
                .Where(bh => bh.Balance.AccountId == account.Id
                    && !bh.Balance.Account.IsDeleted)
                .ToListAsync();
        }

        public async Task<List<BalanceHistory>> getBalanceHistory(Account account, string transactionName)
        {
            return await db.BalanceHistories.Include(bh => bh.Balance)
                .Include(bh => bh.Balance.Account)
                .Where(bh => bh.Balance.AccountId == account.Id
                    && bh.TransactionName == transactionName
                    && !bh.IsDeleted
                    && !bh.Balance.Account.IsDeleted)
                .OrderByDescending(bh => bh.CreateAt)
                .ToListAsync();
        }

        public async Task<List<BalanceHistory>> getBalanceHistory(Account? account, string transactionName, DateTime startDate, DateTime endDate)
        {
            if (account == null)
            {
                if (transactionName == "All")
                {
                    return await db.BalanceHistories.Include(bh => bh.Balance)
                        .Include(bh => bh.Balance.Account)
                        .Where(bh => bh.CreateAt >= startDate
                            && bh.CreateAt <= endDate
                            && !bh.Balance.Account.IsDeleted)
                        .ToListAsync();
                }
                else
                {
                    return await db.BalanceHistories.Include(bh => bh.Balance)
                    .Include(bh => bh.Balance.Account)
                    .Where(bh => bh.TransactionName == transactionName
                        && bh.CreateAt >= startDate
                        && bh.CreateAt <= endDate
                        && !bh.Balance.Account.IsDeleted)
                    .ToListAsync();
                }
            }
            else
            {
                if (transactionName == "All")
                {
                    return await db.BalanceHistories.Include(bh => bh.Balance)
                        .Include(bh => bh.Balance.Account)
                        .Where(bh => bh.Balance.AccountId == account.Id
                            && bh.CreateAt >= startDate
                            && bh.CreateAt <= endDate
                            && !bh.Balance.Account.IsDeleted)
                        .ToListAsync();
                }
                else
                {
                    return await db.BalanceHistories.Include(bh => bh.Balance)
                    .Include(bh => bh.Balance.Account)
                    .Where(bh => bh.Balance.AccountId == account.Id
                        && bh.TransactionName == transactionName
                        && bh.CreateAt >= startDate
                        && bh.CreateAt <= endDate
                        && !bh.Balance.Account.IsDeleted)
                    .ToListAsync();
                }
            }
        }

        public async Task<double> getLastBalance()
        {

            return await db.Balances.Include(b => b.Account)
                .Where(a => !a.Account.IsDeleted)
                .SumAsync(b => b.Amount);
        }

        public async Task<double> getLastBalance(string transactionName)
        {
            return await db.Balances.Include(b => b.Account)
                .Where(a => !a.Account.IsDeleted && a.BalanceHistories
                    .Any(bh => bh.TransactionName == transactionName))
                .SumAsync(b => b.Amount);
        }

        public async Task<double> getLastBalance(Account account, string transactionName)
        {
            if (transactionName == "All")
            {
                return await db.Balances.Include(b => b.Account)
                    .Where(a => a.Id == account.Id && !a.Account.IsDeleted)
                    .SumAsync(b => b.Amount);
            }
            else
            {
                return await db.Balances.Include(b => b.Account)
                    .Where(a => a.Id == account.Id && !a.Account.IsDeleted && a.BalanceHistories
                        .Any(bh => bh.TransactionName == transactionName))
                    .SumAsync(b => b.Amount);
            }
        }

        public async Task initiateBalance(Account account)
        {
            Balance balance = new Balance
            {
                AccountId = account.Id,
                Amount = 0
            };
            db.Balances.Add(balance);
            await db.SaveChangesAsync();
        }

        public async Task saveBalanceHistory(string transactionName, Balance balance, double previousBalance, double amount, bool isOutgoing, string note)
        {
            BalanceHistory balanceHistory = new BalanceHistory
            {
                Id = Guid.NewGuid(),
                BalanceId = balance.Id,
                TransactionName = transactionName,
                AmountDiff = amount,
                LastAmount = previousBalance,
                CurrentAmount = balance.Amount,
                CreateBy = operatorUser.Id,
                CreateAt = DateTime.UtcNow,
                IsOutgoing = isOutgoing,
                Note = note
            };
            db.BalanceHistories.Add(balanceHistory);
            await db.SaveChangesAsync();
        }
    

        public async Task<BalanceHistory?> getBalanceHistoryById(Guid historyId)
        {
            return await db.BalanceHistories.Include(bh => bh.Balance)
                .ThenInclude(b => b.Account)
                .FirstOrDefaultAsync(bh => bh.Id == historyId && !bh.IsDeleted);
        }

        // Update: ubah nominal/catatan transaksi, saldo & riwayat setelahnya ikut disesuaikan
        public async Task<Balance> updateTransaction(Guid historyId, double newAmount, string note)
        {
            if (newAmount <= 0)
                throw new ArgumentException("Nominal harus lebih dari 0");

            BalanceHistory history = await getEditableHistory(historyId);
            double delta = signedAmount(history.IsOutgoing, newAmount) - signedAmount(history.IsOutgoing, history.AmountDiff);

            Balance balance = await applyDelta(history, delta, includeSelf: true);
            history.AmountDiff = newAmount;
            history.Note = note;
            history.UpdateAt = DateTime.UtcNow;
            history.UpdateBy = operatorUser.Id;

            await db.SaveChangesAsync();
            return balance;
        }

        // Delete: batalkan transaksi (soft delete), efeknya ke saldo dikembalikan
        public async Task<Balance> deleteTransaction(Guid historyId)
        {
            BalanceHistory history = await getEditableHistory(historyId);
            double delta = -signedAmount(history.IsOutgoing, history.AmountDiff);

            Balance balance = await applyDelta(history, delta, includeSelf: false);
            history.IsDeleted = true;
            history.DeleteAt = DateTime.UtcNow;
            history.DeleteBy = operatorUser.Id;

            await db.SaveChangesAsync();
            return balance;
        }

        private static double signedAmount(bool isOutgoing, double amount) => isOutgoing ? -amount : amount;

        private async Task<BalanceHistory> getEditableHistory(Guid historyId)
        {
            BalanceHistory history = await getBalanceHistoryById(historyId)
                ?? throw new InvalidOperationException("Transaksi tidak ditemukan");
            if (!operatorUser.IsSystemMaster && history.Balance.Account.UserId != operatorUser.Id)
                throw new InvalidOperationException("Anda tidak berhak mengubah transaksi ini");
            return history;
        }

        // Geser saldo dan running balance (LastAmount/CurrentAmount) riwayat sesudahnya sebesar delta
        private async Task<Balance> applyDelta(BalanceHistory history, double delta, bool includeSelf)
        {
            Balance balance = history.Balance;
            List<BalanceHistory> laterHistories = await db.BalanceHistories
                .Where(bh => bh.BalanceId == history.BalanceId
                    && !bh.IsDeleted
                    && bh.Id != history.Id
                    && bh.CreateAt > history.CreateAt)
                .ToListAsync();

            bool wouldGoNegative = balance.Amount + delta < 0
                || (includeSelf && history.CurrentAmount + delta < 0)
                || laterHistories.Any(bh => bh.CurrentAmount + delta < 0);
            if (wouldGoNegative)
                throw new InvalidOperationException("Saldo tidak mencukupi untuk perubahan ini");

            balance.Amount += delta;
            if (includeSelf)
                history.CurrentAmount += delta;
            foreach (BalanceHistory later in laterHistories)
            {
                later.LastAmount += delta;
                later.CurrentAmount += delta;
            }
            return balance;
        }
    }
}
