namespace MVC_Session_02.Entities
{
    public class Plan
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public string Description { get; set; }
        public int DurationDays { get; set; }
        public bool IsActive { get; set; }

        public List<MemberShip> MemberShips { get; set; }
    }
}
