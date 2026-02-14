namespace FarmStar.Models
{
    public class Goverate
    {
        public int Id { get; set; } // property
        public string Name { get; set; }

        public ICollection<Region>? Regions { get; set; }
    }
}
