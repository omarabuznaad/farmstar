namespace FarmStar.Models
{
    public class Time
    {
        public int Id { get; set; }
        public TimeOnly From { get; set; } = new TimeOnly();
        public TimeOnly To { get; set; } = new TimeOnly();

        public ICollection<TimesItems>? TimesItems { get; set; }
    }
}
