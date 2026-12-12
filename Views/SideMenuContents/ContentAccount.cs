using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using visual2_1125170080.Data;
using visual2_1125170080.Services;
using visual2_1125170080.Models;

namespace visual2_1125170080.Views.SideMenuContents
{
    public partial class ContentAccount : UserControl
    {
        private readonly AppDbContext db;
        private readonly User operatorUser;
        private readonly AccountService accountService;
        public ContentAccount(AppDbContext dbPassing, User operatorUserPassing)
        {
            db = dbPassing;
            operatorUser = operatorUserPassing;
            accountService = new AccountService(db, operatorUser);
            InitializeComponent();
            generateAccountNumber();
            _ = LoadAccounts();
        }

        private async Task LoadAccounts()
        {
            List<Account> accounts = await accountService.getAccountsByUserId(operatorUser.Id);

            if (dataGridAccount.Columns.Count == 0)
            {
                string[] headers = { "Id", "Account Number", "Account Name", "Purpose" };
                foreach (string header in headers)
                    dataGridAccount.Columns.Add(header, header);
                dataGridAccount.Columns[0].Visible = false;
            }

            dataGridAccount.Rows.Clear();
            foreach (Account account in accounts)
            {
                dataGridAccount.Rows.Add(account.Id, account.AccountNumber,
                    account.AccountName, account.Purpose);
            }
        }

        private void generateAccountNumber()
        {
            Random random = new Random();
            string accountNumber = random.Next(100000, 999999).ToString();
            textAccountNo.Text = accountNumber;
        }

        private void buttonClear_Click(object sender, EventArgs e)
        {
            textAccountName.Text = string.Empty;
            textAccountNo.Text = string.Empty;
            comboPurpose.SelectedIndex = -1;
            generateAccountNumber();
        }

        private async void buttonSubmit_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textAccountName.Text))
            {
                MessageBox.Show("Account name is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(textAccountNo.Text))
            {
                MessageBox.Show("Account number is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(textAccountNo.Text, out decimal accountNumber))
            {
                MessageBox.Show("Account number must be a valid number.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (accountNumber < 0)
            {
                MessageBox.Show("Account number cannot be negative.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }


            if (comboPurpose.SelectedItem == null)
            {
                MessageBox.Show("Please select a purpose.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Account account = new Account
            {
                AccountName = textAccountName.Text,
                AccountNumber = textAccountNo.Text,
                Purpose = comboPurpose.SelectedItem?.ToString() ?? string.Empty,
                UserId = operatorUser.Id,
                User = operatorUser
            };

            await accountService.saveAccount(account);
            await LoadAccounts();

            Dictionary<string, string> mapReceipt = new Dictionary<string, string>
            {
                {"Tanggal Pembuatan", account.CreateAt.ToString("g") },
                {"Nomor Rekening", account.AccountNumber },
                {"Nama Rekening", account.AccountName },
                {"Tujuan", account.Purpose }
            };

            PdfGenerator pdfGenerator = new PdfGenerator();
            pdfGenerator.generateReceiptPdf("Account_Receipt.pdf",  "Rekening Baru", "Rekening berhasil terdaftar", mapReceipt);
            ClearForm();
        }
        private void ClearForm()
        {
            textAccountName.Text = string.Empty;
            textAccountNo.Text = string.Empty;
            comboPurpose.SelectedIndex = -1;
            generateAccountNumber();
        }
    }
    }

