using Microsoft.EntityFrameworkCore;
using MicroserviceVacancy.Models;

namespace MicroserviceVacancy.Data;

public class VacancyDbContext : DbContext
{
    public VacancyDbContext(DbContextOptions<VacancyDbContext> options) : base(options)
    {
    }

    public DbSet<Vacancy> Vacancies { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Vacancy>(entity =>
        {
            entity.ToTable("Vacancies");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id)
                .HasColumnName("Id")
                .HasColumnType("BIGINT")
                .ValueGeneratedOnAdd();

            entity.Property(e => e.Position)
                .HasColumnName("Position")
                .HasColumnType("VARCHAR(255)")
                .IsRequired();

            entity.Property(e => e.CompanyName)
                .HasColumnName("CompanyName")
                .HasColumnType("VARCHAR(255)")
                .IsRequired();

            entity.Property(e => e.Salary)
                .HasColumnName("Salary")
                .HasColumnType("DECIMAL(10,2)");

            entity.Property(e => e.Requirements)
                .HasColumnName("Requirements")
                .HasColumnType("TEXT");

            entity.Property(e => e.EmployerId)
                .HasColumnName("EmployerId")
                .HasColumnType("BIGINT")
                .IsRequired();
        });
    }
}

