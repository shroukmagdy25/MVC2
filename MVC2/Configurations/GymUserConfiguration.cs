using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MVC2.Entities;

namespace MVC2.Configurations
{
    public class GymUserConfiguration<T> : IEntityTypeConfiguration<T> where T : GymUser
    {
        public void Configure(EntityTypeBuilder<T> builder)
        {
            builder.Property(x => x.Name).HasColumnType("varchar").HasMaxLength(50);
            builder.Property(x => x.Phone).HasColumnType("varchar").HasMaxLength(11);
            builder.HasIndex(x => x.Email).IsUnique();
            builder.HasIndex(x => x.Phone).IsUnique();
            builder.ComplexProperty(x => x.Address);
            builder.ToTable(x =>
            {
                x.HasCheckConstraint("GymUserEmailConstraint", "Email LIKE '_%@_%.C%'");
                x.HasCheckConstraint("GymUserPhoneConstraint", "LEN(PHONE)=11 " +
                    "AND (PHONE LIKE '010%' OR PHONE LIKE '011%' OR PHONE LIKE'012%' OR PHONE LIKE '015%'");

            });
           
        }
    }
}
