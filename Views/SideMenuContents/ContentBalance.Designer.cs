namespace visual2_1125170080.Views.SideMenuContents
{
    partial class ContentBalance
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
            panelSaldo = new Panel();
            labelOwner = new Label();
            labelSaldoAmount = new Label();
            labelSaldoCaption = new Label();
            panelLastTransaction = new Panel();
            labelLastDate = new Label();
            labelLastDiff = new Label();
            labelLastName = new Label();
            comboTransactionName = new ComboBox();
            labelLastCaption = new Label();
            labelHistoryTitle = new Label();
            buttonRefresh = new Button();
            dataGridHistory = new DataGridView();
            colDate = new DataGridViewTextBoxColumn();
            colTransaction = new DataGridViewTextBoxColumn();
            colLastAmount = new DataGridViewTextBoxColumn();
            colAmountDiff = new DataGridViewTextBoxColumn();
            colCurrentAmount = new DataGridViewTextBoxColumn();
            panelSaldo.SuspendLayout();
            panelLastTransaction.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridHistory).BeginInit();
            SuspendLayout();
            //
            // labelTitle
            //
            labelTitle.AutoSize = true;
            labelTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelTitle.ForeColor = Color.Navy;
            labelTitle.Location = new Point(24, 14);
            labelTitle.Name = "labelTitle";
            labelTitle.Size = new Size(141, 45);
            labelTitle.TabIndex = 0;
            labelTitle.Text = "Balance";
            //
            // panelSaldo
            //
            panelSaldo.BackColor = Color.Navy;
            panelSaldo.Controls.Add(labelOwner);
            panelSaldo.Controls.Add(labelSaldoAmount);
            panelSaldo.Controls.Add(labelSaldoCaption);
            panelSaldo.Location = new Point(24, 70);
            panelSaldo.Name = "panelSaldo";
            panelSaldo.Size = new Size(480, 170);
            panelSaldo.TabIndex = 1;
            //
            // labelOwner
            //
            labelOwner.AutoSize = true;
            labelOwner.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelOwner.ForeColor = Color.LightSteelBlue;
            labelOwner.Location = new Point(20, 124);
            labelOwner.Name = "labelOwner";
            labelOwner.Size = new Size(19, 25);
            labelOwner.TabIndex = 2;
            labelOwner.Text = "-";
            //
            // labelSaldoAmount
            //
            labelSaldoAmount.AutoSize = true;
            labelSaldoAmount.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelSaldoAmount.ForeColor = Color.White;
            labelSaldoAmount.Location = new Point(14, 50);
            labelSaldoAmount.Name = "labelSaldoAmount";
            labelSaldoAmount.Size = new Size(108, 65);
            labelSaldoAmount.TabIndex = 1;
            labelSaldoAmount.Text = "Rp0";
            //
            // labelSaldoCaption
            //
            labelSaldoCaption.AutoSize = true;
            labelSaldoCaption.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelSaldoCaption.ForeColor = Color.White;
            labelSaldoCaption.Location = new Point(20, 16);
            labelSaldoCaption.Name = "labelSaldoCaption";
            labelSaldoCaption.Size = new Size(107, 28);
            labelSaldoCaption.TabIndex = 0;
            labelSaldoCaption.Text = "Saldo Anda";
            //
            // panelLastTransaction
            //
            panelLastTransaction.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panelLastTransaction.BackColor = Color.White;
            panelLastTransaction.Controls.Add(labelLastDate);
            panelLastTransaction.Controls.Add(labelLastDiff);
            panelLastTransaction.Controls.Add(labelLastName);
            panelLastTransaction.Controls.Add(comboTransactionName);
            panelLastTransaction.Controls.Add(labelLastCaption);
            panelLastTransaction.Location = new Point(528, 70);
            panelLastTransaction.Name = "panelLastTransaction";
            panelLastTransaction.Size = new Size(509, 170);
            panelLastTransaction.TabIndex = 2;
            //
            // labelLastDate
            //
            labelLastDate.AutoSize = true;
            labelLastDate.ForeColor = Color.Gray;
            labelLastDate.Location = new Point(20, 128);
            labelLastDate.Name = "labelLastDate";
            labelLastDate.Size = new Size(19, 25);
            labelLastDate.TabIndex = 4;
            labelLastDate.Text = "-";
            //
            // labelLastDiff
            //
            labelLastDiff.AutoSize = true;
            labelLastDiff.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelLastDiff.Location = new Point(20, 92);
            labelLastDiff.Name = "labelLastDiff";
            labelLastDiff.Size = new Size(23, 32);
            labelLastDiff.TabIndex = 3;
            labelLastDiff.Text = "-";
            //
            // labelLastName
            //
            labelLastName.AutoSize = true;
            labelLastName.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelLastName.ForeColor = Color.Navy;
            labelLastName.Location = new Point(20, 58);
            labelLastName.Name = "labelLastName";
            labelLastName.Size = new Size(23, 32);
            labelLastName.TabIndex = 2;
            labelLastName.Text = "-";
            //
            // comboTransactionName
            //
            comboTransactionName.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            comboTransactionName.DropDownStyle = ComboBoxStyle.DropDownList;
            comboTransactionName.FormattingEnabled = true;
            comboTransactionName.Location = new Point(279, 13);
            comboTransactionName.Name = "comboTransactionName";
            comboTransactionName.Size = new Size(212, 33);
            comboTransactionName.TabIndex = 1;
            comboTransactionName.SelectedIndexChanged += comboTransactionName_SelectedIndexChanged;
            //
            // labelLastCaption
            //
            labelLastCaption.AutoSize = true;
            labelLastCaption.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelLastCaption.Location = new Point(20, 16);
            labelLastCaption.Name = "labelLastCaption";
            labelLastCaption.Size = new Size(183, 28);
            labelLastCaption.TabIndex = 0;
            labelLastCaption.Text = "Transaksi Terakhir";
            //
            // labelHistoryTitle
            //
            labelHistoryTitle.AutoSize = true;
            labelHistoryTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelHistoryTitle.ForeColor = Color.Navy;
            labelHistoryTitle.Location = new Point(24, 258);
            labelHistoryTitle.Name = "labelHistoryTitle";
            labelHistoryTitle.Size = new Size(225, 32);
            labelHistoryTitle.TabIndex = 3;
            labelHistoryTitle.Text = "Riwayat Transaksi";
            //
            // buttonRefresh
            //
            buttonRefresh.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonRefresh.Location = new Point(925, 256);
            buttonRefresh.Name = "buttonRefresh";
            buttonRefresh.Size = new Size(112, 34);
            buttonRefresh.TabIndex = 4;
            buttonRefresh.Text = "Refresh";
            buttonRefresh.UseVisualStyleBackColor = true;
            buttonRefresh.Click += buttonRefresh_Click;
            //
            // dataGridHistory
            //
            dataGridHistory.AllowUserToAddRows = false;
            dataGridHistory.AllowUserToDeleteRows = false;
            dataGridHistory.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridHistory.AutoGenerateColumns = false;
            dataGridHistory.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridHistory.BackgroundColor = Color.White;
            dataGridHistory.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridHistory.Columns.AddRange(new DataGridViewColumn[] { colDate, colTransaction, colLastAmount, colAmountDiff, colCurrentAmount });
            dataGridHistory.Location = new Point(24, 300);
            dataGridHistory.MultiSelect = false;
            dataGridHistory.Name = "dataGridHistory";
            dataGridHistory.ReadOnly = true;
            dataGridHistory.RowHeadersVisible = false;
            dataGridHistory.RowHeadersWidth = 62;
            dataGridHistory.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridHistory.Size = new Size(1013, 345);
            dataGridHistory.TabIndex = 5;
            dataGridHistory.CellFormatting += dataGridHistory_CellFormatting;
            //
            // colDate
            //
            colDate.DataPropertyName = "CreateAt";
            colDate.HeaderText = "Tanggal";
            colDate.MinimumWidth = 8;
            colDate.Name = "colDate";
            colDate.ReadOnly = true;
            //
            // colTransaction
            //
            colTransaction.DataPropertyName = "TransactionName";
            colTransaction.HeaderText = "Transaksi";
            colTransaction.MinimumWidth = 8;
            colTransaction.Name = "colTransaction";
            colTransaction.ReadOnly = true;
            //
            // colLastAmount
            //
            colLastAmount.DataPropertyName = "LastAmount";
            colLastAmount.HeaderText = "Saldo Awal";
            colLastAmount.MinimumWidth = 8;
            colLastAmount.Name = "colLastAmount";
            colLastAmount.ReadOnly = true;
            //
            // colAmountDiff
            //
            colAmountDiff.DataPropertyName = "AmountDiff";
            colAmountDiff.HeaderText = "Perubahan";
            colAmountDiff.MinimumWidth = 8;
            colAmountDiff.Name = "colAmountDiff";
            colAmountDiff.ReadOnly = true;
            //
            // colCurrentAmount
            //
            colCurrentAmount.DataPropertyName = "CurrentAmount";
            colCurrentAmount.HeaderText = "Saldo Akhir";
            colCurrentAmount.MinimumWidth = 8;
            colCurrentAmount.Name = "colCurrentAmount";
            colCurrentAmount.ReadOnly = true;
            //
            // ContentBalance
            //
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(240, 244, 255);
            Controls.Add(dataGridHistory);
            Controls.Add(buttonRefresh);
            Controls.Add(labelHistoryTitle);
            Controls.Add(panelLastTransaction);
            Controls.Add(panelSaldo);
            Controls.Add(labelTitle);
            Name = "ContentBalance";
            Size = new Size(1061, 665);
            panelSaldo.ResumeLayout(false);
            panelSaldo.PerformLayout();
            panelLastTransaction.ResumeLayout(false);
            panelLastTransaction.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridHistory).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelTitle;
        private Panel panelSaldo;
        private Label labelOwner;
        private Label labelSaldoAmount;
        private Label labelSaldoCaption;
        private Panel panelLastTransaction;
        private Label labelLastDate;
        private Label labelLastDiff;
        private Label labelLastName;
        private ComboBox comboTransactionName;
        private Label labelLastCaption;
        private Label labelHistoryTitle;
        private Button buttonRefresh;
        private DataGridView dataGridHistory;
        private DataGridViewTextBoxColumn colDate;
        private DataGridViewTextBoxColumn colTransaction;
        private DataGridViewTextBoxColumn colLastAmount;
        private DataGridViewTextBoxColumn colAmountDiff;
        private DataGridViewTextBoxColumn colCurrentAmount;
    }
}
