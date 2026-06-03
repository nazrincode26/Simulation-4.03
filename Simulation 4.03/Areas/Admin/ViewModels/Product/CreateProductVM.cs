using System.ComponentModel.DataAnnotations;

namespace Simulation_4._03.Areas.Admin.ViewModels.Product
{
    public record CreateProductVM
    {
        [Required]
        [StringLength(19, ErrorMessage = "Ad daxil edin")]
        [MinLength(1, ErrorMessage = "Adi tam daxil edin")]
        public string Name { get; set; }
        public IFormFile ImageFile { get; set; }
        public string ImageUrl { get; set; }
        [Required]
        [StringLength(190, ErrorMessage = "Tesvir daxil edin")]
        [MinLength(1, ErrorMessage = "Tesvir tam daxil edin")]
        public string Description { get; set; }
        [Required]
        [StringLength(19, ErrorMessage = "Qiymet daxil edin")]
        [MinLength(1, ErrorMessage = "Qiymeti tam daxil edin")]
        public decimal Price { get; set; }
        public int CategoryId { get; set; }
    }
}
