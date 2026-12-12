using BCrypt.Net;
using MovingMoney;
using visual2_1125170080.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Windows.Forms;

namespace MovingMoney.Views.Forms
{
    public partial class ForgotPasswordForm : Form
    {
        
        public ForgotPasswordForm()
        {
            InitializeComponent();
        }

        private void buttonClose_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private async void buttonReset_Click(object sender, EventArgs e)
        {
            if (String.IsNullOrEmpty(textEmail.Text.Trim()))
            {
                MessageBox.Show("Please enter your email.");
                return;
            }

            if (!System.Net.Mail.MailAddress.TryCreate(textEmail.Text.Trim(), out _))
            {
                MessageBox.Show("Please enter a valid email address.");
                return;
            }

            var email = textEmail.Text.Trim();
            sendResetPassword(new User { Email = email }); // need to be mod by service
            
        }

        private async void sendResetPassword(User user)
        {
            try
            {
                string newPassword = GenerateRandomPassword(8);

                var smtpClient = new SmtpClient("smtp.gmail.com")
                {
                    Port = 587,
                    Credentials = new NetworkCredential("pandri.academy@gmail.com", "ygve bjnk bvtz msng"),
                    EnableSsl = true,
                };

                var mailMessage = new MailMessage
                {
                    From = new MailAddress("andrijoe90@gmail.com"),
                    Subject = "Reset Password Aplikasi",
                    Body = $"Halo {user.FirstName},\n\nPassword baru Anda adalah: {newPassword}\n\nSilakan segera login dan ubah password kamu.",
                    IsBodyHtml = false,
                    // <h1></h1>, <p></p>
                };
                mailMessage.To.Add(user.Email); // table.kolom / model.property

                await smtpClient.SendMailAsync(mailMessage); // method untuk kirim email

                var hashPassword = BCrypt.Net.BCrypt.HashPassword(newPassword);
                //user.PasswordHash = hashPassword; // password member lama ditimpa dengan password baru yang sudah di hash
                

                MessageBox.Show("Email reset password berhasil dikirim.");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Gagal mengirim email: {ex.Message}");
            }
        }

        private string GenerateRandomPassword(int length)
        {
            /*string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
            string password = "";
            Random rand = new Random();
            for (int i = 0; i < length; i++)
            {
                int position = rand.Next(chars.Length);
                password += chars[position];
            }
            return password;*/
            var newPassword = new Random().Next(1000, 9999).ToString();
            return newPassword;
        }

        private void buttonBack_Click(object sender, EventArgs e)
        {
            visual2_1125170080.Form1 mainForm = new visual2_1125170080.Form1();
            mainForm.ShowDialog();
            this.Hide();
        }
    }
}
