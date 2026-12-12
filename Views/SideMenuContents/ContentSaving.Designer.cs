namespace visual2_1125170080.Views.SideMenuContents
{
    partial class ContentSaving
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
            label1 = new Label();
            textAmount = new TextBox();
            label2 = new Label();
            comboAccount = new ComboBox();
            label3 = new Label();
            textNote = new TextBox();
            buttonClear = new Button();
            buttonSubmit = new Button();
            dataGridSaving = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dataGridSaving).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(47, 58);
            label1.Name = "label1";
            label1.Size = new Size(90, 30);
            label1.TabIndex = 0;
            label1.Text = "Amount";
            // 
            // textAmount
            // 
            textAmount.Location = new Point(47, 91);
            textAmount.Multiline = true;
            textAmount.Name = "textAmount";
            textAmount.Size = new Size(316, 46);
            textAmount.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(47, 177);
            label2.Name = "label2";
            label2.Size = new Size(91, 30);
            label2.TabIndex = 2;
            label2.Text = "Account";
            // 
            // comboAccount
            // 
            comboAccount.DropDownStyle = ComboBoxStyle.DropDownList;
            comboAccount.FormattingEnabled = true;
            comboAccount.Location = new Point(47, 210);
            comboAccount.Name = "comboAccount";
            comboAccount.Size = new Size(316, 33);
            comboAccount.TabIndex = 3;
            comboAccount.SelectedValueChanged += comboAccount_SelectedValueChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(47, 280);
            label3.Name = "label3";
            label3.Size = new Size(61, 30);
            label3.TabIndex = 4;
            label3.Text = "Note";
            // 
            // textNote
            // 
            textNote.Location = new Point(47, 313);
            textNote.Multiline = true;
            textNote.Name = "textNote";
            textNote.Size = new Size(316, 203);
            textNote.TabIndex = 5;
            // 
            // buttonClear
            // 
            buttonClear.Location = new Point(47, 545);
            buttonClear.Name = "buttonClear";
            buttonClear.Size = new Size(149, 46);
            buttonClear.TabIndex = 6;
            buttonClear.Text = "Clear";
            buttonClear.UseVisualStyleBackColor = true;
            buttonClear.Click += buttonClear_Click;
            // 
            // buttonSubmit
            // 
            buttonSubmit.Location = new Point(214, 545);
            buttonSubmit.Name = "buttonSubmit";
            buttonSubmit.Size = new Size(149, 46);
            buttonSubmit.TabIndex = 7;
            buttonSubmit.Text = "Submit";
            buttonSubmit.UseVisualStyleBackColor = true;
            buttonSubmit.Click += buttonSubmit_Click;
            // 
            // dataGridSaving
            // 
            dataGridSaving.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridSaving.Location = new Point(458, 91);
            dataGridSaving.Name = "dataGridSaving";
            dataGridSaving.RowHeadersWidth = 62;
            dataGridSaving.Size = new Size(429, 500);
            dataGridSaving.TabIndex = 8;
            // 
            // ContentSaving
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 128, 0);
            Controls.Add(dataGridSaving);
            Controls.Add(buttonSubmit);
            Controls.Add(buttonClear);
            Controls.Add(textNote);
            Controls.Add(label3);
            Controls.Add(comboAccount);
            Controls.Add(label2);
            Controls.Add(textAmount);
            Controls.Add(label1);
            Name = "ContentSaving";
            Size = new Size(971, 710);
            ((System.ComponentModel.ISupportInitialize)dataGridSaving).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox textAmount;
        private Label label2;
        private ComboBox comboAccount;
        private Label label3;
        private TextBox textNote;
        private Button buttonClear;
        private Button buttonSubmit;
        private DataGridView dataGridSaving;
    }
}
