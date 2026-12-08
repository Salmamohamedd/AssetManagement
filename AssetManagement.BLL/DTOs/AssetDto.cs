using AssetManagement.DAL.Models.AssetModule;
using System.ComponentModel.DataAnnotations;

namespace AssetManagement.BLL.DTOs
{
    public class AssetDto
    {
        public int Id { get; set; }
        [Required, StringLength(100)]
        public string Name { get; set; } = string.Empty;
        [Required, StringLength(30)]
        public string Code { get; set; } = string.Empty;
        [Required, StringLength(50)]
        public string? Category { get; set; }
        public AssetStatus Status { get; set; } = AssetStatus.Active;
        [Display(Name = "Purchase Date")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime PurchaseDate { get; set; } = DateTime.Now;
        [Display(Name = "Location")]
        [Range(1, int.MaxValue, ErrorMessage = "Please select a location.")]
        public int LocationId { get; set; }
        public string? LocationName { get; set; }
    }
}
