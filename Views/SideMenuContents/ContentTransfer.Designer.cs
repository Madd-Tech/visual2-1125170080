namespace visual2_1125170080.Views.SideMenuContents
{
    partial class ContentTransfer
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
            label1 = new Label();
            comboAccount = new ComboBox();
            label2 = new Label();
            comboCoop = new ComboBox();
            label3 = new Label();
            textBeneNo = new TextBox();
            label4 = new Label();
            label6 = new Label();
            textNote = new TextBox();
            buttonTransfer = new Button();
            dataGridTransfer = new DataGridView();
            labelBalance = new Label();
            textNominal = new TextBox();
            label8 = new Label();
            textFee = new TextBox();
            timerTransfer = new System.Windows.Forms.Timer(components);
            ((System.ComponentModel.ISupportInitialize)dataGridTransfer).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(66, 65);
            label1.Name = "label1";
            label1.Size = new Size(91, 30);
            label1.TabIndex = 0;
            label1.Text = "Account";
            label1.Click += label1_Click;
            // 
            // comboAccount
            // 
            comboAccount.FormattingEnabled = true;
            comboAccount.Location = new Point(66, 98);
            comboAccount.Name = "comboAccount";
            comboAccount.Size = new Size(298, 33);
            comboAccount.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(66, 152);
            label2.Name = "label2";
            label2.Size = new Size(134, 30);
            label2.TabIndex = 2;
            label2.Text = "Cooperation";
            // 
            // comboCoop
            // 
            comboCoop.FormattingEnabled = true;
            comboCoop.Location = new Point(66, 185);
            comboCoop.Name = "comboCoop";
            comboCoop.Size = new Size(298, 33);
            comboCoop.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(66, 237);
            label3.Name = "label3";
            label3.Size = new Size(154, 30);
            label3.TabIndex = 4;
            label3.Text = "Beneficiary No";
            // 
            // textBeneNo
            // 
            textBeneNo.Location = new Point(66, 270);
            textBeneNo.Name = "textBeneNo";
            textBeneNo.Size = new Size(298, 31);
            textBeneNo.TabIndex = 5;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(66, 317);
            label4.Name = "label4";
            label4.Size = new Size(94, 30);
            label4.TabIndex = 6;
            label4.Text = "Nominal";
            label4.Click += label4_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.Location = new Point(66, 480);
            label6.Name = "label6";
            label6.Size = new Size(61, 30);
            label6.TabIndex = 10;
            label6.Text = "Note";
            // 
            // textNote
            // 
            textNote.Location = new Point(66, 513);
            textNote.Multiline = true;
            textNote.Name = "textNote";
            textNote.Size = new Size(298, 145);
            textNote.TabIndex = 11;
            // 
            // buttonTransfer
            // 
            buttonTransfer.Location = new Point(66, 675);
            buttonTransfer.Name = "buttonTransfer";
            buttonTransfer.Size = new Size(154, 46);
            buttonTransfer.TabIndex = 12;
            buttonTransfer.Text = "Submit";
            buttonTransfer.UseVisualStyleBackColor = true;
            buttonTransfer.Click += buttonTransfer_Click;
            // 
            // dataGridTransfer
            // 
            dataGridTransfer.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridTransfer.Location = new Point(426, 270);
            dataGridTransfer.Name = "dataGridTransfer";
            dataGridTransfer.RowHeadersWidth = 62;
            dataGridTransfer.Size = new Size(681, 388);
            dataGridTransfer.TabIndex = 13;
            // 
            // labelBalance
            // 
            labelBalance.AutoSize = true;
            labelBalance.Font = new Font("Segoe UI", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelBalance.Location = new Point(426, 197);
            labelBalance.Name = "labelBalance";
            labelBalance.Size = new Size(83, 45);
            labelBalance.TabIndex = 14;
            labelBalance.Text = "0.00";
            // 
            // textNominal
            // 
            textNominal.Location = new Point(66, 350);
            textNominal.Multiline = true;
            textNominal.Name = "textNominal";
            textNominal.Size = new Size(298, 36);
            textNominal.TabIndex = 15;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label8.Location = new Point(66, 399);
            label8.Name = "label8";
            label8.Size = new Size(48, 30);
            label8.TabIndex = 16;
            label8.Text = "Fee";
            // 
            // textFee
            // 
            textFee.Location = new Point(66, 432);
            textFee.Multiline = true;
            textFee.Name = "textFee";
            textFee.Size = new Size(298, 36);
            textFee.TabIndex = 17;
            // 
            // ContentTransfer
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.DarkSalmon;
            Controls.Add(textFee);
            Controls.Add(label8);
            Controls.Add(textNominal);
            Controls.Add(labelBalance);
            Controls.Add(dataGridTransfer);
            Controls.Add(buttonTransfer);
            Controls.Add(textNote);
            Controls.Add(label6);
            Controls.Add(label4);
            Controls.Add(textBeneNo);
            Controls.Add(label3);
            Controls.Add(comboCoop);
            Controls.Add(label2);
            Controls.Add(comboAccount);
            Controls.Add(label1);
            Name = "ContentTransfer";
            Size = new Size(1182, 779);
            ((System.ComponentModel.ISupportInitialize)dataGridTransfer).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private ComboBox comboAccount;
        private Label label2;
        private ComboBox comboCoop;
        private Label label3;
        private TextBox textBeneNo;
        private Label label4;
        private TextBox textBox2;
        private Label label5;
        private TextBox textBox3;
        private Label label6;
        private TextBox textNote;
        private Button buttonTransfer;
        private DataGridView dataGridTransfer;
        private Label labelBalance;
        private TextBox textNominal;
        private Label label8;
        private TextBox textFee;
        private System.Windows.Forms.Timer timerTransfer;
    }
}
