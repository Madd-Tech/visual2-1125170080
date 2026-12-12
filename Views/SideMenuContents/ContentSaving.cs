using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using visual2_1125170080.Data;
using visual2_1125170080.Models;
using visual2_1125170080.Services;

namespace visual2_1125170080.Views.SideMenuContents
{
    public partial class ContentSaving : UserControl
    {
        private readonly User operUser;
        private readonly AppDbContext _db;
        private readonly AccountService accountService;
        private readonly BalanceService balanceService;

        public ContentSaving(AppDbContext dbPassing, User operUserPassing)
        {
            _db = dbPassing;
            operUser = operUserPassing;
            accountService = new AccountService(_db, operUser);
            balanceService = new BalanceService(_db, operUser);
            InitializeComponent();
            setupGrid();
            _ = loadComboAccounts();
        }

        private bool isLoadingAccounts;
        private static readonly System.Globalization.CultureInfo IdCulture =
            System.Globalization.CultureInfo.GetCultureInfo("id-ID");

        private Account? SelectedAccount => comboAccount.SelectedValue as Account;

        private async Task loadComboAccounts()
        {
            isLoadingAccounts = true;
            try
            {
                List<Account> accounts = await accountService.getAccountsByUserId(operUser.Id);
                // DisplayMember/ValueMember diset sebelum DataSource supaya SelectedValue langsung berupa Account
                comboAccount.DisplayMember = "DisplayText";
                comboAccount.ValueMember = "AccountItem";
                comboAccount.DataSource = accounts.Select(a => new
                {
                    DisplayText = $"{a.AccountNumber} - {a.AccountName}",
                    AccountItem = a
                }).ToList();
                comboAccount.SelectedIndex = -1;

                if (accounts.Count == 0)
                    MessageBox.Show("Anda belum memiliki account. Silakan buat account terlebih dahulu di menu Account.",
                        "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Gagal memuat account: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                isLoadingAccounts = false;
            }
        }

        private void setupGrid()
        {
            dataGridSaving.Columns.Clear();
            dataGridSaving.Columns.Add("Id", "Id");
            dataGridSaving.Columns.Add("Tanggal", "Tanggal");
            dataGridSaving.Columns.Add("Transaksi", "Transaksi");
            dataGridSaving.Columns.Add("Nominal", "Nominal");
            dataGridSaving.Columns.Add("Note", "Note");
            dataGridSaving.Columns.Add("SaldoAwal", "Saldo Awal");
            dataGridSaving.Columns.Add("SaldoAkhir", "Saldo Akhir");
            dataGridSaving.Columns["Id"]!.Visible = false;
            dataGridSaving.AllowUserToAddRows = false;
            dataGridSaving.ReadOnly = true;
            dataGridSaving.RowHeadersVisible = false;
            dataGridSaving.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridSaving.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private async Task loadDataGrid(Account account)
        {
            dataGridSaving.Rows.Clear();
            List<BalanceHistory> balanceHistories = await balanceService.getBalanceHistory(account, "Saving");
            foreach (BalanceHistory history in balanceHistories)
            {
                dataGridSaving.Rows.Add(history.Id,
                    history.CreateAt.ToLocalTime().ToString("dd/MM/yyyy HH:mm"),
                    history.TransactionName,
                    formatRupiah(history.AmountDiff),
                    history.Note,
                    formatRupiah(history.LastAmount),
                    formatRupiah(history.CurrentAmount));
            }
            dataGridSaving.ClearSelection();
        }

        private void clearForm()
        {
            textAmount.Text = string.Empty;
            textNote.Text = string.Empty;
        }

        private void buttonClear_Click(object? sender, EventArgs e)
        {
            clearForm();
            comboAccount.SelectedIndex = -1;
            dataGridSaving.Rows.Clear();
        }

        private async void buttonSubmit_Click(object? sender, EventArgs e)
        {
            Account? account = SelectedAccount;
            if (account == null)
            {
                MessageBox.Show("Pilih account terlebih dahulu.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!double.TryParse(textAmount.Text, System.Globalization.NumberStyles.Number, IdCulture, out double amount) || amount <= 0)
            {
                MessageBox.Show("Amount harus berupa angka lebih dari 0.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string note = textNote.Text.Trim();
                Balance balance = await balanceService.credit(account, amount, "Saving", note);
                await loadDataGrid(account);

                Dictionary<string, string> mapReceipt = new Dictionary<string, string>
                {
                    {"Tanggal Transaksi", DateTime.Now.ToString("g") },
                    {"No Rekening", account.AccountNumber },
                    {"Nama Rekening", account.AccountName },
                    {"Jenis Transaksi", "Saving" },
                    {"Nominal", formatRupiah(amount) },
                    {"Saldo Akhir", formatRupiah(balance.Amount) },
                    {"Catatan", note }
                };
                clearForm();

                MessageBox.Show("Saving berhasil diproses.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
                PdfGenerator pdfGenerator = new PdfGenerator();
                pdfGenerator.generateReceiptPdf("Saving_Receipt.pdf", "Tabungan", "Menabung Berhasil diproses", mapReceipt);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Saving Gagal", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private async void comboAccount_SelectedValueChanged(object? sender, EventArgs e)
        {
            if (isLoadingAccounts) return;
            Account? account = SelectedAccount;
            if (account == null)
            {
                dataGridSaving.Rows.Clear();
                return;
            }

            try
            {
                await loadDataGrid(account);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Gagal memuat riwayat: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static string formatRupiah(double value) => "Rp " + value.ToString("N0", IdCulture);
    }
}
