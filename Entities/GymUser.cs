using G_ASP_NET_80_MVC.Entities.Enums;

namespace G_ASP_NET_80_MVC.Entities
{
    public class GymUser : BaseEntity
    {
        public string Name { get; set; } = default!;
        public string Email { get; set; } = default!;
        public string PhoneNumber { get; set; } = default!;
        public Address Address { get; set; } = default!;
        public Gender Gender { get; set; } = default!;
        public DateTime DOB { get; set; } = default!;
    }
}
