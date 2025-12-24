namespace GreenSite.Services.PlantService
{
    public interface IPlantService
    {
        Task<ServiceResponse<List<Plant>>> GetPlants(string? categoryUrl = null);
        Task<ServiceResponse<Plant>> GetPlant(int id);
        //Task<ServiceResponse<List<Plant>>> GetPlantssByCategory(string categoryUrl);
        Task<ServiceResponse<List<Plant>>> SearchPlants(string searchText);
        Task<ServiceResponse<List<string>>> GetPlantSearchSuggestions(string searchText);
        //Task<ServiceResponse<List<Product>>> GetFeaturedProducts();
        //Task<ServiceResponse<List<Product>>> GetAdminProducts();
        //Task<ServiceResponse<Product>> CreateProduct(Product product);
        //Task<ServiceResponse<Product>> UpdateProduct(Product product);
        //Task<ServiceResponse<bool>> DeleteProduct(int productId);
    }
}
