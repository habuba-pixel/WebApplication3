using System.ComponentModel.DataAnnotations;
using WebApplication3.Entities;

namespace WebApplication3.ViewModels.PlanViewModels
{
    public class PlanViewModel 
    {
        public int Id { get; set; }
        public string Name { get; set; } = default!;
        [Required(ErrorMessage = "Price is requird")]
        [Range(0.1, 100000, ErrorMessage = "Price must be Greater than zero")]
        public decimal Price { get; set; }
        [Required(ErrorMessage = "Description is Required")]
        [StringLength(200, MinimumLength = 5, ErrorMessage = "Description must be between 5 and 200")]
        public string Description { get; set; } = default!;
        [Required(ErrorMessage = "DurationDays Days is Required")]
        [Range(1, 365, ErrorMessage = "Must be Between 1 and 365")]
        public int DurationDays { get; set; }
        public bool IsActive { get; set; }
        
    }
}
