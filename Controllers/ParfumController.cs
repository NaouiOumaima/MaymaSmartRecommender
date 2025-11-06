using MaymaSmartRecommender.Models;
using MaymaSmartRecommender.Services;
using Microsoft.AspNetCore.Mvc;

namespace MaymaSmartRecommender.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ParfumsController : ControllerBase
    {
        private readonly IParfumService _parfumService;

        public ParfumsController(IParfumService parfumService)
        {
            _parfumService = parfumService;
        }


        //// GET /api/Parfums - Liste tous les parfums (ParfumService → Parfum Model)
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var parfums = await _parfumService.GetAllParfumsAsync();
                return Ok(parfums);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erreur: {ex.Message}");
            }
        }


        //// GET /api/Parfums/{id} - Parfum par ID (ParfumService → Parfum Model) 
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(string id)
        {
            try
            {
                var parfum = await _parfumService.GetParfumByIdAsync(id);
                if (parfum == null)
                    return NotFound($"Parfum avec ID {id} non trouvé");

                return Ok(parfum);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erreur: {ex.Message}");
            }
        }


        /// POST /api/Parfums - Crée un parfum (ParfumService → Parfum Model)
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Parfum parfum)
        {
            try
            {
                var created = await _parfumService.CreateParfumAsync(parfum);
                return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erreur création: {ex.Message}");
            }
        }


        //// GET /api/Parfums/search - Recherche parfums (ParfumService → Parfum Model + MongoDB)
        [HttpGet("search")]
        public async Task<IActionResult> Search([FromQuery] string query)
        {
            try
            {
                var parfums = await _parfumService.SearchParfumsAsync(query);
                return Ok(parfums);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erreur recherche: {ex.Message}");
            }
        }

        [HttpGet("list")]
        public async Task<IActionResult> GetAllParfumsList()
        {
            try
            {
                var parfums = await _parfumService.GetAllParfumsListAsync();
                return Ok(new
                {
                    count = parfums.Count,
                    parfums = parfums
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erreur: {ex.Message}");
            }
        }

        [HttpGet("{id}/detail")]
        public async Task<IActionResult> GetParfumDetail(string id)
        {
            try
            {
                var parfum = await _parfumService.GetParfumDetailAsync(id);
                if (parfum == null)
                    return NotFound($"Parfum avec ID {id} non trouvé");

                return Ok(parfum);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erreur: {ex.Message}");
            }
        }

        [HttpGet("search/list")]
        public async Task<IActionResult> SearchParfumsList([FromQuery] string query)
        {
            try
            {
                var parfums = await _parfumService.SearchParfumsListAsync(query);
                return Ok(new
                {
                    query = query,
                    count = parfums.Count,
                    parfums = parfums
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erreur recherche: {ex.Message}");
            }
        }
    }
}