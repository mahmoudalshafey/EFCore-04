using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using EFCore_04.Models;

namespace EFCore_04.Configurations;

public class CustomerConfiguration : IEntityTypeConfiguration<Customer>
{
    public void Configure(EntityTypeBuilder<Customer> builder)
    {
        builder.HasKey(c => c.Id);

        builder.Property(c => c.FullName)
            .HasMaxLength(120)
            .IsRequired();

        builder.Property(c => c.NationalId)
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(c => c.Email)
            .HasMaxLength(150)
            .IsRequired();

        builder.Property(c => c.PhoneNumber)
            .HasMaxLength(25)
            .IsRequired();

        builder.Property(c => c.Address)
            .HasMaxLength(250)
            .IsRequired();

        builder.Property(c => c.CustomerType)
            .HasConversion<string>()
            .HasMaxLength(20)
            .IsRequired();

        builder.HasIndex(c => c.NationalId)
            .IsUnique();
    }
}