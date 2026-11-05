using Microsoft.EntityFrameworkCore;
using visual2_1125170080.Data;
using visual2_1125170080.Models;

public interface IRoleMenuService
{
    Task<List<RoleMenu>> GetRoleMenusAsync();
    Task<List<RoleMenu>> GetRoleMenusByIdAsync(Guid roleId);
    Task<List<RoleMenu>> GetRoleMenusByRoleIdAsync(Guid roleId);
    Task<List<RoleMenu>> GetRoleMenusByUserRoleAsync(User user);
    Task AddOrUpdateRoleMenu(Role role, List<SideMenu> sideMenus);
    Task DeleteRoleMenuAsync(Guid roleMenuId);
}

public class RoleMenuService : IRoleMenuService
{
    private readonly AppDbContext db;
    private readonly User operatorUser;
    public RoleMenuService(AppDbContext dbPassing, User operatorUserPassing)
    {
        db = dbPassing;
        operatorUser = operatorUserPassing;
    }

    public async Task AddOrUpdateRoleMenu(Role role, List<SideMenu> sideMenus)
    {
        List<RoleMenu> existingRoleMenus = await db.RoleMenus.Where(rm => rm.RoleId == role.Id).ToListAsync();
        if (existingRoleMenus.Count > 0)
        {
            db.RoleMenus.RemoveRange(existingRoleMenus);
            await db.SaveChangesAsync();
        }



        for (int i = 0; i < sideMenus.Count; i++)
        {
            RoleMenu roleMenu = new RoleMenu
            {
                Id = Guid.NewGuid(),
                RoleId = role.Id,
                SideMenuId = sideMenus[i].Id,
                Role = role,
                SideMenu = sideMenus[i],
                AssignedBy = operatorUser.Id,
                AssignedAt = DateTime.UtcNow
            };
            await db.RoleMenus.AddAsync(roleMenu);
        }


        await db.SaveChangesAsync();
    }

    public async Task DeleteRoleMenuAsync(Guid roleMenuId)
    {
        RoleMenu roleMenu = await db.RoleMenus.FindAsync(roleMenuId);
        if (roleMenu != null)
        {
            db.RoleMenus.Remove(roleMenu);
            await db.SaveChangesAsync();
        }
    }

    public async Task<List<RoleMenu>> GetRoleMenusAsync()
    {
        return await db.RoleMenus
            .Include(rm => rm.Role)
            .Include(rm => rm.SideMenu)
            .ToListAsync();
    }

    public async Task<List<RoleMenu>> GetRoleMenusByIdAsync(Guid id)
    {
        return await db.RoleMenus
            .Include(rm => rm.Role)
            .Include(rm => rm.SideMenu)
            .Where(rm => rm.Id == id)
            .ToListAsync();
    }

    public async Task<List<RoleMenu>> GetRoleMenusByRoleIdAsync(Guid roleId) //yg baru
    {
        return await db.RoleMenus
            .Include(rm => rm.Role)
            .Include(rm => rm.SideMenu)
            .Where(rm => rm.RoleId == roleId)
            .ToListAsync();
    }

    public async Task<List<RoleMenu>> GetRoleMenusByUserRoleAsync(User user)
    {
        return await db.RoleMenus
            .Include(rm => rm.SideMenu)
            .Where(rm => rm.RoleId == user.RoleId && !rm.Role.IsDeleted && !rm.SideMenu.IsDeleted)
            .OrderBy(rm => rm.SideMenu.Order)
            .ToListAsync();
    }
}
