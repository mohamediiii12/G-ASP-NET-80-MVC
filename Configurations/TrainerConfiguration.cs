using G_ASP_NET_80_MVC.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace G_ASP_NET_80_MVC.Configurations
{
    public class TrainerConfiguration: GymUserConfiguration<Trainer>, IEntityTypeConfiguration<Trainer>
    {
        public new void Configure(EntityTypeBuilder<Trainer> builder)
        {
            base.Configure(builder);
            builder.Property(x => x.HireDate)
                .HasDefaultValueSql("GETDATE()");
            builder.Property(x=>x.CreatedAt)
                .HasDefaultValueSql("GETDATE()");
        }
    }
}
