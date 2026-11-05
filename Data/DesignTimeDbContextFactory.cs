using Microsoft.EntityFrameworkCore.Design;

namespace visual2_1125170080.Data
{
    // Dipakai hanya oleh EF Tools (Add-Migration / dotnet ef) untuk membuat
    // AppDbContext di design time. Konfigurasi koneksi tetap di AppDbContext
    // sendiri, jadi factory ini cukup memanggil ctor kosongnya.
    internal class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
    {
        public AppDbContext CreateDbContext(string[] args) => new AppDbContext();
    }
}
