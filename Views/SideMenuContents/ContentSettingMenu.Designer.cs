namespace visual2_1125170080.Views.SideMenuContents
{
    partial class ContentSettingMenu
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

        #region Component Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            dataGridRole = new DataGridView();
            buttonNewRole = new Button();
            buttonSaveRole = new Button();
            buttonDeleteRole = new Button();
            label1 = new Label();
            textRoleName = new TextBox();
            label2 = new Label();
            textRoleDescription = new TextBox();
            dataGridSideMenu = new DataGridView();
            buttonNewSideMenu = new Button();
            buttonSaveSideMenu = new Button();
            buttonDeleteSideMenu = new Button();
            label3 = new Label();
            textMenuTitle = new TextBox();
            label4 = new Label();
            comboParentMenu = new ComboBox();
            label5 = new Label();
            comboRoles = new ComboBox();
            panelListSideMenu = new Panel();
            textRoleId = new TextBox();
            buttonSaveRoleMenu = new Button();
            textMenuId = new TextBox();
            ((System.ComponentModel.ISupportInitialize)dataGridRole).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridSideMenu).BeginInit();
            SuspendLayout();
            // 
            // dataGridRole
            // 
            dataGridRole.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridRole.Location = new Point(27, 34);
            dataGridRole.Name = "dataGridRole";
            dataGridRole.RowHeadersWidth = 62;
            dataGridRole.Size = new Size(520, 252);
            dataGridRole.TabIndex = 0;
            dataGridRole.CellClick += dataGridRole_CellClick;
            // 
            // buttonNewRole
            // 
            buttonNewRole.Location = new Point(27, 306);
            buttonNewRole.Name = "buttonNewRole";
            buttonNewRole.Size = new Size(112, 34);
            buttonNewRole.TabIndex = 1;
            buttonNewRole.Text = "New Role";
            buttonNewRole.UseVisualStyleBackColor = true;
            buttonNewRole.Click += buttonNewRole_Click;
            // 
            // buttonSaveRole
            // 
            buttonSaveRole.Location = new Point(160, 306);
            buttonSaveRole.Name = "buttonSaveRole";
            buttonSaveRole.Size = new Size(112, 34);
            buttonSaveRole.TabIndex = 2;
            buttonSaveRole.Text = "Save Role";
            buttonSaveRole.UseVisualStyleBackColor = true;
            buttonSaveRole.Click += buttonSaveRole_Click;
            // 
            // buttonDeleteRole
            // 
            buttonDeleteRole.Location = new Point(293, 306);
            buttonDeleteRole.Name = "buttonDeleteRole";
            buttonDeleteRole.Size = new Size(123, 34);
            buttonDeleteRole.TabIndex = 3;
            buttonDeleteRole.Text = "Delete Role";
            buttonDeleteRole.UseVisualStyleBackColor = true;
            buttonDeleteRole.Click += buttonDeleteRole_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(569, 34);
            label1.Name = "label1";
            label1.Size = new Size(98, 25);
            label1.TabIndex = 4;
            label1.Text = "Role Name";
            // 
            // textRoleName
            // 
            textRoleName.Location = new Point(569, 62);
            textRoleName.Multiline = true;
            textRoleName.Name = "textRoleName";
            textRoleName.Size = new Size(280, 41);
            textRoleName.TabIndex = 5;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(569, 129);
            label2.Name = "label2";
            label2.Size = new Size(141, 25);
            label2.TabIndex = 6;
            label2.Text = "Role Description";
            // 
            // textRoleDescription
            // 
            textRoleDescription.Location = new Point(569, 157);
            textRoleDescription.Multiline = true;
            textRoleDescription.Name = "textRoleDescription";
            textRoleDescription.Size = new Size(280, 129);
            textRoleDescription.TabIndex = 7;
            // 
            // dataGridSideMenu
            // 
            dataGridSideMenu.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridSideMenu.Location = new Point(27, 378);
            dataGridSideMenu.Name = "dataGridSideMenu";
            dataGridSideMenu.RowHeadersWidth = 62;
            dataGridSideMenu.Size = new Size(520, 252);
            dataGridSideMenu.TabIndex = 8;
            dataGridSideMenu.CellClick += dataGridSideMenu_CellClick;
            // 
            // buttonNewSideMenu
            // 
            buttonNewSideMenu.Location = new Point(27, 646);
            buttonNewSideMenu.Name = "buttonNewSideMenu";
            buttonNewSideMenu.Size = new Size(112, 34);
            buttonNewSideMenu.TabIndex = 9;
            buttonNewSideMenu.Text = "New Side Menu";
            buttonNewSideMenu.UseVisualStyleBackColor = true;
            buttonNewSideMenu.Click += buttonNewSideMenu_Click;
            // 
            // buttonSaveSideMenu
            // 
            buttonSaveSideMenu.Location = new Point(160, 646);
            buttonSaveSideMenu.Name = "buttonSaveSideMenu";
            buttonSaveSideMenu.Size = new Size(112, 34);
            buttonSaveSideMenu.TabIndex = 10;
            buttonSaveSideMenu.Text = "Save Side Menu";
            buttonSaveSideMenu.UseVisualStyleBackColor = true;
            buttonSaveSideMenu.Click += buttonSaveSideMenu_Click;
            // 
            // buttonDeleteSideMenu
            // 
            buttonDeleteSideMenu.Location = new Point(293, 646);
            buttonDeleteSideMenu.Name = "buttonDeleteSideMenu";
            buttonDeleteSideMenu.Size = new Size(123, 34);
            buttonDeleteSideMenu.TabIndex = 11;
            buttonDeleteSideMenu.Text = "Delete Side Menu";
            buttonDeleteSideMenu.UseVisualStyleBackColor = true;
            buttonDeleteSideMenu.Click += buttonDeleteSideMenu_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(569, 378);
            label3.Name = "label3";
            label3.Size = new Size(94, 25);
            label3.TabIndex = 12;
            label3.Text = "Menu Title";
            // 
            // textMenuTitle
            // 
            textMenuTitle.Location = new Point(569, 417);
            textMenuTitle.Multiline = true;
            textMenuTitle.Name = "textMenuTitle";
            textMenuTitle.Size = new Size(280, 41);
            textMenuTitle.TabIndex = 13;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(569, 489);
            label4.Name = "label4";
            label4.Size = new Size(106, 25);
            label4.TabIndex = 14;
            label4.Text = "ParentMenu";
            // 
            // comboParentMenu
            // 
            comboParentMenu.FormattingEnabled = true;
            comboParentMenu.Location = new Point(569, 517);
            comboParentMenu.Name = "comboParentMenu";
            comboParentMenu.Size = new Size(280, 33);
            comboParentMenu.TabIndex = 15;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(919, 34);
            label5.Name = "label5";
            label5.Size = new Size(46, 25);
            label5.TabIndex = 16;
            label5.Text = "Role";
            // 
            // comboRoles
            // 
            comboRoles.FormattingEnabled = true;
            comboRoles.Location = new Point(919, 70);
            comboRoles.Name = "comboRoles";
            comboRoles.Size = new Size(123, 33);
            comboRoles.TabIndex = 17;
            // 
            // panelListSideMenu
            // 
            panelListSideMenu.Location = new Point(1070, 70);
            panelListSideMenu.Name = "panelListSideMenu";
            panelListSideMenu.Size = new Size(228, 560);
            panelListSideMenu.TabIndex = 18;
            // 
            // textRoleId
            // 
            textRoleId.Location = new Point(432, 306);
            textRoleId.Multiline = true;
            textRoleId.Name = "textRoleId";
            textRoleId.Size = new Size(115, 34);
            textRoleId.TabIndex = 19;
            textRoleId.Visible = false;
            // 
            // buttonSaveRoleMenu
            // 
            buttonSaveRoleMenu.Location = new Point(919, 124);
            buttonSaveRoleMenu.Name = "buttonSaveRoleMenu";
            buttonSaveRoleMenu.Size = new Size(123, 34);
            buttonSaveRoleMenu.TabIndex = 20;
            buttonSaveRoleMenu.Text = "Save Role Menu";
            buttonSaveRoleMenu.UseVisualStyleBackColor = true;
            buttonSaveRoleMenu.Click += buttonSaveRoleMenu_Click;
            // 
            // textMenuId
            // 
            textMenuId.Location = new Point(432, 646);
            textMenuId.Multiline = true;
            textMenuId.Name = "textMenuId";
            textMenuId.Size = new Size(115, 34);
            textMenuId.TabIndex = 21;
            textMenuId.Visible = false;
            // 
            // ContentSettingMenu
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ControlDark;
            Controls.Add(textMenuId);
            Controls.Add(buttonSaveRoleMenu);
            Controls.Add(textRoleId);
            Controls.Add(panelListSideMenu);
            Controls.Add(comboRoles);
            Controls.Add(label5);
            Controls.Add(comboParentMenu);
            Controls.Add(label4);
            Controls.Add(textMenuTitle);
            Controls.Add(label3);
            Controls.Add(buttonDeleteSideMenu);
            Controls.Add(buttonSaveSideMenu);
            Controls.Add(buttonNewSideMenu);
            Controls.Add(dataGridSideMenu);
            Controls.Add(textRoleDescription);
            Controls.Add(label2);
            Controls.Add(textRoleName);
            Controls.Add(label1);
            Controls.Add(buttonDeleteRole);
            Controls.Add(buttonSaveRole);
            Controls.Add(buttonNewRole);
            Controls.Add(dataGridRole);
            Name = "ContentSettingMenu";
            Size = new Size(1334, 814);
            ((System.ComponentModel.ISupportInitialize)dataGridRole).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridSideMenu).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridRole;
        private Button buttonNewRole;
        private Button buttonSaveRole;
        private Button buttonDeleteRole;
        private Label label1;
        private TextBox textRoleName;
        private Label label2;
        private TextBox textRoleDescription;
        private DataGridView dataGridSideMenu;
        private Button buttonNewSideMenu;
        private Button buttonSaveSideMenu;
        private Button buttonDeleteSideMenu;
        private Label label3;
        private TextBox textMenuTitle;
        private Label label4;
        private ComboBox comboParentMenu;
        private Label label5;
        private ComboBox comboRoles;
        private Panel panelListSideMenu;
        private TextBox textRoleId;
        private Button buttonSaveRoleMenu;
        private TextBox textMenuId;
    }
}
