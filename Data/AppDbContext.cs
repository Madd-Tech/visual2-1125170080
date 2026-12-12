using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using visual2_1125170080.Models;
using visual2_1125170080.Models;

namespace visual2_1125170080.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext() : base(GetOptionsFromAppSettings())
        {
        }

        private static DbContextOptions<AppDbContext> GetOptionsFromAppSettings()
        {
            string settingsPath = AppDomain.CurrentDomain.BaseDirectory;
            settingsPath = settingsPath.IndexOf("bin") >= 0 ? settingsPath.Substring(0, settingsPath.IndexOf("bin")) : settingsPath;
            settingsPath = Path.Combine(settingsPath, "appsettings.json");
            if (!File.Exists(settingsPath))
                throw new FileNotFoundException($"Configuration file not found: {settingsPath}");

            var json = File.ReadAllText(settingsPath);
            using var doc = JsonDocument.Parse(json);

            string? connectionString = null;
            if (doc.RootElement.TryGetProperty("ConnectionStrings", out var cs) &&
                cs.TryGetProperty("DefaultConnection", out var dc))
            {
                connectionString = dc.GetString();
            }

            if (string.IsNullOrWhiteSpace(connectionString))
                throw new InvalidOperationException("Connection string 'DefaultConnection' not found in appsettings.json");

            var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();
            optionsBuilder.UseNpgsql(connectionString);
            return optionsBuilder.Options;
        }

        public DbSet<User> Users { get; set; } = null!;
        public DbSet<Role> Roles { get; set; } = null!;
        public DbSet<SideMenu> SideMenus { get; set; } = null!;
        public DbSet<RoleMenu> RoleMenus { get; set; } = null!;
        public DbSet<FinanceSetting> FinanceSettings { get; set; } = null!;
        public DbSet<Account> Accounts { get; set; } = null!;   
        public DbSet<Balance> Balances { get; set; } = null!;
        public DbSet<BalanceHistory> BalanceHistories { get; set; } = null!;
        public DbSet<ApiSetting> ApiSettings { get; set; } = null!;




        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<RoleMenu>().HasKey(rm => new { rm.Id, rm.RoleId, rm.SideMenuId });

            modelBuilder.Entity<Role>()
                .HasMany(r => r.RoleMenus)
                .WithOne(rm => rm.Role)
                .HasForeignKey(rm => rm.RoleId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Role>()
                .HasMany(r => r.Users)
                .WithOne(u => u.Role)
                .HasForeignKey(u => u.RoleId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<SideMenu>()
                .HasMany(m => m.RoleMenus)
                .WithOne(rm => rm.SideMenu)
                .HasForeignKey(rm => rm.SideMenuId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<SideMenu>()
                .HasOne(m => m.ParentSideMenu)
                .WithMany(m => m.Children)
                .HasForeignKey(m => m.ParentSideMenuId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Account>()
    .HasOne(a => a.User)
    .WithMany(u => u.Accounts)
    .HasForeignKey(a => a.UserId)
    .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<FinanceSetting>()
                .HasOne(fs => fs.User)
                .WithMany(u => u.FinanceSettings)
                .HasForeignKey(fs => fs.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<User>().HasQueryFilter(u => !u.IsDeleted);
            modelBuilder.Entity<ApiSetting>()
    .HasQueryFilter(apset => !apset.IsDeleted)
    .HasKey(apset => new { apset.Id, apset.CoopCode, apset.BaseUrl });

            modelBuilder.Entity<Balance>()
    .HasOne(b => b.Account)
    .WithMany(a => a.Balances)
    .HasForeignKey(b => b.AccountId)
    .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<BalanceHistory>()
                .HasOne(h => h.Balance)
                .WithMany(b => b.BalanceHistories)
                .HasForeignKey(h => h.BalanceId)
                .OnDelete(DeleteBehavior.Cascade);

            SeedBalance(modelBuilder);
        }
        private static void SeedBalance(ModelBuilder modelBuilder)
        {
            // Guid & tanggal harus tetap; kalau pakai Guid.NewGuid()/DateTime.UtcNow
            // setiap Add-Migration akan menganggap data seed berubah.
            Guid roleId = Guid.Parse("a0000000-0000-0000-0000-000000000001");
            Guid userId = Guid.Parse("b0000000-0000-0000-0000-000000000001");
            Guid balanceId = Guid.Parse("c0000000-0000-0000-0000-000000000001");
            DateTime seedDate = new DateTime(2026, 10, 1, 0, 0, 0, DateTimeKind.Utc);

            modelBuilder.Entity<Role>().HasData(new
            {
                Id = roleId,
                Name = "Nasabah",
                Description = "Role untuk data seed Balance",
                CreateAt = seedDate,
                IsDeleted = false
            });

            modelBuilder.Entity<User>().HasData(new
            {
                Id = userId,
                Username = "nasabah_seed",
                Email = "nasabah.seed@uts.local",
                FirstName = "Nasabah",
                LastName = "Seed",
                RoleId = roleId,
                IsSystemMaster = false,
                CoopName = string.Empty,
                CoopCode = string.Empty,
                CreateAt = seedDate,
                IsDeleted = false
            });

            // Objek anonim karena setter Amount private (encapsulation)
            modelBuilder.Entity<Balance>().HasData(new
            {
                Id = balanceId,
                UserId = userId,
                Amount = 1500000.0
            });

            modelBuilder.Entity<BalanceHistory>().HasData(
                CreateHistory("d0000000-0000-0000-0000-000000000001", balanceId, 0, 2000000, "Setor Tunai", seedDate.AddHours(8)),
                CreateHistory("d0000000-0000-0000-0000-000000000002", balanceId, 2000000, -500000, "Tarik Tunai", seedDate.AddDays(2).AddHours(10)),
                CreateHistory("d0000000-0000-0000-0000-000000000003", balanceId, 1500000, -250000, "Transfer", seedDate.AddDays(4).AddHours(13)),
                CreateHistory("d0000000-0000-0000-0000-000000000004", balanceId, 1250000, 1000000, "Setor Tunai", seedDate.AddDays(9).AddHours(9)),
                CreateHistory("d0000000-0000-0000-0000-000000000005", balanceId, 2250000, -350000, "Pembayaran Listrik", seedDate.AddDays(14).AddHours(15)),
                CreateHistory("d0000000-0000-0000-0000-000000000006", balanceId, 1900000, -400000, "Transfer", seedDate.AddDays(19).AddHours(11))
            );
        }

        private static BalanceHistory CreateHistory(string id, Guid balanceId, double lastAmount, double amountDiff, string transactionName, DateTime createdAt)
        {
            return new BalanceHistory
            {
                Id = Guid.Parse(id),
                BalanceId = balanceId,
                LastAmount = lastAmount,
                AmountDiff = amountDiff,
                CurrentAmount = lastAmount + amountDiff,
                TransactionName = transactionName,
                CreateAt = createdAt
            };
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {

            if (optionsBuilder.IsConfigured)
                return;
            string settingsPath = AppDomain.CurrentDomain.BaseDirectory;
            settingsPath = settingsPath.IndexOf("bin") >= 0 ? settingsPath.Substring(0, settingsPath.IndexOf("bin")) : settingsPath;
            settingsPath = Path.Combine(settingsPath, "appsettings.json");
            if (!File.Exists(settingsPath))
                throw new FileNotFoundException($"Configuration file not found: {settingsPath}");

            var json = File.ReadAllText(settingsPath);
            using var doc = JsonDocument.Parse(json);

            string? connectionString = null;
            if (doc.RootElement.TryGetProperty("ConnectionStrings", out var cs) &&
                cs.TryGetProperty("DefaultConnection", out var dc))
            {
                connectionString = dc.GetString();
            }

            if (string.IsNullOrWhiteSpace(connectionString))
                throw new InvalidOperationException("Connection string 'DefaultConnection' not found in appsettings.json");

            optionsBuilder.UseNpgsql(connectionString);
        }
    }
}