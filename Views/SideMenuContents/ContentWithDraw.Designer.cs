namespace visual2_1125170080.Views.SideMenuContents
{
    partial class ContentWithDraw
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
            labelTitle = new Label();
            labelAccount = new Label();
            comboAccount = new ComboBox();
            labelBalanceCaption = new Label();
            labelBalance = new Label();
            labelAmount = new Label();
            textAmount = new TextBox();
            labelNote = new Label();
            textNote = new TextBox();
            buttonClear = new Button();
            buttonSubmit = new Button();
            buttonUpdate = new Button();
            buttonDelete = new Button();
            labelHistory = new Label();
            dataGridWithdraw = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dataGridWithdraw).BeginInit();
            SuspendLayout();
            // 
            // labelTitle
            // 
            labelTitle.AutoSize = true;
            labelTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelTitle.Location = new Point(42, 18);
            labelTitle.Name = "labelTitle";
            labelTitle.Size = new Size(367, 45);
            labelTitle.TabIndex = 0;
            labelTitle.Text = "Withdraw (Tarik Saldo)";
            // 
            // labelAccount
            // 
            labelAccount.AutoSize = true;
            labelAccount.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelAccount.Location = new Point(47, 80);
            labelAccount.Name = "labelAccount";
            labelAccount.Size = new Size(91, 30);
            labelAccount.TabIndex = 1;
            labelAccount.Text = "Account";
            labelAccount.Click += labelAccount_Click;
            // 
            // comboAccount
            // 
            comboAccount.DropDownStyle = ComboBoxStyle.DropDownList;
            comboAccount.FormattingEnabled = true;
            comboAccount.Location = new Point(47, 113);
            comboAccount.Name = "comboAccount";
            comboAccount.Size = new Size(330, 33);
            comboAccount.TabIndex = 2;
            comboAccount.SelectedIndexChanged += comboAccount_SelectedIndexChanged;
            // 
            // labelBalanceCaption
            // 
            labelBalanceCaption.AutoSize = true;
            labelBalanceCaption.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelBalanceCaption.Location = new Point(47, 158);
            labelBalanceCaption.Name = "labelBalanceCaption";
            labelBalanceCaption.Size = new Size(128, 28);
            labelBalanceCaption.TabIndex = 3;
            labelBalanceCaption.Text = "Saldo saat ini";
            // 
            // labelBalance
            // 
            labelBalance.AutoSize = true;
            labelBalance.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelBalance.Location = new Point(47, 186);
            labelBalance.Name = "labelBalance";
            labelBalance.Size = new Size(28, 38);
            labelBalance.TabIndex = 4;
            labelBalance.Text = "-";
            // 
            // labelAmount
            // 
            labelAmount.AutoSize = true;
            labelAmount.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelAmount.Location = new Point(47, 240);
            labelAmount.Name = "labelAmount";
            labelAmount.Size = new Size(90, 30);
            labelAmount.TabIndex = 5;
            labelAmount.Text = "Amount";
            // 
            // textAmount
            // 
            textAmount.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textAmount.Location = new Point(47, 273);
            textAmount.Name = "textAmount";
            textAmount.Size = new Size(330, 37);
            textAmount.TabIndex = 6;
            textAmount.KeyPress += textAmount_KeyPress;
            // 
            // labelNote
            // 
            labelNote.AutoSize = true;
            labelNote.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelNote.Location = new Point(47, 326);
            labelNote.Name = "labelNote";
            labelNote.Size = new Size(61, 30);
            labelNote.TabIndex = 7;
            labelNote.Text = "Note";
            // 
            // textNote
            // 
            textNote.Location = new Point(47, 359);
            textNote.Multiline = true;
            textNote.Name = "textNote";
            textNote.Size = new Size(330, 150);
            textNote.TabIndex = 8;
            // 
            // buttonClear
            // 
            buttonClear.Location = new Point(47, 530);
            buttonClear.Name = "buttonClear";
            buttonClear.Size = new Size(158, 46);
            buttonClear.TabIndex = 9;
            buttonClear.Text = "Clear";
            buttonClear.UseVisualStyleBackColor = true;
            buttonClear.Click += buttonClear_Click;
            // 
            // buttonSubmit
            // 
            buttonSubmit.Location = new Point(219, 530);
            buttonSubmit.Name = "buttonSubmit";
            buttonSubmit.Size = new Size(158, 46);
            buttonSubmit.TabIndex = 10;
            buttonSubmit.Text = "Withdraw";
            buttonSubmit.UseVisualStyleBackColor = true;
            buttonSubmit.Click += buttonSubmit_Click;
            // 
            // buttonUpdate
            // 
            buttonUpdate.Enabled = false;
            buttonUpdate.Location = new Point(47, 590);
            buttonUpdate.Name = "buttonUpdate";
            buttonUpdate.Size = new Size(158, 46);
            buttonUpdate.TabIndex = 11;
            buttonUpdate.Text = "Update";
            buttonUpdate.UseVisualStyleBackColor = true;
            buttonUpdate.Click += buttonUpdate_Click;
            // 
            // buttonDelete
            // 
            buttonDelete.Enabled = false;
            buttonDelete.Location = new Point(219, 590);
            buttonDelete.Name = "buttonDelete";
            buttonDelete.Size = new Size(158, 46);
            buttonDelete.TabIndex = 12;
            buttonDelete.Text = "Delete";
            buttonDelete.UseVisualStyleBackColor = true;
            buttonDelete.Click += buttonDelete_Click;
            // 
            // labelHistory
            // 
            labelHistory.AutoSize = true;
            labelHistory.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelHistory.Location = new Point(420, 80);
            labelHistory.Name = "labelHistory";
            labelHistory.Size = new Size(186, 30);
            labelHistory.TabIndex = 13;
            labelHistory.Text = "Riwayat Withdraw";
            // 
            // dataGridWithdraw
            // 
            dataGridWithdraw.AllowUserToAddRows = false;
            dataGridWithdraw.AllowUserToDeleteRows = false;
            dataGridWithdraw.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridWithdraw.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridWithdraw.BackgroundColor = Color.White;
            dataGridWithdraw.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridWithdraw.Location = new Point(420, 113);
            dataGridWithdraw.MultiSelect = false;
            dataGridWithdraw.Name = "dataGridWithdraw";
            dataGridWithdraw.ReadOnly = true;
            dataGridWithdraw.RowHeadersVisible = false;
            dataGridWithdraw.RowHeadersWidth = 62;
            dataGridWithdraw.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridWithdraw.Size = new Size(520, 523);
            dataGridWithdraw.TabIndex = 14;
            dataGridWithdraw.CellClick += dataGridWithdraw_CellClick;
            // 
            // ContentWithDraw
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 224, 192);
            Controls.Add(dataGridWithdraw);
            Controls.Add(labelHistory);
            Controls.Add(buttonDelete);
            Controls.Add(buttonUpdate);
            Controls.Add(buttonSubmit);
            Controls.Add(buttonClear);
            Controls.Add(textNote);
            Controls.Add(labelNote);
            Controls.Add(textAmount);
            Controls.Add(labelAmount);
            Controls.Add(labelBalance);
            Controls.Add(labelBalanceCaption);
            Controls.Add(comboAccount);
            Controls.Add(labelAccount);
            Controls.Add(labelTitle);
            Name = "ContentWithDraw";
            Size = new Size(971, 710);
            ((System.ComponentModel.ISupportInitialize)dataGridWithdraw).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelTitle;
        private Label labelAccount;
        private ComboBox comboAccount;
        private Label labelBalanceCaption;
        private Label labelBalance;
        private Label labelAmount;
        private TextBox textAmount;
        private Label labelNote;
        private TextBox textNote;
        private Button buttonClear;
        private Button buttonSubmit;
        private Button buttonUpdate;
        private Button buttonDelete;
        private Label labelHistory;
        private DataGridView dataGridWithdraw;
    }
}
