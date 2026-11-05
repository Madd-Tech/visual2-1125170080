namespace visual2_1125170080
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            BgLogin = new Microsoft.Web.WebView2.WinForms.WebView2();
            button1 = new Button();
            buttonGoogle = new Button();
            label2 = new Label();
            buttonLogin = new Button();
            buttonLoginGoogle = new Button();
            ((System.ComponentModel.ISupportInitialize)BgLogin).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(333, 56);
            label1.Name = "label1";
            label1.Size = new Size(212, 48);
            label1.TabIndex = 0;
            label1.Text = "Login Form";
            label1.Click += label1_Click;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(232, 169);
            textBox1.Multiline = true;
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(418, 46);
            textBox1.TabIndex = 1;
            textBox1.Text = "Username";
            // 
            // textBox2
            // 
            textBox2.Location = new Point(232, 261);
            textBox2.Multiline = true;
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(418, 46);
            textBox2.TabIndex = 2;
            textBox2.Text = "Password";
            // 
            // BgLogin
            // 
            BgLogin.AllowExternalDrop = true;
            BgLogin.CreationProperties = null;
            BgLogin.DefaultBackgroundColor = Color.White;
            BgLogin.Location = new Point(-4, 1);
            BgLogin.Name = "BgLogin";
            BgLogin.Size = new Size(892, 608);
            BgLogin.TabIndex = 3;
            BgLogin.ZoomFactor = 1D;
            BgLogin.Click += webView21_Click;
            // 
            // button1
            // 
            button1.Location = new Point(0, 0);
            button1.Name = "button1";
            button1.Size = new Size(75, 23);
            button1.TabIndex = 8;
            // 
            // buttonGoogle
            // 
            buttonGoogle.Location = new Point(0, 0);
            buttonGoogle.Name = "buttonGoogle";
            buttonGoogle.Size = new Size(75, 23);
            buttonGoogle.TabIndex = 7;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(333, 496);
            label2.Name = "label2";
            label2.Size = new Size(235, 38);
            label2.TabIndex = 6;
            label2.Text = "Forgot Password";
            label2.Click += label2_Click_1;
            // 
            // buttonLogin
            // 
            buttonLogin.Location = new Point(281, 363);
            buttonLogin.Name = "buttonLogin";
            buttonLogin.Size = new Size(305, 58);
            buttonLogin.TabIndex = 9;
            buttonLogin.Text = "Login";
            buttonLogin.UseVisualStyleBackColor = true;
            buttonLogin.Click += buttonLogin_Click_1;
            // 
            // buttonLoginGoogle
            // 
            buttonLoginGoogle.Location = new Point(281, 435);
            buttonLoginGoogle.Name = "buttonLoginGoogle";
            buttonLoginGoogle.Size = new Size(305, 58);
            buttonLoginGoogle.TabIndex = 10;
            buttonLoginGoogle.Text = "Login Google";
            buttonLoginGoogle.UseVisualStyleBackColor = true;
            buttonLoginGoogle.Click += buttonLoginGoogle_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(890, 611);
            Controls.Add(buttonLoginGoogle);
            Controls.Add(buttonLogin);
            Controls.Add(label2);
            Controls.Add(buttonGoogle);
            Controls.Add(button1);
            Controls.Add(textBox2);
            Controls.Add(textBox1);
            Controls.Add(label1);
            Controls.Add(BgLogin);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)BgLogin).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox textBox1;
        private TextBox textBox2;
        private Microsoft.Web.WebView2.WinForms.WebView2 BgLogin;
        private Button button1;
        private Button buttonGoogle;
        private Label label2;
        private Button buttonLogin;
        private Button buttonLoginGoogle;
    }
}
