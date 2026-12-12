namespace visual2_1125170080.Views
{
    partial class IndexForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panelSidebar = new Panel();
            labelLogout = new Label();
            labelTitle = new Label();
            panelMenu = new Panel();
            webView2Navbar = new Microsoft.Web.WebView2.WinForms.WebView2();
            panelContent = new Panel();
            labelRole = new Label();
            labelProfile = new Label();
            panelSidebar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)webView2Navbar).BeginInit();
            SuspendLayout();
            // 
            // panelSidebar
            // 
            panelSidebar.BackColor = Color.Blue;
            panelSidebar.Controls.Add(labelLogout);
            panelSidebar.Controls.Add(labelTitle);
            panelSidebar.Controls.Add(panelMenu);
            panelSidebar.Location = new Point(2, 2);
            panelSidebar.Name = "panelSidebar";
            panelSidebar.Size = new Size(300, 824);
            panelSidebar.TabIndex = 0;
            // 
            // labelLogout
            // 
            labelLogout.AutoSize = true;
            labelLogout.Font = new Font("Impact", 16F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelLogout.ForeColor = SystemColors.ButtonHighlight;
            labelLogout.Location = new Point(86, 732);
            labelLogout.Name = "labelLogout";
            labelLogout.Size = new Size(105, 39);
            labelLogout.TabIndex = 2;
            labelLogout.Text = "Logout";
            labelLogout.Click += labelLogout_Click_1;
            // 
            // labelTitle
            // 
            labelTitle.AutoSize = true;
            labelTitle.Font = new Font("Impact", 16F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelTitle.ForeColor = SystemColors.ButtonHighlight;
            labelTitle.Location = new Point(44, 67);
            labelTitle.Name = "labelTitle";
            labelTitle.Size = new Size(209, 39);
            labelTitle.TabIndex = 0;
            labelTitle.Text = "Materi Visual 2";
            // 
            // panelMenu
            // 
            panelMenu.BackColor = Color.Navy;
            panelMenu.Location = new Point(19, 156);
            panelMenu.Name = "panelMenu";
            panelMenu.Size = new Size(263, 563);
            panelMenu.TabIndex = 1;
            // 
            // webView2Navbar
            // 
            webView2Navbar.AllowExternalDrop = true;
            webView2Navbar.CreationProperties = null;
            webView2Navbar.DefaultBackgroundColor = Color.White;
            webView2Navbar.Location = new Point(308, 5);
            webView2Navbar.Name = "webView2Navbar";
            webView2Navbar.Size = new Size(1246, 150);
            webView2Navbar.TabIndex = 2;
            webView2Navbar.ZoomFactor = 1D;
            // 
            // panelContent
            // 
            panelContent.BackColor = Color.FromArgb(255, 192, 192);
            panelContent.Location = new Point(308, 161);
            panelContent.Name = "panelContent";
            panelContent.Size = new Size(1246, 782);
            panelContent.TabIndex = 3;
            panelContent.Paint += panelContent_Paint;
            // 
            // labelRole
            // 
            labelRole.AutoSize = true;
            labelRole.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelRole.Location = new Point(1084, 113);
            labelRole.Name = "labelRole";
            labelRole.Size = new Size(61, 32);
            labelRole.TabIndex = 4;
            labelRole.Text = "Role";
            // 
            // labelProfile
            // 
            labelProfile.AutoSize = true;
            labelProfile.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelProfile.Location = new Point(1207, 113);
            labelProfile.Name = "labelProfile";
            labelProfile.Size = new Size(84, 32);
            labelProfile.TabIndex = 5;
            labelProfile.Text = "Profile";
            // 
            // IndexForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1566, 915);
            Controls.Add(labelProfile);
            Controls.Add(labelRole);
            Controls.Add(panelContent);
            Controls.Add(webView2Navbar);
            Controls.Add(panelSidebar);
            Name = "IndexForm";
            Text = "IndexForm";
            panelSidebar.ResumeLayout(false);
            panelSidebar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)webView2Navbar).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private Label labelTitle;
        private Panel panelMenu;
        private Microsoft.Web.WebView2.WinForms.WebView2 webView2Navbar;
        private Panel panelContent;
        private Label labelLogout;
        private Label labelRole;
        private Label labelProfile;
        private Panel panelSidebar;
    }
}