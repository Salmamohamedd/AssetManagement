using AssetManagement.DAL.Models.WorkOrderModule;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AssetManagement.DAL.Data.Configurations
{
    internal class WorkOrderConfiguration: BaseEntityConfigurations<WorkOrder>
    {
        public override void Configure(EntityTypeBuilder<WorkOrder> builder)
        {
            base.Configure(builder);
            builder.Property(w => w.Title).IsRequired().HasMaxLength(150);
            builder.Property(w => w.Description).HasMaxLength(1000);
            builder.Property(w => w.Priority).IsRequired();
            builder.Property(w => w.Status).IsRequired();

            builder.HasOne(w => w.Asset)
            .WithMany(a => a.WorkOrders)
            .HasForeignKey(w => w.AssetId)
            .OnDelete(DeleteBehavior.Restrict);
        }
    
    }
}
