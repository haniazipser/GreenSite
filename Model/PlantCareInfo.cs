namespace GreenSite.Model
{
    public class PlantCareInfo
    {
        public int Id { get; set; }
        public int PlantId { get; set; }
        public LightRequirement LightRequirement { get; set; } 

     
        public WateringFrequency WateringFrequency { get; set; }

     
        public DifficultyLevel DifficultyLevel { get; set; } 
        public bool PetFriendly { get; set; }

        public string? SoilType { get; set; }

        public int? MinTemperature { get; set; } 
        public int? MaxTemperature { get; set; }

        public int? HeightCm { get; set; }
        public int? SpreadCm { get; set; }

        public GrowthRate GrowthRate { get; set; }

        public Plant Plant { get; set; } = null!;
    }

    public enum LightRequirement
    {
        FullSun,
        PartialShade,
        Shade
    }

    public enum WateringFrequency
    {
        Daily,
        TwoThreeTimesAWeek,
        Weekly,
        BiWeekly
    }

    public enum DifficultyLevel
    {
        Easy,
        Moderate,
        Difficult
    }

    public enum GrowthRate
    {
        Slow,
        Moderate,
        Fast
    }
}
