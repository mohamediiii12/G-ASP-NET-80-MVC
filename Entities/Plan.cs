namespace G_ASP_NET_80_MVC.Entities
{
    public class Plan : BaseEntity
    {
        public string Name { get; set; } = default!;
        public decimal Price { get; set; } = default!;
        public string Description { get; set; } = default!;
        public int DurationDays { get; set; } = default!;
        public bool IsActive { get; set; } = default!;

        #region relationships
        public ICollection<Membership> PlanSubscriptions { get; set; } = new HashSet<Membership>();
        #endregion
    }
}
