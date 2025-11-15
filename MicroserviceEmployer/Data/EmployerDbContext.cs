using Microsoft.EntityFrameworkCore;
using MicroserviceEmployer.Models;

namespace MicroserviceEmployer.Data;

public class EmployerDbContext : DbContext
{
    public EmployerDbContext(DbContextOptions<EmployerDbContext> options) : base(options)
    {
    }

    public DbSet<Employer> Employers { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Employer>(entity =>
        {
            entity.ToTable("Employers");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id)
                .HasColumnName("Id")
                .HasColumnType("BIGINT")
                .ValueGeneratedOnAdd();

            entity.Property(e => e.CompanyName)
                .HasColumnName("CompanyName")
                .HasColumnType("VARCHAR(255)")
                .IsRequired();

            entity.Property(e => e.ContactPerson)
                .HasColumnName("ContactPerson")
                .HasColumnType("VARCHAR(255)")
                .IsRequired();

            entity.Property(e => e.Phone)
                .HasColumnName("Phone")
                .HasColumnType("VARCHAR(50)");

            entity.Property(e => e.Email)
                .HasColumnName("Email")
                .HasColumnType("VARCHAR(255)");
        });
    }
}

