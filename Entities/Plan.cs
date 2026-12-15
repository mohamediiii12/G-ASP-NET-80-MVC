using System.ComponentModel.DataAnnotations;

namespace G_ASP_NET_80_MVC.Entities
{
    public class Plan : BaseEntity
    {
        public string Name { get; set; } = default!;
        [Required(ErrorMessage = "Price is required")]
        [Range(0.1,20000, ErrorMessage = "Price must be between 0.1 and 20000")]
        public decimal Price { get; set; } = default!;
        [Required(ErrorMessage = "Description is required")]
        [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters")]
        public string Description { get; set; } = default!;
        [Required(ErrorMessage = "Duration in days is required")]
        [Range(1, 365, ErrorMessage = "Duration must be between 1 and 365 days")]
        public int DurationDays { get; set; } = default!;
        public bool IsActive { get; set; } = default!;

        #region relationships
        public ICollection<Membership> PlanSubscriptions { get; set; } = new HashSet<Membership>();
        #endregion
    }
}
