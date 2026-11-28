using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MVC2.Entities;

namespace MVC2.Configurations
{
    public class SessionConfiguration : IEntityTypeConfiguration<Session>
    {
        public void Configure(EntityTypeBuilder<Session> builder)
        {
            builder.Property(x => x.CreatedAt).HasDefaultValueSql("GetDate()");
            builder.ToTable(T =>
            {
                T.HasCheckConstraint("SessionCapacityConstraint", "Capacity between 1 and 25 ");
                T.HasCheckConstraint("EndDateConstraint", "EndDate > StartDate ");
            });

            builder.HasOne(x => x.Trainer)
                .WithMany(x => x.Session).
                OnDelete(DeleteBehavior.Restrict);
        }
    }
}
