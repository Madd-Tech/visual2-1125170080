using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using visual2_1125170080.Data;
using visual2_1125170080.Models;
using visual2_1125170080.Services;
using visual2_1125170080.Views.Components;
using static visual2_1125170080.Services.IMasterDataServices;

namespace visual2_1125170080.Views.SideMenuContents
{
    public partial class ContentSettingMenu : UserControl
    {
        private readonly Data.AppDbContext dbConnection;
        private readonly Models.User? oprUser;
        private readonly IMasterDataServices.IMasterDataService masterDataService;
        private bool isInitializingDone;
        private bool isLoaded;

        public ContentSettingMenu()
        {
            InitializeComponent();
        }

        public ContentSettingMenu(AppDbContext dbConnection, User? oprUser) // constructor
            : this()
        {
            this.dbConnection = dbConnection;
            this.oprUser = oprUser;
            this.masterDataService = new MasterDataService(dbConnection, oprUser);
        } // sampai sini

        protected override async void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            if (isLoaded || LicenseManager.UsageMode == LicenseUsageMode.Designtime || masterDataService is null)
            {
                return;
            }

            isLoaded = true;
            await initializeAsync();
        }

        private async Task initializeAsync()
        {
            isInitializingDone = false;
            try
            {
                await LoadRoles();
                await LoadSideMenus();
            }
            finally
            {
                isInitializingDone = true;
            }
        }

        private async Task LoadRoles()
        {
            if (masterDataService is null)
            {
                return;
            }

            List<Role> roles = await masterDataService.GetRolesAsync();
            comboRoles.SelectedIndexChanged -= comboRoles_SelectedIndexChanged;
            comboRoles.DataSource = null;
            comboRoles.DisplayMember = "Name";
            comboRoles.ValueMember = "Id";
            comboRoles.DataSource = roles;
            comboRoles.SelectedIndex = -1;
            comboRoles.SelectedIndexChanged += comboRoles_SelectedIndexChanged;

            dataGridRole.DataSource = null;
            dataGridRole.DataSource = roles;
            dataGridRole.Columns["Id"].Visible = false;
        }


        private async Task LoadSideMenus()
        {
            if (masterDataService is null || dbConnection is null)
            {
                return;
            }

            dataGridSideMenu.DataSource = null;

            List<SideMenu> sideMenus = await masterDataService.GetSideMenusAsync();
            comboParentMenu.SelectedIndexChanged -= comboParentMenu_SelectedIndexChanged;
            comboParentMenu.DataSource = null;
            comboParentMenu.DisplayMember = "Title";
            comboParentMenu.ValueMember = "Id";
            comboParentMenu.DataSource = sideMenus;
            comboParentMenu.SelectedIndex = -1;
            comboParentMenu.SelectedIndexChanged += comboParentMenu_SelectedIndexChanged;

            List<CheckBox> checkBoxes = await CheckBoxMenu.LoadAllMenusByRole(dbConnection, oprUser, null);
            panelListSideMenu.Controls.Clear();
            panelListSideMenu.Controls.AddRange(checkBoxes.ToArray());

            dataGridSideMenu.DataSource = sideMenus;
            dataGridSideMenu.Columns["Id"].Visible = false;
        }

        private async void comboRoles_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (dbConnection is null)
            {
                return;
            }

            if (comboRoles.SelectedItem is not Role selectedRole)
            {
                return;
            }

            List<CheckBox> checkBoxes = await CheckBoxMenu.LoadAllMenusByRole(dbConnection, oprUser, selectedRole);
            panelListSideMenu.Controls.Clear();
            panelListSideMenu.Controls.AddRange(checkBoxes.ToArray());
        }

        private void comboParentMenu_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboParentMenu.SelectedItem is not SideMenu selectedSideMenu)
            {
                return;
            }
        }

        private void dataGridRole_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            Role selectedRole = (Role)dataGridRole.Rows[e.RowIndex].DataBoundItem;
            comboRoles.SelectedItem = selectedRole;
            textRoleId.Text = selectedRole.Id.ToString();
            textRoleName.Text = selectedRole.Name;
            textRoleDescription.Text = selectedRole.Description;
        }

        private void dataGridSideMenu_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            SideMenu selectedSideMenu = (SideMenu)dataGridSideMenu.Rows[e.RowIndex].DataBoundItem;
            comboParentMenu.SelectedItem = selectedSideMenu.ParentSideMenu;
            textMenuTitle.Text = selectedSideMenu.Title;
            textMenuId.Text = selectedSideMenu.Id.ToString();
        }

        private void buttonNewRole_Click(object sender, EventArgs e)
        {
            clearRole();
        }

        private async void buttonSaveRole_Click(object sender, EventArgs e)
        {
            if (masterDataService is null)
            {
                return;
            }

            if (string.IsNullOrWhiteSpace(textRoleName.Text))
            {
                MessageBox.Show("Role Name cannot be empty.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(textRoleDescription.Text))
            {
                MessageBox.Show("Role Description cannot be empty.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                Role? role = Guid.TryParse(textRoleId.Text, out Guid roleId)
                    ? await masterDataService.GetRoleByIdAsync(roleId)
                    : new Role();

                if (role is null)
                {
                    MessageBox.Show("Role tidak ditemukan atau sudah dihapus.", "Save Role",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                role.Name = textRoleName.Text.Trim();
                role.Description = textRoleDescription.Text.Trim();
                await masterDataService.AddOrUpdateRole(role);

                clearRole();
                await LoadRoles();
                MessageBox.Show("Role berhasil disimpan.", "Save Role",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Gagal menyimpan role: {ex.InnerException?.Message ?? ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void clearRole()
        {
            textRoleDescription.Clear();
            textRoleId.Clear();
            textRoleName.Clear();
        }

        private void clearSideMenu()
        {
            textMenuId.Clear();
            textMenuTitle.Clear();
            comboParentMenu.SelectedIndex = -1;
        }

        private void buttonNewSideMenu_Click(object sender, EventArgs e)
        {
            clearSideMenu();
        }

        private async void buttonSaveSideMenu_Click(object sender, EventArgs e)
        {
            if (masterDataService is null)
            {
                return;
            }

            if (string.IsNullOrWhiteSpace(textMenuTitle.Text))
            {
                MessageBox.Show("Side Menu Title cannot be empty.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SideMenu? sideMenu = textMenuId.Text == null || textMenuId.Text.Trim() == "" ?
                new SideMenu() : await masterDataService.GetSideMenuByIdAsync(Guid.Parse(textMenuId.Text));
            sideMenu.Title = textMenuTitle.Text;
            sideMenu.ParentSideMenuId = comboParentMenu.SelectedItem is SideMenu parentMenu ? parentMenu.Id : null;
            await masterDataService.AddOrUpdateSideMenu(sideMenu);
            await LoadSideMenus();
        }

        private async void buttonDeleteSideMenu_Click(object sender, EventArgs e)
        {
            if (masterDataService is null)
            {
                return;
            }

            if (Guid.TryParse(textMenuId.Text, out Guid sideMenuId))
            {
                await masterDataService.DeleteSideMenuAsync(sideMenuId);
            }
            clearSideMenu();
            await LoadSideMenus();
        }

        private List<CheckBox> GetCheckedMenuCheckBoxes()
        {
            List<CheckBox> checkedBoxes = new List<CheckBox>();

            foreach (Control control in panelListSideMenu.Controls)
            {
                if (control is CheckBox checkBox && checkBox.Checked)
                {
                    checkedBoxes.Add(checkBox);
                }
            }

            return checkedBoxes;
        }

        private async void buttonSaveRoleMenu_Click(object sender, EventArgs e)
        {
            if (dbConnection is null)
            {
                return;
            }

            List<CheckBox> checkedMenuBoxes = GetCheckedMenuCheckBoxes();

            if (checkedMenuBoxes.Count == 0)
            {
                MessageBox.Show("Please select at least one menu.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            List<SideMenu> selectedMenus = checkedMenuBoxes.Select(cb => (SideMenu)cb.Tag).ToList();

            RoleMenuService roleMenuService = new RoleMenuService(dbConnection, oprUser);
            await roleMenuService.AddOrUpdateRoleMenu((Role)comboRoles.SelectedItem, selectedMenus);
            List<CheckBox> checkBoxes = await CheckBoxMenu.LoadAllMenusByRole(dbConnection, oprUser, (Role)comboRoles.SelectedItem);
            panelListSideMenu.Controls.Clear();
            panelListSideMenu.Controls.AddRange(checkBoxes.ToArray());
        }

        private async void buttonDeleteRole_Click(object sender, EventArgs e)
        {
            if (masterDataService is null)
            {
                return;
            }

            if (!Guid.TryParse(textRoleId.Text, out Guid roleId))
            {
                MessageBox.Show("Pilih role yang akan dihapus dari tabel terlebih dahulu.", "Delete Role",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult confirm = MessageBox.Show($"Hapus role \"{textRoleName.Text}\"?", "Delete Role",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes)
            {
                return;
            }

            try
            {
                await masterDataService.DeleteRoleAsync(roleId);
                clearRole();
                await LoadRoles();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Gagal menghapus role: {ex.InnerException?.Message ?? ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
