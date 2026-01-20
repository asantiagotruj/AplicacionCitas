using AplicacionCitas.Backend.DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace AplicacionCitas.Backend.DAL.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Patient> Patients { get; set; }
        //Aplicamos el fluent Api

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Patient>(x =>
            {
                x.HasKey(p => p.Document);
                x.Property(p => p.Document).ValueGeneratedNever().IsRequired().HasMaxLength(10);
                x.Property(p => p.FullName).IsRequired().HasMaxLength(100);
                x.HasIndex(p => p.Email).IsUnique();
            });
        }
    }
}