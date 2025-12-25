using GreenSite.Data;
using Microsoft.EntityFrameworkCore;
using System;
namespace GreenSite.Services.CategoryService
{
    public class CategoryService : ICategoryService
    {
        private readonly IDbContextFactory<DataContext> _factory;

        public CategoryService(IDbContextFactory<DataContext> factory)
        {
            _factory = factory;
        }


        private async Task<Category> GetCategoryById(int id)
        {
            using var context = _factory.CreateDbContext();
            return await context.Categories.FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<ServiceResponse<List<Category>>> GetCategories()
        {
            using var context = _factory.CreateDbContext();
            var response = new ServiceResponse<List<Category>>()
            {
                Data = await context.Categories
                                   .ToListAsync()
            };
            return response;
        }

       

    }
}
