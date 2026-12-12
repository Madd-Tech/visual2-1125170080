using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using visual2_1125170080.Data;
using visual2_1125170080.Models;

namespace visual2_1125170080.Services
{
    public interface IMasterDataServices
    {
        Task<List<SideMenu>> GetSideMenusAsync();

        public interface IMasterDataService
        {
            Task<List<Role>> GetRolesAsync();
            Task<List<SideMenu>> GetSideMenusAsync();
            Task<Role?> GetRoleByIdAsync(Guid roleId);
            Task<SideMenu?> GetSideMenuByIdAsync(Guid sideMenuId);
            Task AddOrUpdateRole(Role role);
            Task DeleteRoleAsync(Guid roleId);
            Task AddOrUpdateSideMenu(SideMenu sideMenu);
            Task DeleteSideMenuAsync(Guid sideMenuId);
            Task InsertSeedRole();
            Task InsertSeedSideMenu();
        }

        public class MasterDataService : IMasterDataService
        {
            private readonly AppDbContext db;
            private readonly User operatorUser;
            public MasterDataService(AppDbContext dbPassing, User operatorUserPassing)
            {
                db = dbPassing;
                operatorUser = operatorUserPassing;
            }

            public async Task AddOrUpdateRole(Role role)
            {
                // BaseEntity.Id selalu diisi Guid.NewGuid(), jadi Guid.Empty tidak bisa
                // dipakai untuk membedakan data baru. Cek langsung ke database.
                bool exists = await db.Roles.AnyAsync(r => r.Id == role.Id);
                if (!exists)
                {
                    role.CreateBy = operatorUser?.Id;
                    role.CreateAt = DateTime.UtcNow;
                    await db.Roles.AddAsync(role);
                }
                else
                {
                    role.UpdateBy = operatorUser?.Id;
                    role.UpdateAt = DateTime.UtcNow;
                    db.Roles.Update(role);
                }
                await db.SaveChangesAsync();
            }

            public async Task AddOrUpdateSideMenu(SideMenu sideMenu)
            {
                //bool exists = await db.SideMenus.AnyAsync(sm => sm.Id == sideMenu.Id);
                if (sideMenu.CreateBy == null)
                {
                    sideMenu.CreateBy = operatorUser?.Id;
                    sideMenu.CreateAt = DateTime.UtcNow;
                    await db.SideMenus.AddAsync(sideMenu);
                }
                else
                {
                    sideMenu.UpdateBy = operatorUser?.Id;
                    sideMenu.UpdateAt = DateTime.UtcNow;
                    db.SideMenus.Update(sideMenu);
                }
                await db.SaveChangesAsync();
            }

            public async Task DeleteRoleAsync(Guid roleId)
            {
                Role role = await db.Roles.FindAsync(roleId);
                if (role != null)
                {
                    role.DeleteAt = DateTime.UtcNow;
                    role.DeleteBy = operatorUser?.Id;
                    role.IsDeleted = true;
                    db.Roles.Update(role);
                    await db.SaveChangesAsync();
                }
            }

            public async Task DeleteSideMenuAsync(Guid sideMenuId)
            {
                SideMenu sideMenu = await db.SideMenus.FindAsync(sideMenuId);
                if (sideMenu != null)
                {
                    sideMenu.DeleteAt = DateTime.UtcNow;
                    sideMenu.DeleteBy = operatorUser?.Id;
                    sideMenu.IsDeleted = true;
                    db.SideMenus.Update(sideMenu);
                    await db.SaveChangesAsync();
                }
            }

            public async Task<List<Role>> GetRolesAsync()
            {
                List<Role> roles = await db.Roles.Where(r => !r.IsDeleted).ToListAsync();
                return roles;
            }

            public async Task<List<SideMenu>> GetSideMenusAsync()
            {
                List<SideMenu> sideMenus = await db.SideMenus.Where(sm => !sm.IsDeleted).ToListAsync();
                return sideMenus;
            }

            public async Task<Role?> GetRoleByIdAsync(Guid roleId)
            {
                Role? role = await db.Roles.FirstOrDefaultAsync(r => r.Id == roleId && !r.IsDeleted);
                return role;
            }

            public async Task<SideMenu?> GetSideMenuByIdAsync(Guid sideMenuId)
            {
                SideMenu? sideMenu = await db.SideMenus.FirstOrDefaultAsync(sm => sm.Id == sideMenuId && !sm.IsDeleted);
                return sideMenu;

            }

            public async Task InsertSeedRole()
            {
                Role role = db.Roles.FirstOrDefault(r => r.Name == "Master System");
                if (role == null)
                {
                    role = new Role
                    {
                        Name = "Master System",
                        Description = "Master System role with full access",
                        CreateAt = DateTime.UtcNow
                    };
                    await db.Roles.AddAsync(role);
                    await db.SaveChangesAsync();
                }

                // Role default untuk user yang daftar lewat Google (dipakai RegistByGmail)
                Role? adminRole = db.Roles.FirstOrDefault(r => r.Name == "Admin");
                if (adminRole == null)
                {
                    adminRole = new Role
                    {
                        Name = "Admin",
                        Description = "Role default untuk user yang login dengan Google",
                        CreateAt = DateTime.UtcNow
                    };
                    await db.Roles.AddAsync(adminRole);
                    await db.SaveChangesAsync();
                }
            }

            public Task InsertSeedSideMenu()
            {
                throw new NotImplementedException();
            }
        }
    }


     
    
}
