using Microsoft.EntityFrameworkCore;
using Clinic_App.Models;

namespace Clinic_App.Data
{
    public class ClinicDbContext : DbContext
    {
        public DbSet<Patient> Patients { get; set; } = null!;
        public DbSet<Visit> Visits { get; set; } = null!;

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite("Data Source=clinic.db");
        }
    }
}
