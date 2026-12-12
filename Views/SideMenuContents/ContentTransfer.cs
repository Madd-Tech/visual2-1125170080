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
using visual2_1125170080.ApiServices;

namespace visual2_1125170080.Views.SideMenuContents
{
    public partial class ContentTransfer : UserControl
    {
        private readonly User operUser;
        private readonly BalanceService balanceService;
        private readonly AccountService accountService;
        private readonly AppDbContext? dbConn;
        private readonly ApiSettingService apiSettingService;
        private  OutgoingApiClient outgoingApiClient;

        public ContentTransfer(User operUser, AppDbContext? dbConn)
        {
            InitializeComponent();
            this.operUser = operUser;
            this.dbConn = dbConn;
            this.balanceService = new BalanceService(dbConn, operUser);
            this.accountService = new AccountService(dbConn, operUser);
            this.apiSettingService = new ApiSettingService(dbConn);
            _ = loadInit();
        }

        private async Task loadInit()
        {
            List<Account> accounts = await accountService.getAccountsByUserId(operUser.Id);
            comboAccount.DisplayMember = "DisplayText";
            comboAccount.ValueMember = "AccountItem";
            comboAccount.DataSource = accounts.Select(a => new
            {
                DisplayText = $"{a.AccountNumber} - {a.AccountName}",
                AccountItem = a
            }).ToList();
            comboAccount.SelectedIndex = -1;
            /////////////////////////////////////////////////////
            List<ApiSetting> apiSettings = await apiSettingService.List();
            comboCoop.DataSource = apiSettings.Select(
                ast => new
                {
                    Display = $"{ast.CoopCode} - {ast.BaseUrl}",
                    CoopItem = ast
                }).ToList();
            comboCoop.DisplayMember = "Display";
            comboCoop.ValueMember = "CoopItem";
            comboAccount.SelectedIndex = -1;
            ////////////////////////////////////////////////////
            ///
            FinanceService financeService = new FinanceService(dbConn, operUser);
            FinanceSetting financeSetting = await financeService.GetFinanceSettingByUserId(operUser.Id);
            textFee.Text = financeSetting.AdminFee.ToString();
        }
        public ContentTransfer()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private async void buttonTransfer_Click(object? sender, EventArgs e)
        {
            if (comboAccount.SelectedValue is not Account)
            {
                MessageBox.Show("Silakan pilih rekening sumber terlebih dahulu.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                comboAccount.Focus();
                return;
            }

            if (comboCoop.SelectedValue is not ApiSetting)
            {
                MessageBox.Show("Silakan pilih cooperation terlebih dahulu.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                comboCoop.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(textBeneNo.Text))
            {
                MessageBox.Show("Nomor rekening penerima wajib diisi.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBeneNo.Focus();
                return;
            }

            if (!double.TryParse(textNominal.Text.Trim(), out double nominal) || nominal <= 0)
            {
                MessageBox.Show("Nominal harus berupa angka dan lebih besar dari 0.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textNominal.Focus();
                return;
            }

            if (!double.TryParse(textFee.Text.Trim(), out double fee) || fee < 0)
            {
                MessageBox.Show("Fee harus berupa angka dan tidak boleh kurang dari 0.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textFee.Focus();
                return;

            }

            Account account = comboAccount.SelectedValue as Account;
            ApiSetting apiSetting = comboCoop.SelectedValue as ApiSetting;
            TransferRequestDto transferRequest = new TransferRequestDto();
            transferRequest.Amount = double.Parse(textNominal.Text);
            transferRequest.DestinationAccountNumber = textBeneNo.Text.Trim();
            transferRequest.SourceAccountNumber = account.AccountNumber;
            outgoingApiClient = new OutgoingApiClient(apiSetting);
            //outgoingApiClient.CheckBalanceThenTransferAsync(transferRequest);
            ApiResult<TransferResponseDto> response = await outgoingApiClient.
                CheckBalanceThenTransferAsync(transferRequest);
            if (response.IsSuccess)
            {
                BalanceService balanceService = new BalanceService(dbConn, operUser);
               await balanceService.debit(account, double.Parse(textFee.Text), "Fee",
                    $"Fee Transfer ke koperasi {apiSetting.CoopName} - {textBeneNo}");
                await balanceService.debit(account, double.Parse(textNominal.Text), "Transfer",
                    $"Fee Transfer ke koperasi {apiSetting.CoopName} - {textBeneNo}");

                MessageBox.Show("Transfer berhasil diproses.", "Sukses",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                TransferResponseDto? transferData = response.Data;
                Dictionary<string, string> mapReceipt = new Dictionary<string, string>
                {
                    {"Tanggal Transaksi", DateTime.Now.ToString("g") },
                    {"No Referensi", string.IsNullOrWhiteSpace(transferData?.ReferenceNumber) ? "-" : transferData.ReferenceNumber },
                    {"Rekening Sumber", account.AccountNumber },
                    {"Nama Rekening", account.AccountName },
                    {"Koperasi Tujuan", $"{apiSetting.CoopCode} - {apiSetting.CoopName}" },
                    {"Rekening Tujuan", textBeneNo.Text.Trim() },
                    {"Nominal", formatRupiah(nominal) },
                    {"Biaya Admin", formatRupiah(fee) },
                    {"Total Debit", formatRupiah(nominal + fee) },
                    {"Status", string.IsNullOrWhiteSpace(transferData?.Status) ? "Berhasil" : transferData.Status }
                };

                new PdfGenerator().generateReceiptPdf("Transfer_Receipt", "Transfer Antar Koperasi",
                    "Transfer berhasil diproses", mapReceipt);
            }
            else
            {
                MessageBox.Show($"Transfer Gagal: {response.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private static string formatRupiah(double amount)
        {
            return "Rp " + amount.ToString("N0", new System.Globalization.CultureInfo("id-ID"));
        }
    }
}
