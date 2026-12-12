using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using visual2_1125170080.Data;
using visual2_1125170080.Models;
using visual2_1125170080.Services;
using visual2_1125170080.Views.SideMenuContents;

namespace visual2_1125170080.Views.Components
{
        public class AccessMenu
        {
            private readonly AppDbContext dbConnection;
            private readonly User? oprUser;

            public AccessMenu(AppDbContext dbConnection, User? oprUser)
            {
                this.dbConnection = dbConnection;
                this.oprUser = oprUser;
            }

            public async Task<List<Label>> LoadMenuByRole(Panel panelContent)
            {

                List<Label> listMenu = new List<Label>();
                int startY = 15;
                int spacing = 40;
                if (oprUser != null && oprUser.IsSystemMaster)
                {
                    string[] menuItems = new string[] { "Home", "Balance", "Setting Menu" };

                    for (int i = 0; i < menuItems.Length; i++)
                    {
                        Label lbl = new Label();
                        lbl.Text = menuItems[i];
                        lbl.ForeColor = Color.White;
                        lbl.Font = new Font("Tahoma", 10, FontStyle.Bold);
                        lbl.AutoSize = true;
                        lbl.Location = new Point(10, startY + (i * spacing));
                        lbl.Cursor = Cursors.Hand;

                        string currentMenu = menuItems[i];
                        lbl.Click += (sender, e) =>
                        {
                            ChangeContent(currentMenu, panelContent);
                        };

                        listMenu.Add(lbl);
                    }

                }
                else if (oprUser != null)
                {
                    RoleMenuService roleMenuService = new RoleMenuService(dbConnection, oprUser);
                    List<RoleMenu> roleMenus = await roleMenuService.GetRoleMenusByUserRoleAsync(oprUser);

                    roleMenus = roleMenus.Where(rm => rm.SideMenu != null).ToList();

                    for (int i = 0; i < roleMenus.Count; i++)
                    {
                        Label lbl = new Label();
                        lbl.Text = roleMenus[i].SideMenu.Title;
                        lbl.ForeColor = Color.White;
                        lbl.Font = new Font("Tahoma", 10, FontStyle.Bold);
                        lbl.AutoSize = true;
                        if (roleMenus[i].SideMenu.ParentSideMenuId != null)
                        {
                            lbl.Location = new Point(30, startY + (i * spacing));
                        }
                        else
                        {
                            lbl.Location = new Point(10, startY + (i * spacing));
                        }
                        lbl.Cursor = Cursors.Hand;

                        string currentMenu = roleMenus[i].SideMenu.Title;
                        lbl.Click += (sender, e) =>
                        {
                            ChangeContent(currentMenu, panelContent);
                        };

                        listMenu.Add(lbl);
                    }
                }


                return listMenu;
            }

            private void ChangeContent(string currentMenu, Panel panelContent)
            {
                panelContent.Controls.Clear();
            UserControl? content = currentMenu switch
            {
                //"Home" => new ContentHome(dbConnection, oprUser),
                "Setting Menu" => new ContentSettingMenu(dbConnection, oprUser),
                "Withdraw" or "WithDraw" or "Tarik Saldo" => new ContentWithDraw(dbConnection, oprUser),
                //"Transfer" => new ContentTransfer(dbConnection, oprUser),
                //"History" => new ContentHistory(dbConnection, oprUser),
                //"Balance" => new ContentBalance(dbConnection, oprUser),
                "Saving" => new ContentSaving(dbConnection, oprUser),
                "Account" => new ContentAccount(dbConnection, oprUser),
                _ => null
            };


            if (content != null)
                {
                    content.Dock = DockStyle.Fill;
                    panelContent.Controls.Add(content);
                }
            }
        }

    
}
