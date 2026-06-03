using System.ComponentModel.DataAnnotations;

namespace Simulation_4._03.Areas.Admin.ViewModels.Category
{
    public record CreateCategoryVM
    {
        [Required]
        [StringLength(19, ErrorMessage = "Ad daxil edin")]
        [MinLength(1, ErrorMessage = "Adi tam daxil edin")]
        public string Name { get; set; }
    }
}
