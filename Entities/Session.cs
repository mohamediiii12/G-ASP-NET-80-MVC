namespace G_ASP_NET_80_MVC.Entities
{
    public class Session : BaseEntity
    {
        public string Name { get; set; } = default!;
        public int Capacity { get; set; } = default!;
        public DateTime StartTime { get; set; } = default!;
        public DateTime EndTime { get; set; } = default!;

        #region relationships
        public int trainerId { get; set; } = default!;
        public Trainer Trainer { get; set; } = default!;
        #endregion

    }
}
