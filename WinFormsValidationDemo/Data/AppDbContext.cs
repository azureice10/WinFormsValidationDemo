using Microsoft.EntityFrameworkCore;
using WinFormsValidationDemo.Config;
using WinFormsValidationDemo.Model;

namespace WinFormsValidationDemo.Data
{
    internal class AppDbContext: DbContext
    {
        public DbSet<User> Users { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder
optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseMySql(
                    AppConfig.ConnectionString,
                    ServerVersion.AutoDetect(AppConfig.ConnectionString));
            }
        }
    }
}
