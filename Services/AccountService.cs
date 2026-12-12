using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using visual2_1125170080.Data;
using visual2_1125170080.Models;

namespace visual2_1125170080.Services
{
    internal interface IAccountService
    {
        Task<Account> getAccountById(Guid accountId);
        Task<Account> getAccountByNumber(string accountNumber);
        Task<List<Account>> getAccountsByUserId(Guid userId);
        Task saveAccount(Account account);
        Task deactivateAccount(Account account);
    }

    public class AccountService : IAccountService
    {
        private readonly AppDbContext db;
        private readonly User operatorUser;
        public AccountService(AppDbContext dbPassing, User operatorUserPassing)
        {
            db = dbPassing;
            operatorUser = operatorUserPassing;
        }
        public async Task<Account> getAccountById(Guid accountId)
        {
            Account? account = await db.Accounts.Include(a => a.User).FirstOrDefaultAsync(a => a.Id == accountId && !a.IsDeleted);
            return account;
        }
        public async Task<Account> getAccountByNumber(string accountNumber)
        {
            Account? account = await db.Accounts.Include(a => a.User).FirstOrDefaultAsync(a => a.AccountNumber == accountNumber && !a.IsDeleted);
            return account;
        }
        public async Task<List<Account>> getAccountsByUserId(Guid userId)
        {
            List<Account> accounts = await db.Accounts.Include(a => a.User).Where(a => a.UserId == userId && !a.IsDeleted).ToListAsync();
            return accounts;
        }
        public async Task saveAccount(Account account)
        {
            Account? existingAccount = await getAccountById(account.Id);
            if (existingAccount != null)
            {
                existingAccount.AccountName = account.AccountName;
                existingAccount.Purpose = account.Purpose;
                existingAccount.UserId = account.UserId;
                existingAccount.User = account.User;
                existingAccount.UpdateBy = operatorUser.Id;
                existingAccount.UpdateAt = DateTime.UtcNow;
                db.Accounts.Update(existingAccount);
            }
            else
            {
                account.CreateBy = operatorUser.Id;
                account.CreateAt = DateTime.UtcNow;
                account.IsDeleted = false;
                db.Accounts.Add(account);
                BalanceService balanceService = new BalanceService(db, operatorUser);
                await balanceService.initiateBalance(account);
                await balanceService.credit(account, 0, "Initial Balance", "Init");
            }
            await db.SaveChangesAsync();
        }
        public async Task deactivateAccount(Account account)
        {
            Account? existingAccount = await getAccountById(account.Id);
            if (existingAccount != null)
            {
                existingAccount.UpdateBy = operatorUser.Id;
                existingAccount.UpdateAt = DateTime.UtcNow;
                existingAccount.IsDeleted = true;
                db.Accounts.Update(existingAccount);
                await db.SaveChangesAsync();
            }
        }
    }
}