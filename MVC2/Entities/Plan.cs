namespace MVC2.Entities
{
    public class Plan:BaseEntity
    {
        public string Name { get; set; } = default!;
        public string Description { get; set; } = default!;

        public int Duration { get; set; }

        public decimal Price { get; set; }

        public bool IsActive { get; set; }

        public ICollection<MemberShip> PlanSubscriptions { get; set; } = default!;

    }
}
