using Microsoft.EntityFrameworkCore;
using visual2_1125170080.Data;

namespace visual2_1125170080
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            try
            {
                using (AppDbContext db = new AppDbContext())
                {
                    db.Database.Migrate();
                    Application.Run(new Form1(db));
                }
            }
            catch (Exception ex)    
            {
                MessageBox.Show($"An error occured: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
        }
    }
}