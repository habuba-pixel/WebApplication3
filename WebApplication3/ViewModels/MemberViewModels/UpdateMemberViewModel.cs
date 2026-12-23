using System.ComponentModel.DataAnnotations;
using System.Security.Principal;
using WebApplication3.Entities;

namespace WebApplication3.ViewModels.MemberViewModels
{
    public class UpdateMemberViewModel
    {
        public int Id { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string City { get; set; }
        public string Street { get; set; }
        public int BuildingNumber { get; set; }
        public string? Name { get; set; }

    }
}
