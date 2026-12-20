using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using EFCore_04.Models;

namespace EFCore_04.Configurations;

public class ManagerConfiguration : IEntityTypeConfiguration<Manager>
{
    public void Configure(EntityTypeBuilder<Manager> builder)
    {
        builder.HasKey(m => m.Id);

        builder.Property(m => m.FullName)
            .HasMaxLength(120)
            .IsRequired();

        builder.Property(m => m.Email)
            .HasMaxLength(150)
            .IsRequired();

        builder.Property(m => m.PhoneNumber)
            .HasMaxLength(25)
            .IsRequired();

        builder.HasIndex(m => m.Email)
            .IsUnique();

        builder.HasData(
            new Manager
            {
                Id = 1,
                FullName = "Karim Hassan",
                Email = "karim.hassan@nationalbank.eg",
                PhoneNumber = "01001112233",
                HireDate = new DateTime(2019, 3, 15)
            },
            new Manager
            {
                Id = 2,
                FullName = "Salma Ibrahim",
                Email = "salma.ibrahim@nationalbank.eg",
                PhoneNumber = "01004445566",
                HireDate = new DateTime(2021, 7, 1)
            }
        );
    }
}