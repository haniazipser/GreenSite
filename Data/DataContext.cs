namespace GreenSite.Data
{
    public class DataContext : DbContext
    {


        public DataContext(DbContextOptions<DataContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<UserPlant>()
                .HasKey(uf => new { uf.UserId, uf.PlantId });

           
            modelBuilder.Entity<UserPlant>()
                .HasOne(up => up.Plant)
                .WithMany(p => p.UserFavorites)
                .HasForeignKey(up => up.PlantId);

            modelBuilder.Entity<UserPlant>().HasData(
                new UserPlant
                {
                    UserId ="94ddb296-a2ba-481b-8a6a-aaf0d3110427",
                    PlantId = 1,
                    PlantedAt = new DateTime(2025, 3, 10),
                    FirstWateringDate = new DateTime(2025, 3, 12),
                    LastWateredAt = new DateTime(2025, 3, 12),

                    WateringIntervalDays = 7
                }

            );

            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 3, Name = "Succulents & Cacti", Url = "succulents_cacti"},
                new Category { Id = 6, Name = "Tropical Plants", Url = "tropical_plants" },
                new Category { Id = 7, Name = "Low Light Plants", Url = "low_light_plants"},
                new Category { Id = 8, Name = "Flowering Plants", Url = "flowering_plants"}
            );

            modelBuilder.Entity<PlantCareInfo>()
                .Property(e => e.LightRequirement)
                .HasConversion(
                    v => v.ToString(), // zapis do bazy jako string
                    v => (LightRequirement)Enum.Parse(typeof(LightRequirement), v)); // odczyt z bazy

            modelBuilder.Entity<PlantCareInfo>()
                .Property(e => e.WateringFrequency)
                .HasConversion(
                    v => v.ToString(),
                    v => (WateringFrequency)Enum.Parse(typeof(WateringFrequency), v));

            modelBuilder.Entity<PlantCareInfo>()
                .Property(e => e.DifficultyLevel)
                .HasConversion(
                    v => v.ToString(),
                    v => (DifficultyLevel)Enum.Parse(typeof(DifficultyLevel), v));

            modelBuilder.Entity<PlantCareInfo>()
                .Property(e => e.GrowthRate)
                .HasConversion(
                    v => v.ToString(),
                    v => (GrowthRate)Enum.Parse(typeof(GrowthRate), v));

            modelBuilder.Entity<PlantCareInfo>().HasData(
                new PlantCareInfo
                {
                    Id = 1,
                    PlantId = 1, 
                    LightRequirement = LightRequirement.PartialShade,
                    WateringFrequency = WateringFrequency.Weekly,
                    DifficultyLevel = DifficultyLevel.Easy,
                    PetFriendly = false,
                    SoilType = "Well-draining",
                    MinTemperature = 18,
                    MaxTemperature = 30,
                    HeightCm = 200,
                    SpreadCm = 100,
                    GrowthRate = GrowthRate.Fast
                },
                new PlantCareInfo
                {
                    Id = 2,
                    PlantId = 2, 
                    LightRequirement = LightRequirement.FullSun,
                    WateringFrequency = WateringFrequency.Weekly,
                    DifficultyLevel = DifficultyLevel.Moderate,
                    PetFriendly = false,
                    SoilType = "Well-draining",
                    MinTemperature = 16,
                    MaxTemperature = 29,
                    HeightCm = 300,
                    SpreadCm = 120,
                    GrowthRate = GrowthRate.Moderate
                },
                new PlantCareInfo
                {
                    Id = 3,
                    PlantId = 3,
                    LightRequirement = LightRequirement.Shade,
                    WateringFrequency = WateringFrequency.BiWeekly,
                    DifficultyLevel = DifficultyLevel.Easy,
                    PetFriendly = false,
                    SoilType = "Sandy",
                    MinTemperature = 15,
                    MaxTemperature = 30,
                    HeightCm = 120,
                    SpreadCm = 60,
                    GrowthRate = GrowthRate.Slow
                },
                new PlantCareInfo
                {
                    Id = 4,
                    PlantId = 4, 
                    LightRequirement = LightRequirement.PartialShade,
                    WateringFrequency = WateringFrequency.TwoThreeTimesAWeek,
                    DifficultyLevel = DifficultyLevel.Moderate,
                    PetFriendly = false,
                    SoilType = "Moist",
                    MinTemperature = 18,
                    MaxTemperature = 27,
                    HeightCm = 90,
                    SpreadCm = 60,
                    GrowthRate = GrowthRate.Moderate
                },
                new PlantCareInfo
                {
                    Id = 5,
                    PlantId = 5, 
                    LightRequirement = LightRequirement.FullSun,
                    WateringFrequency = WateringFrequency.BiWeekly,
                    DifficultyLevel = DifficultyLevel.Easy,
                    PetFriendly = true,
                    SoilType = "Sandy",
                    MinTemperature = 10,
                    MaxTemperature = 35,
                    HeightCm = 60,
                    SpreadCm = 50,
                    GrowthRate = GrowthRate.Slow
                },
                new PlantCareInfo
                {
                    Id = 6,
                    PlantId = 6,
                    LightRequirement = LightRequirement.PartialShade,
                    WateringFrequency = WateringFrequency.TwoThreeTimesAWeek,
                    DifficultyLevel = DifficultyLevel.Difficult,
                    PetFriendly = true,
                    SoilType = "Moist",
                    MinTemperature = 18,
                    MaxTemperature = 26,
                    HeightCm = 90,
                    SpreadCm = 80,
                    GrowthRate = GrowthRate.Moderate
                }
            );

            modelBuilder.Entity<Plant>().HasData(
            new Plant
            {
                Id = 1,
                Name = "Monstera Deliciosa",
                ShortDescription = "Popular tropical houseplant with large split leaves.",
                LongDescription = "Monstera Deliciosa is an easy-to-care-for indoor plant known for its large, glossy leaves with natural holes.",
                Price = 89.99m,
                StockQuantity = 15,
                CategoryId = 6,
                ImageUrl = "https://florastore.com/cdn/shop/files/3512101_Atmosphere_04_SQ_MJ.jpg?v=1764599758&width=1800"
            },
            new Plant
            {
                Id = 2,
                Name = "Fiddle Leaf Fig",
                ShortDescription = "Elegant plant with large violin-shaped leaves.",
                LongDescription = "The Fiddle Leaf Fig is a stylish indoor tree that thrives in bright, indirect light.",
                Price = 129.99m,
                StockQuantity = 8,
                CategoryId = 6,
                ImageUrl = "https://cdn.shopify.com/s/files/1/0062/8532/8445/products/Bambino_FIddleLeafFIg_3_BB.jpg?v=1641843293"
            },
            new Plant
            {
                Id = 3,
                Name = "Snake Plant",
                ShortDescription = "Low-maintenance plant with upright leaves.",
                LongDescription = "Snake Plant is extremely hardy and perfect for beginners. It also improves indoor air quality.",
                Price = 49.99m,
                StockQuantity = 25,
                CategoryId = 7,
                ImageUrl = "https://www.thespruce.com/thmb/hPevMR96qmcbz7c1bPuPlM6FpUY=/750x0/filters:no_upscale():max_bytes(150000):strip_icc()/snake-plant-care-overview-1902772-04-d3990a1d0e1d4202a824e929abb12fc1-349b52d646f04f31962707a703b94298.jpeg"
            },
            new Plant
            {
                Id = 4,
                Name = "Peace Lily",
                ShortDescription = "Flowering plant with glossy leaves and white blooms.",
                LongDescription = "Peace Lily prefers low to medium light and signals when it needs water.",
                Price = 59.99m,
                StockQuantity = 12,
                CategoryId = 8,
                ImageUrl = "https://www.mydomaine.com/thmb/HsVfCOnAL26U_k3JHLKFZEt_jWg=/750x0/filters:no_upscale():max_bytes(150000):strip_icc()/1566417254329_20190821-1566417255317-b9314f1d9f7a4668a466c5ffb1913a8f.jpg"
            },
            new Plant
            {
                Id = 5,
                Name = "Aloe Vera",
                ShortDescription = "Succulent plant with medicinal properties.",
                LongDescription = "Aloe Vera is a sun-loving succulent known for its healing gel inside the leaves.",
                Price = 29.99m,
                StockQuantity = 30,
                CategoryId = 3,
                ImageUrl = "https://zielony-parapet.pl/4101-thickbox_default/aloe-vera-aloes-leczniczy.jpg"
            },
            new Plant
            {
                Id = 6,
                Name = "Calathea Orbifolia",
                ShortDescription = "Decorative plant with round striped leaves.",
                LongDescription = "Calathea Orbifolia is loved for its beautiful foliage and prefers high humidity.",
                Price = 79.99m,
                StockQuantity = 10,
                CategoryId = 7,
                ImageUrl = "https://www.jungleboogie.pl/wp-content/uploads/2023/04/calathea-orbifolia_21x55-0-1536x2048-1-990x1320.jpeg"
            }
            );
            modelBuilder.Entity<Order>().HasData(
                 new Order
                 {
                     Id = 1,
                     UserId = "94ddb296-a2ba-481b-8a6a-aaf0d3110427",
                     CreatedAt = new DateTime(2024, 1, 1),
                     Status = OrderStatus.COMPLETED,
                     TotalPrice = 100
                 }
             );

            modelBuilder.Entity<OrderItem>().HasData(
                new OrderItem
                {
                    Id = 1,
                    OrderId = 1,         
                    PlantId = 1,
                    PlantName = "Monstera Deliciosa",
                    Price = 50,
                    Quantity = 2
                }
            );

        }


        public DbSet<Plant> Plants { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<PlantCareInfo> CareInfos { get; set; }
        public DbSet<UserPlant> UsersPlants { get; set; }
        public DbSet<Order> Orders { get; set; }
    }
}
