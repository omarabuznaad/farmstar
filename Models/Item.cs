namespace FarmStar.Models
{
    public class Item // Hall, Farm, Hotel // Verona Hall
    {
        public int Id { get; set; }
        public int GoverateId { get; set; } // FK
        public int RegionId { get; set; } // 
        public string Name { get; set; }
        public string Category { get; set; } // Farm, Hall, Hotel
        public string Location { get; set; }
        public string Capacity { get; set; }
        public string PhoneNumber { get; set; }
        
        public Goverate? Goverate { get; set; }
        public Region? Region { get; set; }
        public ICollection<Service>? Services { get; set; }

        public ICollection<TimesItems>? TimesItems { get; set; }
    }
}
