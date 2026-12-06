namespace G_ASP_NET_80_MVC.Entities
{
    public class Member : GymUser
    {
        public string? Photo { get; set; }

        #region relationships
        public ICollection<Membership> MemberSubscriptions { get; set; } = new HashSet<Membership>();
        #endregion
    }
}
