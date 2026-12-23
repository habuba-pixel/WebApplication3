using System.Diagnostics;

namespace WebApplication3.ViewModels.MemberViewModels
{
    public class DeleteViewModel
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Membership { get; set; }
        public string PlanName { get; set; }
        public int Id { get; set; }
        public bool HasActiveMembership { get; set; }
    }
}
