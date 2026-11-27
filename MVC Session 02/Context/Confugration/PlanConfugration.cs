using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MVC_Session_02.Entities;

namespace MVC_Session_02.Context.Confugration
{
    public class PlanConfugration : IEntityTypeConfiguration<Plan>
    {
        public void Configure(EntityTypeBuilder<Plan> builder)
        {
            builder.ToTable(X =>
            {

                X.HasCheckConstraint("CK_DurationDays", "DurationDays Between 1 and 365");


            });

        }
    }
}
