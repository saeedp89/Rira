using EmployeeManagement.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EmployeeManagement.Infrastructure.Configurations;

public class EmployeeConfiguration : IEntityTypeConfiguration<Domain.Entities.Employee>
{
    public void Configure(EntityTypeBuilder<Domain.Entities.Employee> builder)
    {
        builder.ToTable("Employees");
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id)
            .ValueGeneratedOnAdd();
        builder.Property(e => e.FirstName)
            .IsRequired()
            .HasMaxLength(128);
        builder.Property(e => e.LastName)
            .IsRequired()
            .HasMaxLength(128);
        builder.Property(e => e.NationalCode)
            .IsRequired()
            .HasMaxLength(64);
        builder.Property(e => e.Birthday)
            .IsRequired();
    }
}

public class DesignTimeFactory : IDesignTimeDbContextFactory<EmployeeDbContext>
{
    public EmployeeDbContext CreateDbContext(string[] args)
    {
        var builder = new DbContextOptionsBuilder<EmployeeDbContext>();
        builder.UseSqlite("Data Source=employees.db");
        return new EmployeeDbContext(builder.Options);
    }
}