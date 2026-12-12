namespace visual2_1125170080.Views.SideMenuContents
{
    partial class ContentAccount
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
            components = new System.ComponentModel.Container();
            textAccount = new Label();
            textAccountName = new TextBox();
            textNo = new Label();
            label2 = new Label();
            comboPurpose = new ComboBox();
            buttonClear = new Button();
            buttonSubmit = new Button();
            dataGridAccount = new DataGridView();
            contextMenuStrip1 = new ContextMenuStrip(components);
            textAccountNo = new TextBox();
            ((System.ComponentModel.ISupportInitialize)dataGridAccount).BeginInit();
            SuspendLayout();
            // 
            // textAccount
            // 
            textAccount.AutoSize = true;
            textAccount.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textAccount.Location = new Point(52, 71);
            textAccount.Name = "textAccount";
            textAccount.Size = new Size(155, 30);
            textAccount.TabIndex = 0;
            textAccount.Text = "Account Name";
            // 
            // textAccountName
            // 
            textAccountName.Location = new Point(52, 112);
            textAccountName.Multiline = true;
            textAccountName.Name = "textAccountName";
            textAccountName.Size = new Size(308, 46);
            textAccountName.TabIndex = 1;
            // 
            // textNo
            // 
            textNo.AutoSize = true;
            textNo.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textNo.Location = new Point(52, 186);
            textNo.Name = "textNo";
            textNo.Size = new Size(177, 30);
            textNo.TabIndex = 3;
            textNo.Text = "Account Number";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(52, 293);
            label2.Name = "label2";
            label2.Size = new Size(92, 30);
            label2.TabIndex = 5;
            label2.Text = "Purpose";
            // 
            // comboPurpose
            // 
            comboPurpose.FormattingEnabled = true;
            comboPurpose.Items.AddRange(new object[] { "Tabungan", "RDN", "Deposito", "Tabungan Pendidikan", "Tabungan Pensiun", "Tabungan Lainya" });
            comboPurpose.Location = new Point(52, 326);
            comboPurpose.Name = "comboPurpose";
            comboPurpose.Size = new Size(308, 33);
            comboPurpose.TabIndex = 6;
            // 
            // buttonClear
            // 
            buttonClear.Location = new Point(52, 404);
            buttonClear.Name = "buttonClear";
            buttonClear.Size = new Size(136, 44);
            buttonClear.TabIndex = 7;
            buttonClear.Text = "Clear";
            buttonClear.UseVisualStyleBackColor = true;
            buttonClear.Click += buttonClear_Click;
            // 
            // buttonSubmit
            // 
            buttonSubmit.Location = new Point(224, 404);
            buttonSubmit.Name = "buttonSubmit";
            buttonSubmit.Size = new Size(136, 44);
            buttonSubmit.TabIndex = 8;
            buttonSubmit.Text = "Submit";
            buttonSubmit.UseVisualStyleBackColor = true;
            buttonSubmit.Click += buttonSubmit_Click;
            // 
            // dataGridAccount
            // 
            dataGridAccount.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridAccount.Location = new Point(452, 112);
            dataGridAccount.Name = "dataGridAccount";
            dataGridAccount.RowHeadersWidth = 62;
            dataGridAccount.Size = new Size(419, 466);
            dataGridAccount.TabIndex = 9;
            // 
            // contextMenuStrip1
            // 
            contextMenuStrip1.ImageScalingSize = new Size(24, 24);
            contextMenuStrip1.Name = "contextMenuStrip1";
            contextMenuStrip1.Size = new Size(61, 4);
            // 
            // textAccountNo
            // 
            textAccountNo.Location = new Point(52, 219);
            textAccountNo.Multiline = true;
            textAccountNo.Name = "textAccountNo";
            textAccountNo.Size = new Size(308, 46);
            textAccountNo.TabIndex = 10;
            // 
            // ContentAccount
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 192, 128);
            Controls.Add(textAccountNo);
            Controls.Add(dataGridAccount);
            Controls.Add(buttonSubmit);
            Controls.Add(buttonClear);
            Controls.Add(comboPurpose);
            Controls.Add(label2);
            Controls.Add(textNo);
            Controls.Add(textAccountName);
            Controls.Add(textAccount);
            Name = "ContentAccount";
            Size = new Size(958, 805);
            ((System.ComponentModel.ISupportInitialize)dataGridAccount).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label textAccount;
        private TextBox textAccountName;
        private Label textNo;
        private Label label2;
        private ComboBox comboPurpose;
        private Button buttonClear;
        private Button buttonSubmit;
        private DataGridView dataGridAccount;
        private ContextMenuStrip contextMenuStrip1;
        private TextBox textAccountNo;
    }
}
