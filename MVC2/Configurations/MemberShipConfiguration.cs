using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MVC2.Entities;

namespace MVC2.Configurations
{
    public class MemberShipConfiguration : IEntityTypeConfiguration<MemberShip>
    {
        public void Configure(EntityTypeBuilder<MemberShip> builder)
        {
            builder.HasKey(x => x.Id);

            builder.Property(x=> x.CreatedAt).HasDefaultValueSql("GETDATE()");

            builder.HasOne(x => x.Plan).
                WithMany(x => x.PlanSubscriptions).
                HasForeignKey(x => x.PlanId).
                OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(m => m.Member).
                WithMany(m => m.MemberSubscriptions).
                HasForeignKey(m => m.MemberId).
                OnDelete(DeleteBehavior.Restrict);
        }
    }
}
