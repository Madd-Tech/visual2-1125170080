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
            LoadVideoAsync();
            SetupMenu();
        }

        private async void LoadVideoAsync()
        {
            await webView2Navbar.EnsureCoreWebView2Async();
            BgLoader.LoadVideo(webView2Navbar);
        }

        private async Task SetupMenu()
        {
            AccessMenu accessMenu = new AccessMenu(dbConnection, oprUser);
            List<Label> listMenu = await accessMenu.LoadMenuByRole(panelContent);
            panelMenu.Controls.AddRange(listMenu.ToArray());

            if (listMenu.Exists(lbl => lbl.Text == "Home"))
            {
               // ShowContent(new ContentHome(dbConnection, oprUser));
            }
        }

        private void ShowContent(UserControl content)
        {
            panelContent.Controls.Clear();
            content.Dock = DockStyle.Fill;
            panelContent.Controls.Add(content);
        }

        private async void labelLogout_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Are you sure you want to logout?", "Logout",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                await Form1.ClearGoogleTokenCacheAsync();
                Application.Exit();
            }
        }

        private void labelProfile_Click(object sender, EventArgs e)
        {
           // ShowContent(new ContentProfile(dbConnection, oprUser));
        }

        private void labelTitle_Click(object sender, EventArgs e)
        {
            //ShowContent(new ContentHome(dbConnection, oprUser));
        }
      

        private void panelContent_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
