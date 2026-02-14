namespace FarmStar.Models
{
    public class Service
    {
        public int Id { get; set; }
        public string Name { get; set; }  // Bofieh
        public string Description { get; set; } 
        public double Price { get; set; } // 15 jod 

        public int ItemId { get; set; } // FK
        public Item? Item { get; set; }
    }
}
