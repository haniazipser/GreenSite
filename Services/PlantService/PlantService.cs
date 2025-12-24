
using GreenSite.Data;
using Microsoft.EntityFrameworkCore;
using System;

namespace GreenSite.Services.PlantService
{
    public class PlantService : IPlantService
    {

        private readonly IDbContextFactory<DataContext> _factory;


        public PlantService(IDbContextFactory<DataContext> factory)
        {
            _factory = factory;
        }
        public async Task<ServiceResponse<List<Plant>>> GetPlants(string? categoryUrl = null)
        {
            using var context = _factory.CreateDbContext();
            var response = new ServiceResponse<List<Plant>>();
            Console.WriteLine("Invoked with category:" + categoryUrl);
            if (categoryUrl == null)
            {
                response.Data = await context.Plants.ToListAsync();
            } else
            {
                response.Data = await context.Plants
                .Where(p => p.Category.Url.ToLower().Equals(categoryUrl.ToLower()))
                .ToListAsync();
            }

             return response;

        }

        public async Task<ServiceResponse<Plant>> GetPlant(int id)
        {
            using var context = _factory.CreateDbContext();
            var plant = await context.Plants
                .Include(p => p.PlantCareInfo)
                .FirstOrDefaultAsync(p => p.Id == id);
            var response = new ServiceResponse<Plant>()
            {
                Data = plant
            };

            return response;

        }
       

        public async Task<ServiceResponse<List<Plant>>> SearchPlants(string searchText)
        {
            using var context = _factory.CreateDbContext();

            Console.WriteLine($"SearchProducts called with: {searchText}");

            var plants = await context.Plants
                                .Where(p => p.Name.ToLower().Contains(searchText.ToLower()) ||
                                    p.ShortDescription.ToLower().Contains(searchText.ToLower()) ||
                                    p.LongDescription.ToLower().Contains(searchText.ToLower()))
                                .ToListAsync();

            var response = new ServiceResponse<List<Plant>>()
            {
                Data = plants
            };

            return response;
        }

        public async Task<ServiceResponse<List<string>>> GetPlantSearchSuggestions(string searchText)
        {

            Console.WriteLine($"GetPlantsSuggestions called with: {searchText}");
            using var context = _factory.CreateDbContext();
            var plants = await context.Plants
                                .Where(p => p.Name.ToLower().Contains(searchText.ToLower()) ||
                                    p.ShortDescription.ToLower().Contains(searchText.ToLower()))
                                .ToListAsync();

            List<string> result = new List<string>();

            foreach (var plant in plants)
            {
                if (plant.Name.Contains(searchText, StringComparison.OrdinalIgnoreCase))
                {
                    result.Add(plant.Name);
                }

                if (plant.ShortDescription != null)
                {
                    var punctuation = plant.ShortDescription.Where(char.IsPunctuation)
                        .Distinct().ToArray();
                    var words = plant.ShortDescription.Split()
                        .Select(s => s.Trim(punctuation));

                    foreach (var word in words)
                    {
                        if (word.Contains(searchText, StringComparison.OrdinalIgnoreCase)
                            && !result.Contains(word))
                        {
                            result.Add(word);
                        }
                    }
                }

                if (plant.LongDescription != null)
                {
                    var punctuation = plant.LongDescription.Where(char.IsPunctuation)
                        .Distinct().ToArray();
                    var words = plant.LongDescription.Split()
                        .Select(s => s.Trim(punctuation));

                    foreach (var word in words)
                    {
                        if (word.Contains(searchText, StringComparison.OrdinalIgnoreCase)
                            && !result.Contains(word))
                        {
                            result.Add(word);
                        }
                    }
                }
            }

            return new ServiceResponse<List<string>> { Data = result };
        }


    }
}
