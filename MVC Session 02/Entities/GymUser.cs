using MVC_Session_02.Entities.Enums;

namespace MVC_Session_02.Entities
{
    public class GymUser
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public int Phone { get; set; }
        public Address Address { get; set; }
        public DateTime DOB { get; set; }
        public Gender Gender { get; set; }
    }
}
