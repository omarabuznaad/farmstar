namespace FarmStar.Models
{
    public class Booking
    {
        public int Id { get; set; }
        public int ItemId { get; set; }
        public int ServiceId { get; set; }
        public string? UserName { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Email { get; set; }
        public int TimesItemsId { get; set; }
        public double TotalPrice { get; set; }
        public double Tax { get; set; }

        public Item? Item { get; set; }
        public Service? Service { get; set; }
        public TimesItems? TimesItems { get; set; }
         
    }
}
