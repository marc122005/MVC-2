namespace GymMangement.ViewModel
{
    public class PlanViewModel
    {
        public int id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public int DurationDays { get; set; }
        public string Description { get; set; }
        public  bool IsActive  { get; set; }
    }
}
