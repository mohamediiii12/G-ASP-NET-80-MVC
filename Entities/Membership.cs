namespace G_ASP_NET_80_MVC.Entities
{
    public class Membership : BaseEntity
    {
        public DateTime StartDate { get; set; } = default!;
        public DateTime EndDate { get; set; } = default!;
        #region relationships
        public int MemberId { get; set; } = default!;
        public Member Member { get; set; } = default!;
        public int PlanId { get; set; } = default!;
        public Plan Plan { get; set; } = default!;
        #endregion
    
    }
}
