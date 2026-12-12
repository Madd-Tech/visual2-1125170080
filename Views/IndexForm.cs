using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using visual2_1125170080.Data;
using visual2_1125170080.Models;
using visual2_1125170080.Views.Components;
using visual2_1125170080.Views.SideMenuContents;

namespace visual2_1125170080.Views
{
    public partial class IndexForm : Form
    {
        private readonly AppDbContext dbConnection;
        private readonly User? oprUser;

        public IndexForm(AppDbContext dbConnection, User? oprUser)
        {
            InitializeComponent();
            this.dbConnection = dbConnection;
            this.oprUser = oprUser;

            labelLogout.Click += labelLogout_Click;
            labelProfile.Click += labelProfile_Click;
            labelTitle.Click += labelTitle_Click;

            this.Load += IndexForm_Load;
        }

        private async void IndexForm_Load(object? sender, EventArgs e)
        {
            labelRole.Text = oprUser == null
                ? "Guest"
                : (oprUser.IsSystemMaster ? "Master System" : oprUser.Role?.Name ?? "-");
            labelProfile.Text = oprUser?.Username ?? "Profile";

            await SetupMenu();
            await LoadVideoAsync();
        }

        private async Task LoadVideoAsync()
        {
            try
            {
                await webView2Navbar.EnsureCoreWebView2Async();
                BgLoader.LoadVideo(webView2Navbar);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal memuat video background: " + ex.Message, "Navbar",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private async Task SetupMenu()
        {
            try
            {
                AccessMenu accessMenu = new AccessMenu(dbConnection, oprUser);
                List<Label> listMenu = await accessMenu.LoadMenuByRole(panelContent);

                panelMenu.Controls.Clear();
                panelMenu.Controls.AddRange(listMenu.ToArray());

                if (listMenu.Count == 0)
                {
                    Label empty = new Label();
                    empty.Text = "Tidak ada menu untuk role ini";
                    empty.ForeColor = Color.White;
                    empty.Font = new Font("Tahoma", 9, FontStyle.Italic);
                    empty.AutoSize = true;
                    empty.Location = new Point(10, 15);
                    panelMenu.Controls.Add(empty);
                }

                if (listMenu.Exists(lbl => lbl.Text == "Home"))
                {
                    // ShowContent(new ContentHome(dbConnection, oprUser));
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Gagal memuat menu sidebar: {ex.InnerException?.Message ?? ex.Message}",
                    "Sidebar", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ShowContent(UserControl content)
        {
            panelContent.Controls.Clear();
            content.Dock = DockStyle.Fill;
            panelContent.Controls.Add(content);
        }

        private async void labelLogout_Click(object? sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Are you sure you want to logout?", "Logout",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                await Form1.ClearGoogleTokenCacheAsync();
                Application.Exit();
            }
        }

        private void labelProfile_Click(object? sender, EventArgs e)
        {
            // ShowContent(new ContentProfile(dbConnection, oprUser));
        }

        private void labelTitle_Click(object? sender, EventArgs e)
        {
            //ShowContent(new ContentHome(dbConnection, oprUser));
        }


        private void panelContent_Paint(object sender, PaintEventArgs e)
        {

        }

        private void labelLogout_Click_1(object sender, EventArgs e)
        {

        }
    }
}
