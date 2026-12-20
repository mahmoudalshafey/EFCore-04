using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using EFCore_04.Models;

namespace EFCore_04.Configurations;

public class BranchConfiguration : IEntityTypeConfiguration<Branch>
{
    public void Configure(EntityTypeBuilder<Branch> builder)
    {
        builder.HasKey(b => b.Code);

        builder.Property(b => b.Code)
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(b => b.Name)
            .HasMaxLength(120)
            .IsRequired();

        builder.Property(b => b.Address)
            .HasMaxLength(250)
            .IsRequired();

        builder.Property(b => b.PhoneNumber)
            .HasMaxLength(25)
            .IsRequired();

        builder.HasOne(b => b.Manager)
            .WithOne(m => m.Branch)
            .HasForeignKey<Branch>(b => b.ManagerId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasData(
            new Branch
            {
                Code = "CAI-01",
                Name = "Cairo Main Branch",
                Address = "10 Tahrir Square, Cairo",
                PhoneNumber = "0227940001",
                ManagerId = 1
            },
            new Branch
            {
                Code = "ALX-01",
                Name = "Alexandria Branch",
                Address = "45 Corniche Road, Alexandria",
                PhoneNumber = "035820002",
                ManagerId = 2
            }
        );
    }
}