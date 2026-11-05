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
    public partial class ContentBalance : UserControl
    {
        private const string AllTransactions = "Semua Transaksi";
        private static readonly CultureInfo idCulture = new CultureInfo("id-ID");

        private readonly IBalanceService? balanceService;
        private List<BalanceHistory> allHistories = new List<BalanceHistory>();
        private bool isLoaded;
        private bool isLoading;

        public ContentBalance()
        {
            InitializeComponent();
        }

        public ContentBalance(AppDbContext dbConnection, User? oprUser)
            : this()
        {
            balanceService = new BalanceService(dbConnection, oprUser);
        }

        protected override async void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            if (isLoaded || LicenseManager.UsageMode == LicenseUsageMode.Designtime || balanceService is null)
            {
                return;
            }

            isLoaded = true;
            await LoadBalanceAsync();
        }

        private async Task LoadBalanceAsync()
        {
            if (balanceService is null || isLoading)
            {
                return;
            }

            isLoading = true;
            try
            {
                Balance? balance = await balanceService.GetBalanceAsync();
                if (balance == null)
                {
                    labelSaldoAmount.Text = FormatRupiah(0);
                    labelOwner.Text = "Belum ada data saldo";
                    dataGridHistory.DataSource = null;
                    return;
                }

                labelSaldoAmount.Text = FormatRupiah(balance.Amount);
                labelOwner.Text = $"Pemilik: {balance.User?.FirstName ?? balance.User?.Username ?? "-"}";

                allHistories = await balanceService.GetHistoriesAsync();

                List<string> transactionNames = await balanceService.GetTransactionNamesAsync();
                transactionNames.Insert(0, AllTransactions);
                comboTransactionName.SelectedIndexChanged -= comboTransactionName_SelectedIndexChanged;
                comboTransactionName.DataSource = transactionNames;
                comboTransactionName.SelectedIndex = 0;
                comboTransactionName.SelectedIndexChanged += comboTransactionName_SelectedIndexChanged;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Gagal memuat data balance: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                isLoading = false;
            }

            await ShowLastTransactionAsync();
        }

        private async Task ShowLastTransactionAsync()
        {
            if (balanceService is null)
            {
                return;
            }

            string selectedName = comboTransactionName.SelectedItem as string ?? AllTransactions;

            // Pemanggilan overload: tanpa parameter untuk semua transaksi, dengan nama untuk filter
            BalanceHistory? lastHistory = selectedName == AllTransactions
                ? await balanceService.GetLastBalance()
                : await balanceService.GetLastBalance(selectedName);

            if (lastHistory == null)
            {
                labelLastName.Text = "-";
                labelLastDiff.Text = "-";
                labelLastDiff.ForeColor = Color.Black;
                labelLastDate.Text = "-";
            }
            else
            {
                labelLastName.Text = lastHistory.TransactionName;
                labelLastDiff.Text = FormatDiff(lastHistory.AmountDiff);
                labelLastDiff.ForeColor = lastHistory.AmountDiff >= 0 ? Color.ForestGreen : Color.Crimson;
                labelLastDate.Text = $"{lastHistory.CreateAt.ToLocalTime().ToString("dd MMMM yyyy HH:mm", idCulture)}  ·  Saldo akhir {FormatRupiah(lastHistory.CurrentAmount)}";
            }

            dataGridHistory.DataSource = null;
            dataGridHistory.DataSource = selectedName == AllTransactions
                ? allHistories
                : allHistories.Where(h => h.TransactionName == selectedName).ToList();
        }

        private async void comboTransactionName_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (isLoading)
            {
                return;
            }

            await ShowLastTransactionAsync();
        }

        private async void buttonRefresh_Click(object? sender, EventArgs e)
        {
            await LoadBalanceAsync();
        }

        private void dataGridHistory_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.Value == null)
            {
                return;
            }

            string columnName = dataGridHistory.Columns[e.ColumnIndex].Name;
            if (columnName == colDate.Name && e.Value is DateTime date)
            {
                e.Value = date.ToLocalTime().ToString("dd MMM yyyy HH:mm", idCulture);
                e.FormattingApplied = true;
            }
            else if (columnName == colAmountDiff.Name && e.Value is double diff)
            {
                e.Value = FormatDiff(diff);
                e.CellStyle.ForeColor = diff >= 0 ? Color.ForestGreen : Color.Crimson;
                e.FormattingApplied = true;
            }
            else if ((columnName == colLastAmount.Name || columnName == colCurrentAmount.Name) && e.Value is double amount)
            {
                e.Value = FormatRupiah(amount);
                e.FormattingApplied = true;
            }
        }

        private static string FormatRupiah(double value)
        {
            return value.ToString("C0", idCulture);
        }

        private static string FormatDiff(double value)
        {
            return (value >= 0 ? "+" : "-") + FormatRupiah(Math.Abs(value));
        }
    }
}
