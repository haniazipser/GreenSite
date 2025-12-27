using GreenSite.Data;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Net.NetworkInformation;
using System.Security.Claims;

namespace GreenSite.Services.GardenService
{
    public class GardenService
    {
        private readonly DataContext _db;
        private readonly CustomAuthenticationService _authService;


        public GardenService(DataContext db, CustomAuthenticationService authService )
        {
            _db = db;
            _authService = authService;
        }

        private string? GetUserId()
        {
            var user = _authService.CurrentUser;

            Console.WriteLine($"=== DEBUG GetUserId ===");
            Console.WriteLine($"User is null: {user == null}");
            Console.WriteLine($"Identity is null: {user?.Identity == null}");
            Console.WriteLine($"Identity Name: {user?.Identity?.Name}");
            Console.WriteLine($"IsAuthenticated: {user?.Identity?.IsAuthenticated}");


            if (user?.Identity?.IsAuthenticated == true)
            {
                Console.WriteLine("User claims:");
                foreach (var claim in user.Claims)
                {
                    Console.WriteLine($"  {claim.Type} = {claim.Value}");
                }

                return user.FindFirstValue(ClaimTypes.NameIdentifier);
            }
            return null;
        }

        public async Task<List<Plant>> GetPlants()
        {
            var userId = GetUserId();
            Console.WriteLine("Searching for users plats:" + userId);
            return await _db.UsersPlants
                .Where(uf => uf.UserId == userId)
                .Select(uf => uf.Plant)
                .ToListAsync();
        }

        public async Task<List<UserPlant>> GetUserPlants()
        {
            var userId = GetUserId();
            Console.WriteLine("Searching for user plants:" + userId);
            return await _db.UsersPlants
                .Where(uf => uf.UserId == userId)
                .Include(uf => uf.Plant)
                .ToListAsync(); 
        }


        public async Task<UserPlant> GetUserPlant(int plantId)
        {
            var userId = GetUserId();
           
            return await _db.UsersPlants
                .Where(uf => uf.UserId == userId && uf.PlantId == plantId)
                .Include(uf => uf.Plant)
                .Include(uf => uf.Plant.PlantCareInfo)
                .FirstOrDefaultAsync();
        }

        public async Task AddFavorite(int productId)
        {
            var userId = GetUserId();
            if (!await _db.UsersPlants.AnyAsync(uf => uf.UserId == userId && uf.PlantId == productId))
            {
                _db.UsersPlants.Add(new UserPlant
                {
                    UserId = userId,
                    PlantId = productId,
                    PlantedAt = DateTime.UtcNow,
                });
                await _db.SaveChangesAsync();
            }
        }

        public async Task RemoveFavoriteAsync(int plantId)
        {
            var userId = GetUserId();
            var favorite = await _db.UsersPlants
                .FirstOrDefaultAsync(uf => uf.UserId == userId && uf.PlantId == plantId);

            if (favorite != null)
            {
                _db.UsersPlants.Remove(favorite);
                await _db.SaveChangesAsync();
            }
        }

        public async Task SetFirstWatering(int PlantId, DateTime firstWateringDate, WateringFrequency wateringFrequency)
        {
            var userId = GetUserId();
            var userPlant = await _db.UsersPlants
                .FirstOrDefaultAsync(p => p.PlantId == PlantId && p.UserId == userId);

            if (userPlant == null)
                throw new InvalidOperationException("Plant not found");

            userPlant.FirstWateringDate = firstWateringDate;
            switch (wateringFrequency)
            {
                case WateringFrequency.Daily:
                    userPlant.WateringIntervalDays = 1;
                    break;
                case WateringFrequency.Weekly:
                    userPlant.WateringIntervalDays = 7; 
                    break;
                case WateringFrequency.BiWeekly:
                    userPlant.WateringIntervalDays = 14; 
                    break;
                case WateringFrequency.TwoThreeTimesAWeek:
                    userPlant.WateringIntervalDays = 3;
                    break;

            }
            await _db.SaveChangesAsync();
        }
    }

}
