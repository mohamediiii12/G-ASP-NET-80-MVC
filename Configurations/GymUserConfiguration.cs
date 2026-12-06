using G_ASP_NET_80_MVC.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


namespace G_ASP_NET_80_MVC.Configurations
{
    public class GymUserConfiguration<T> : IEntityTypeConfiguration<T> where T : GymUser
    {
        public void Configure(EntityTypeBuilder<T> builder)
        {
        
            builder.Property(x => x.Name)
                .HasColumnType("varchar")
                .HasMaxLength(50)
                .IsRequired();

            builder.Property(x => x.Email)
                .HasColumnType("varchar")
                .HasMaxLength(100)
                .IsRequired()
                .IsUnicode();

            builder.Property(x => x.PhoneNumber)
                .HasColumnType("varchar")
                .HasMaxLength(11)
                .IsRequired()
                .IsUnicode();

            builder.ComplexProperty(x => x.Address);

            builder.ToTable(x =>
            {
                x.HasCheckConstraint("Ck_Email", "[Email] LIKE '%@%.%'");
                x.HasCheckConstraint("Ck_PhoneNumber", "[PhoneNumber] LIKE '01[0125]%' AND LEN(PhoneNumber) = 11");
            });
        }
    }
}
