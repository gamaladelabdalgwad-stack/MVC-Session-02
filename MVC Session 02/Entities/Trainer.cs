using MVC_Session_02.Entities.Enums;

namespace MVC_Session_02.Entities
{
    public class Trainer:GymUser
    {
        public DateTime  HireDate{ get; set; }
        public Speciality Speciality { get; set; }

        public List<Session> Sessions { get; set; }
    }
}
