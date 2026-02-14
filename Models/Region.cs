namespace FarmStar.Models
{
    public class Region
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int GoverateId { get; set; }
        public Goverate? Goverate { get; set; } // Composition
    }
}
