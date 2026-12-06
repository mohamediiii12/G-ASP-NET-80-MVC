using G_ASP_NET_80_MVC.Entities.Enums;

namespace G_ASP_NET_80_MVC.Entities
{
    public class Trainer : GymUser
    {
        public DateTime HireDate { get; set; } = default!;
        public Specialities Speciality { get; set; } = default!;

        #region relationships
        public ICollection<Session> TrainerSessions { get; set; } = new HashSet<Session>();
        #endregion
    }
}
