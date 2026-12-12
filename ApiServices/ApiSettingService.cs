using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using visual2_1125170080.Data;
using visual2_1125170080.Models;

namespace visual2_1125170080.ApiServices
{
    interface IApiSettingService
    {

        Task<List<ApiSetting>> List();
        Task<ApiSetting> GetById(Guid id);
        Task<ApiSetting> GetByCoopCode(string coopCode);
        Task AddOrUpdateApiSetting(ApiSetting apiSetting);
        Task DeleteApiSettingAsync(Guid apiSettingId);
    }

    public class ApiSettingService : IApiSettingService
    {
        private readonly AppDbContext db;
        public ApiSettingService(AppDbContext dbPassing)
        {
            db = dbPassing;
        }
        public async Task<List<ApiSetting>> List()
        {
            return await db.ApiSettings.ToListAsync();
        }
        public async Task<ApiSetting> GetById(Guid id)
        {
            return await db.ApiSettings.FindAsync(id);
        }
        public async Task<ApiSetting> GetByCoopCode(string coopCode)
        {
            return await db.ApiSettings.FirstOrDefaultAsync(x => x.CoopCode == coopCode);
        }

        public async Task AddOrUpdateApiSetting(ApiSetting apiSetting)
        {
            var existing = await db.ApiSettings.FindAsync(apiSetting.Id);
            if (existing == null)
            {
                await db.ApiSettings.AddAsync(apiSetting);
            }
            else
            {
                db.ApiSettings.Update(apiSetting);
            }
            await db.SaveChangesAsync();
        }

        public async Task DeleteApiSettingAsync(Guid apiSettingId)
        {
            var existing = await db.ApiSettings.FindAsync(apiSettingId);
            if (existing != null)
            {
                existing.IsDeleted = true;
                db.ApiSettings.Update(existing);
                await db.SaveChangesAsync();
            }
        }
    }
}
