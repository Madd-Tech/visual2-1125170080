using Google.Apis.Auth;
using Google.Apis.Auth.OAuth2;
using Google.Apis.Util.Store;
using visual2_1125170080.Data;
using visual2_1125170080.Views;
using visual2_1125170080.Models;


namespace visual2_1125170080
{
    using Microsoft.Web.WebView2.WinForms;
    using visual2_1125170080.Services;
    using static visual2_1125170080.Services.IMasterDataServices;

    public partial class Form1 : Form
    {
        private readonly AppDbContext dbConnection;

        // Dipakai oleh WinForms designer.
        public Form1()
        {
            InitializeComponent();
        }

        public Form1(AppDbContext db)
        {
            InitializeComponent();
            dbConnection = db;
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click_1(object sender, EventArgs e)
        {

        }

        public async Task<GoogleJsonWebSignature.Payload?> LoginAsync()
        {
            ClientSecrets secrets = new ClientSecrets
            {
                ClientId = "91689208808-iqv0b0uhu6q832pal4cb8e7trldoddoo.apps.googleusercontent.com",
                ClientSecret = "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"
            };

            string[] scopes = new string[] { "email", "profile", "openid" };

            UserCredential credential = await GoogleWebAuthorizationBroker.AuthorizeAsync(
                secrets,
                scopes,
                "user",
                CancellationToken.None,
                new FileDataStore("Google.Apis.Auth.Store")
                );

            if (credential.Token.IsStale)
            {
                bool result = await credential.RefreshTokenAsync(CancellationToken.None);
                if (!result)
                {
                    MessageBox.Show("gagal refresh token akses");
                    return null;
                }
            }

            GoogleJsonWebSignature.Payload payload = await GoogleJsonWebSignature.ValidateAsync(credential.Token.IdToken);
            return payload;
        }

        private async void buttonLogin_Click_1(object sender, EventArgs e)
        {
            try
            {
                UserServices userService = new UserServices(dbConnection, null);
                MasterDataService masterDataService = new MasterDataService(dbConnection, null);
                await masterDataService.InsertSeedRole(); // data hardcode: insert manual
                await userService.InsertSeed(); // data hardcode: insert manual

                string username = textBox1.Text.Trim();
                string password = textBox2.Text.Trim();

                if (string.IsNullOrWhiteSpace(username) || username == "Username")
                {
                    MessageBox.Show("Username wajib diisi.", "Login",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                List<User> users = await userService.GetAllUsersAsync();
                User? user = users.FirstOrDefault(u => u.Username == username);

                if (user == null)
                {
                    MessageBox.Show("Username tidak ditemukan.", "Login",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string storedPassword = user.PasswordHash != null
                    ? System.Text.Encoding.UTF8.GetString(user.PasswordHash)
                    : string.Empty;

                if (storedPassword != password)
                {
                    MessageBox.Show("Password salah.", "Login",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                OpenIndexForm(user);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Login gagal: {ex.InnerException?.Message ?? ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void OpenIndexForm(User? user)
        {
            IndexForm indexForm = new IndexForm(dbConnection, user);
            indexForm.FormClosed += (s, args) => this.Close();
            indexForm.Show();
            this.Hide();
        }

        private async void buttonLoginGoogle_Click(object sender, EventArgs e)
        {
            try
            {
                ClearGoogleTokenCacheAsync();
                GoogleJsonWebSignature.Payload? signedParameter = await LoginAsync();
                if (signedParameter == null)
                {
                    return;
                }

                UserServices userService = new UserServices(dbConnection, null);
                MasterDataService masterDataService = new MasterDataService(dbConnection, null);
                await masterDataService.InsertSeedRole(); // data hardcode: insert manual
                await userService.InsertSeed(); // data hardcode: insert manual
                User? user = await userService.GetUserByEmail(signedParameter.Email);
                if (user == null)
                {
                    DialogResult result = MessageBox.Show("Apakah Anda ingin mendaftar dengan email " + signedParameter.Email + " sebagai Member?", "Konfirmasi Pendaftaran",
                        MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    string roleName = result == DialogResult.Yes ? "Member" : "Admin";
                    user = await userService.RegistByGmail(signedParameter, user, roleName);
                }
                else
                {
                    MessageBox.Show("Selamat datang kembali, " + user.Username + "!");
                }

                OpenIndexForm(user);
             
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Login Google gagal: {ex.InnerException?.Message ?? ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

          
        }

        private void webView21_Click(object sender, EventArgs e)
        {

        }

        private async void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                await BgLogin.EnsureCoreWebView2Async();
                BgLoader.LoadVideo(BgLogin);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal memuat video background: " + ex.Message);
            }
        }
        private const string GoogleTokenStoreName = "Google.Apis.Auth.Store";
        public static async Task ClearGoogleTokenCacheAsync()
        {
            FileDataStore tokenStore = new FileDataStore(GoogleTokenStoreName);
            await tokenStore.ClearAsync();
        }

    }
}
