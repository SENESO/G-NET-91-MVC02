using GymManagement.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagement.Data.Configurations
{
    public class MemberConfiguration : IEntityTypeConfiguration<Member>
    {
        public void Configure(EntityTypeBuilder<Member> builder)
        {
            builder.Property(m => m.Name)
                .HasColumnType("varchar")
                .HasMaxLength(50)
                .IsRequired();

            builder.Property(m => m.Email)
                .HasColumnType("varchar")
                .HasMaxLength(100)
                .IsRequired();

            builder.HasIndex(m => m.Email)
                .IsUnique();

            builder.Property(m => m.Phone)
                .HasColumnType("varchar")
                .HasMaxLength(11)
                .IsRequired();

            builder.HasIndex(m => m.Phone)
                .IsUnique();

            builder.Property(m => m.JoinDate)
                .HasDefaultValueSql("GETDATE()");

            builder.OwnsOne(m => m.Address, address =>
            {
                address.Property(a => a.Street)
                    .HasColumnType("varchar")
                    .HasMaxLength(100);

                address.Property(a => a.City)
                    .HasColumnType("varchar")
                    .HasMaxLength(50);
            });

            builder.ToTable(t =>
            {
                t.HasCheckConstraint("CK_Member_Email_Format", "[Email] LIKE '%@%.%'");
                t.HasCheckConstraint("CK_Member_Phone_Egyptian", "LEN([Phone]) = 11 AND LEFT([Phone], 3) IN ('010', '011', '012', '015')");
            });
        }
    }
}
