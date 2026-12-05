using AssetManagement.DAL.Models.LocationModule;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AssetManagement.DAL.Data.Configurations
{
    internal class LocationConfiguration: BaseEntityConfigurations<Location>
    {
        public override void Configure(EntityTypeBuilder<Location> builder)
        {
            base.Configure(builder);

            builder.Property(D => D.Name).IsRequired().HasMaxLength(100);
            builder.Property(D => D.Description).HasMaxLength(250);

            builder.HasMany(D => D.Assets)
                .WithOne(A => A.Location)
                .HasForeignKey(A => A.LocationId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasData(
            new Location { Id = 1, Name = "Main Office", Description = "Head office building" },
            new Location { Id = 2, Name = "Warehouse", Description = "Storage and logistics" },
            new Location { Id = 3, Name = "Data Center", Description = "Servers and network equipment" }
        );


        }
    }
}
