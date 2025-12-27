namespace GreenSite.Model
{
    public class UserPlant
    {
        public string UserId { get; set; }

        public int PlantId { get; set; }
        public Plant Plant { get; set; }

        public DateTime PlantedAt { get; set; }
        public int Quantity { get; set; }

        public DateTime? FirstWateringDate { get; set; }
        public int? WateringIntervalDays { get; set; }

        public DateTime? LastWateredAt { get; set; }
    }
}
