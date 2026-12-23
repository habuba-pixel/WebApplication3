using System.ComponentModel.DataAnnotations;

namespace WebApplication3.Entities
{
    public class Plan : BaseEntity
    {
        public string Name { get; set; } = default!;
        
        public decimal Price { get; set; }
        
        public string Description { get; set; } = default!;
       
        public int DurationDays  { get; set; }
        public bool IsActive  { get; set; }
        public ICollection<Membership> PlanSubscriptions { get; set; }
        = new HashSet<Membership>();
    }
}
