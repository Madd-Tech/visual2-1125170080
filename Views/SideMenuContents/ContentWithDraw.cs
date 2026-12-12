using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Text;
using System.Windows.Forms;
using visual2_1125170080.Data;
using visual2_1125170080.Models;
using visual2_1125170080.Services;

namespace visual2_1125170080.Views.SideMenuContents
{
    public partial class ContentWithDraw : UserControl
    {
        private const string TransactionName = "Withdraw";
        private static readonly CultureInfo IdCulture = CultureInfo.GetCultureInfo("id-ID");

        private readonly AppDbContext _db;
        private readonly User operUser;
        private readonly AccountService accountService;
        private readonly BalanceService balanceService;

        private bool isLoadingAccounts;
        private Guid? selectedHistoryId;

        // Item combobox: menyimpan Account asli + teks yang ditampilkan
        private sealed class AccountOption
        {
            public AccountOption(Account account) => Account = account;
            public Account Account { get; }
            public override string ToString() => $"{Account.AccountNumber} - {Account.AccountName}";
        }

        public ContentWithDraw(AppDbContext dbPassing, User operUserPassing)
        {
            _db = dbPassing;
            operUser = operUserPassing;
            accountService = new AccountService(_db, operUser);
            balanceService = new BalanceService(_db, operUser);
            InitializeComponent();
            setupGrid();
            _ = loadComboAccounts();
        }

        private Account? SelectedAccount => (comboAccount.SelectedItem as AccountOption)?.Account;

        private void setupGrid()
        {
            dataGridWithdraw.Columns.Clear();
            dataGridWithdraw.Columns.Add("Id", "Id");
            dataGridWithdraw.Columns.Add("Tanggal", "Tanggal");
            dataGridWithdraw.Columns.Add("Nominal", "Nominal");
            dataGridWithdraw.Columns.Add("Note", "Note");
            dataGridWithdraw.Columns.Add("SaldoAwal", "Saldo Awal");
            dataGridWithdraw.Columns.Add("SaldoAkhir", "Saldo Akhir");
            dataGridWithdraw.Columns["Id"]!.Visible = false;
        }

        // READ: isi combobox dengan account milik user yang login
        private async Task loadComboAccounts()
        {
            isLoadingAccounts = true;
            try
            {
                List<Account> accounts = await accountService.getAccountsByUserId(operUser.Id);
                comboAccount.Items.Clear();
                foreach (Account account in accounts)
                    comboAccount.Items.Add(new AccountOption(account));
                comboAccount.SelectedIndex = -1;

                if (accounts.Count == 0)
                {
                    labelBalance.Text = "Belum ada account";
                    MessageBox.Show("Anda belum memiliki account. Silakan buat account terlebih dahulu di menu Account.",
                        "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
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

        // READ: saldo saat ini + riwayat withdraw untuk account terpilih
        private async Task loadAccountData(Account account)
        {
            Balance? balance = await balanceService.getBalanceByAccountId(account.Id);
            labelBalance.Text = formatRupiah(balance?.Amount ?? 0);

            dataGridWithdraw.Rows.Clear();
            List<BalanceHistory> histories = await balanceService.getBalanceHistory(account, TransactionName);
            foreach (BalanceHistory history in histories)
            {
                dataGridWithdraw.Rows.Add(history.Id,
                    history.CreateAt.ToLocalTime().ToString("dd/MM/yyyy HH:mm"),
                    formatRupiah(history.AmountDiff),
                    history.Note,
                    formatRupiah(history.LastAmount),
                    formatRupiah(history.CurrentAmount));
            }
            dataGridWithdraw.ClearSelection();
        }

        private async void comboAccount_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (isLoadingAccounts) return;
            resetInputs();

            Account? account = SelectedAccount;
            if (account == null)
            {
                labelBalance.Text = "-";
                dataGridWithdraw.Rows.Clear();
                return;
            }

            try
            {
                await loadAccountData(account);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Gagal memuat data: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // CREATE: tarik saldo
        private async void buttonSubmit_Click(object? sender, EventArgs e)
        {
            Account? account = SelectedAccount;
            if (!validateInput(account, out double amount)) return;

            try
            {
                Balance balance = await balanceService.debit(account!, amount, TransactionName, textNote.Text.Trim());
                await loadAccountData(account!);

                Dictionary<string, string> mapReceipt = new Dictionary<string, string>
                {
                    {"Tanggal Transaksi", DateTime.Now.ToString("g") },
                    {"No Rekening", account!.AccountNumber },
                    {"Nama Rekening", account.AccountName },
                    {"Jenis Transaksi", TransactionName },
                    {"Nominal", formatRupiah(amount) },
                    {"Sisa Saldo", formatRupiah(balance.Amount) },
                    {"Catatan", textNote.Text.Trim() }
                };
                resetInputs();

                MessageBox.Show("Withdraw berhasil diproses.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
                new PdfGenerator().generateReceiptPdf("Withdraw_Receipt.pdf", "Penarikan Saldo",
                    "Withdraw berhasil diproses", mapReceipt);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Withdraw Gagal", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // UPDATE: ubah nominal / catatan transaksi yang dipilih di grid
        private async void buttonUpdate_Click(object? sender, EventArgs e)
        {
            Account? account = SelectedAccount;
            if (selectedHistoryId == null)
            {
                MessageBox.Show("Pilih transaksi di tabel terlebih dahulu.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!validateInput(account, out double amount)) return;

            try
            {
                await balanceService.updateTransaction(selectedHistoryId.Value, amount, textNote.Text.Trim());
                resetInputs();
                await loadAccountData(account!);
                MessageBox.Show("Transaksi berhasil diperbarui.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Update Gagal", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // DELETE: batalkan transaksi, saldo dikembalikan
        private async void buttonDelete_Click(object? sender, EventArgs e)
        {
            Account? account = SelectedAccount;
            if (selectedHistoryId == null || account == null)
            {
                MessageBox.Show("Pilih transaksi di tabel terlebih dahulu.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult confirm = MessageBox.Show(
                "Batalkan transaksi withdraw ini? Nominalnya akan dikembalikan ke saldo.",
                "Konfirmasi Hapus", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes) return;

            try
            {
                await balanceService.deleteTransaction(selectedHistoryId.Value);
                resetInputs();
                await loadAccountData(account);
                MessageBox.Show("Transaksi berhasil dibatalkan.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Delete Gagal", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // Klik baris grid: isi form untuk Update/Delete
        private async void dataGridWithdraw_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            object? idValue = dataGridWithdraw.Rows[e.RowIndex].Cells["Id"].Value;
            if (idValue is not Guid historyId) return;

            BalanceHistory? history = await balanceService.getBalanceHistoryById(historyId);
            if (history == null) return;

            selectedHistoryId = history.Id;
            textAmount.Text = history.AmountDiff.ToString("0.##", IdCulture);
            textNote.Text = history.Note;
            buttonUpdate.Enabled = true;
            buttonDelete.Enabled = true;
            buttonSubmit.Enabled = false;
        }

        private void buttonClear_Click(object? sender, EventArgs e)
        {
            resetInputs();
        }

        private void textAmount_KeyPress(object? sender, KeyPressEventArgs e)
        {
            // hanya angka, backspace, dan pemisah desimal/ribuan
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != ',' && e.KeyChar != '.')
                e.Handled = true;
        }

        private bool validateInput(Account? account, out double amount)
        {
            amount = 0;
            if (account == null)
            {
                MessageBox.Show("Pilih account terlebih dahulu.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (string.IsNullOrWhiteSpace(textAmount.Text))
            {
                MessageBox.Show("Amount wajib diisi.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (!double.TryParse(textAmount.Text, NumberStyles.Number, IdCulture, out amount) || amount <= 0)
            {
                MessageBox.Show("Amount harus berupa angka lebih dari 0.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private void resetInputs()
        {
            selectedHistoryId = null;
            textAmount.Text = string.Empty;
            textNote.Text = string.Empty;
            buttonUpdate.Enabled = false;
            buttonDelete.Enabled = false;
            buttonSubmit.Enabled = true;
            dataGridWithdraw.ClearSelection();
        }

        private static string formatRupiah(double value) => "Rp " + value.ToString("N0", IdCulture);

        private void labelAccount_Click(object sender, EventArgs e)
        {

        }
    }
}
