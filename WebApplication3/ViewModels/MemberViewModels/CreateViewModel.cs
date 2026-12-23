using System.ComponentModel.DataAnnotations;
using WebApplication3.Entities;
using WebApplication3.Entities.Enums;

namespace WebApplication3.ViewModels.MemberViewModels
{
    public class CreateViewModel
    {
        [Required(ErrorMessage ="Name is Required")]
        public string FullName { get; set; }
        [Required(ErrorMessage = "Email is Required")]
        public string Email { get; set; }
        [Required(ErrorMessage = "Phone is Required")]
        [RegularExpression(@"^01[0125][0-9]{8}$",
    ErrorMessage = "Phone must be a valid 11-digit Egyptian mobile number")]
        public string Phone { get; set; }
        public Gender Gender  { get; set; }
        public string City { get; set; }
        public string Street { get; set; }
        public int BuildingNumber { get; set; }
        public DateOnly DOB { get; set; }

    }
}
