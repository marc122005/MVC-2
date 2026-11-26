namespace GymMangement.Models
{
    public class Session : BaseEntity<int>
    {
        public string Description { get; set; }
        public int Capacity { get; set; }

        public int TrainerId { get; set; } // FK
        public Trainer Trainer { get; set; }
    }
}
