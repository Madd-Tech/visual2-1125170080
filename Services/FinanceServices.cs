using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using visual2_1125170080.Data;
using visual2_1125170080.Models;

namespace visual2_1125170080.Services
{
    public interface IFinanceService
    {
        public Task<FinanceSetting?> GetFinanceSettingByCoopCode(string coopCode);
        public Task<FinanceSetting?> SaveOrUpdateAsync(FinanceSetting financeSetting);
        public Task<FinanceSetting?> GetFinanceSettingByUserId(Guid userId);
    }

    public class FinanceService : IFinanceService
    {
        private readonly AppDbContext db;
        private readonly User? oprUser;
        public FinanceService(AppDbContext dbPassing, User? oprUser)
        {
            this.db = dbPassing;
            this.oprUser = oprUser;
        }
        public async Task<FinanceSetting?> GetFinanceSettingByCoopCode(string coopCode)
        {
            return await db.FinanceSettings.FirstOrDefaultAsync(fs => fs.CoopCode == coopCode);
        }
        public async Task<FinanceSetting?> SaveOrUpdateAsync(FinanceSetting financeSetting)
        {
            var existingSetting = await db.FinanceSettings.FindAsync(financeSetting.Id);
            if (existingSetting != null)
            {
                // Update existing setting
                existingSetting.AdminFee = financeSetting.AdminFee;
                existingSetting.InhouseFee = financeSetting.InhouseFee;
                existingSetting.AcrossFee = financeSetting.AcrossFee;
                existingSetting.MinimumTransferAmount = financeSetting.MinimumTransferAmount;
                existingSetting.MaximumTransferAmount = financeSetting.MaximumTransferAmount;
                existingSetting.MaximumTransferLimit = financeSetting.MaximumTransferLimit;
                existingSetting.MaximumTransferCount = financeSetting.MaximumTransferCount;
                existingSetting.CoopCode = financeSetting.CoopCode;
                existingSetting.UserId = financeSetting.UserId;
                db.FinanceSettings.Update(existingSetting);
            }
            else
            {
                // Add new setting
                financeSetting.UserId = oprUser?.Id ?? Guid.Empty;
                await db.FinanceSettings.AddAsync(financeSetting);
            }
            await db.SaveChangesAsync();
            return financeSetting;
        }
        public async Task<FinanceSetting?> GetFinanceSettingByUserId(Guid userId)
        {
            var user = await db.Users.FindAsync(userId);
            if (user == null) return null;
            return await db.FinanceSettings.FirstOrDefaultAsync(fs => fs.CoopCode == user.CoopCode);
        }
    }

}
