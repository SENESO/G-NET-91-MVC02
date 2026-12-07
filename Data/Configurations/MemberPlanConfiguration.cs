using GymManagement.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagement.Data.Configurations
{
    public class MemberPlanConfiguration : IEntityTypeConfiguration<MemberPlan>
    {
        public void Configure(EntityTypeBuilder<MemberPlan> builder)
        {
            builder.Property(mp => mp.StartDate)
                .HasDefaultValueSql("GETDATE()");

            builder.HasOne(mp => mp.Member)
                .WithMany(m => m.MemberPlans)
                .HasForeignKey(mp => mp.MemberId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(mp => mp.Plan)
                .WithMany(p => p.MemberPlans)
                .HasForeignKey(mp => mp.PlanId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
