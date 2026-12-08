namespace GymMangement.Models
{
    public class Address : BaseEntity<int>
    {
        public int Building { get; set; }
        public string Street { get; set; }
        public string City { get; set; }

        public override string ToString()
        {
            return $"{Building} {Street}, {City}";
        }
    }
}