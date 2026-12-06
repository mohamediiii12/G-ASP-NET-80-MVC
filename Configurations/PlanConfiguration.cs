using G_ASP_NET_80_MVC.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace G_ASP_NET_80_MVC.Configurations
{
    public class PlanConfiguration : IEntityTypeConfiguration<Plan>
    {
        public void Configure(EntityTypeBuilder<Plan> builder)
        {
            builder.Property(x=>x.CreatedAt).
                HasDefaultValueSql("GETDATE()");
            builder.ToTable(x =>
            {
                x.HasCheckConstraint("Ck_PlanDurationDays", "[DurationDays] >= 1 AND [DurationDays] <= 365");
            });
        }
    }
}
