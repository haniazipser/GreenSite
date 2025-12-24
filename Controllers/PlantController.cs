using GreenSite.Data;
using GreenSite.Model;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace GreenSite.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PlantController : ControllerBase
    {
        private readonly IPlantService _plantService;
        public PlantController(IPlantService plantService)
        {
            this._plantService= plantService;
        }

        [HttpGet]
        public async Task<ActionResult<ServiceResponse<List<Plant>>>> getPlants()
        {
            return Ok(await _plantService.GetPlants());
        }

    }
}
