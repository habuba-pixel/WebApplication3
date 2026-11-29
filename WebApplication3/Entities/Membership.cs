using Microsoft.EntityFrameworkCore;

namespace WebApplication3.Entities
{
    public class Membership : BaseEntity
    {
        
        public int MemberId { get; set; }
        public int PlanId { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public Plan Plan { get; set; } = default!;
        public Memeber Member { get; set; } = default!;
        
    }
}
