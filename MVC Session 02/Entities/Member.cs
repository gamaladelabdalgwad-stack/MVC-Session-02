using MVC_Session_02.Entities.Enums;

namespace MVC_Session_02.Entities
{
    public class Member:GymUser
    {  
        public string? Photo {get; set; }
        public DateTime DOB { get; set; }

        public List<MemberShip> MemberShips  { get; set; }


    }
}
