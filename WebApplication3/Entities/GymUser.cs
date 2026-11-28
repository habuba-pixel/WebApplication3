using WebApplication3.Entities.Enums;

namespace WebApplication3.Entities
{
    public abstract class GymUser : BaseEntity
    {
        public DateOnly DOB { get; set; }
        public string Name { get; set; }=default!;
        public string Email { get; set; } = default!;
        public Address Address { get; set; } = default!;
        public string Phone { get; set; } = default!;
        public Gender Gender { get; set; }
        
    }                                   
}
