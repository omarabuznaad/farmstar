namespace FarmStar.Models
{
    public class TimesItems
    {
        public int Id { get; set; }
        public int ItemId { get; set; }
        public int TimeId { get; set; }
        public double Price { get; set; }

        public Item? Item { get; set; }
        public Time? Time { get; set; }
    }
}
