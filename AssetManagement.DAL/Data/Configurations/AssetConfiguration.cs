using AssetManagement.DAL.Models.AssetModule;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AssetManagement.DAL.Data.Configurations
{
    internal class AssetConfiguration: BaseEntityConfigurations<Asset>
    {
        public override void Configure(EntityTypeBuilder<Asset> builder)
        {
            base.Configure(builder);

            builder.Property(a => a.Name).IsRequired().HasMaxLength(100);
            builder.Property(a => a.Code).IsRequired().HasMaxLength(30);
            builder.Property(a => a.Category).HasMaxLength(50);
            builder.Property(a => a.PurchaseDate).HasColumnType("DATE");


            builder.HasIndex(a => a.Code)
                .IsUnique();

            builder.HasData(
                new Asset
                {
                    Id = 1,
                    Name = "Dell Laptop",
                    Code = "LAP-001",
                    Category = "IT Equipment",
                    Status = AssetStatus.Active,
                    PurchaseDate = new DateTime(2023, 3, 15),
                    LocationId = 1
                },
                new Asset
                {
                    Id = 2,
                    Name = "Forklift",
                    Code = "FRK-001",
                    Category = "Vehicles",
                    Status = AssetStatus.Active,
                    PurchaseDate = new DateTime(2022, 6, 1),
                    LocationId = 2
                },
                new Asset
                {
                    Id = 3,
                    Name = "Server Rack A",
                    Code = "SRV-001",
                    Category = "IT Equipment",
                    Status = AssetStatus.UnderMaintenance,
                    PurchaseDate = new DateTime(2021, 11, 20),
                    LocationId = 3
                },
                new Asset
                {
                    Id = 4,
                    Name = "Office Printer",
                    Code = "PRN-001",
                    Category = "Office Equipment",
                    Status = AssetStatus.Active,
                    PurchaseDate = new DateTime(2024, 1, 10),
                    LocationId = 1
                }
            );

        }
    }
}
