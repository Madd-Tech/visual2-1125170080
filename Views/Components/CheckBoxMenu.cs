using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using visual2_1125170080.Data;
using visual2_1125170080.Models;
using visual2_1125170080.Services;
using static visual2_1125170080.Services.IMasterDataServices;

namespace visual2_1125170080.Views.Components
{
    public static class CheckBoxMenu
    {
        public async static Task<List<CheckBox>> LoadAllMenusByRole(AppDbContext dbConnection, User oprUser, Role? role)
        {
            IMasterDataServices.IMasterDataService masterDataServices = new MasterDataService(dbConnection, oprUser);
            List<SideMenu> sideMenus = await masterDataServices.GetSideMenusAsync();
            List<CheckBox> checkBoxes = new List<CheckBox>();
            int startY = 10;
            int spacing = 38;
            for (int i = 0; i < sideMenus.Count; i++)
            {
                SideMenu sideMenu = sideMenus[i];
                checkBoxes.Add(new CheckBox
                {
                    Text = sideMenu.Title,
                    Name = sideMenu.Id.ToString(),
                    Tag  = sideMenu,
                    Location = new Point(15, startY + (i * spacing))
                });
            }
            if (role != null)
            {
                RoleMenuService roleMenuService = new RoleMenuService(dbConnection, oprUser);
                List<RoleMenu> roleMenus = await roleMenuService.GetRoleMenusByRoleIdAsync(role.Id);
                if (roleMenus != null && roleMenus.Count > 0)
                {
                    foreach (CheckBox checkBox in checkBoxes)
                    {
                        Guid sideMenuId = Guid.Parse(checkBox.Name);
                        if (roleMenus.Any(rm => rm.SideMenuId == sideMenuId))
                        {
                            checkBox.Checked = true;
                        }
                    }
                }
            }
            return checkBoxes;
        }
    }

}
