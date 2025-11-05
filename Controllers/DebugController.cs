using MaymaSmartRecommender.Data;
using MaymaSmartRecommender.Models;
using MaymaSmartRecommender.Services;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;

namespace MaymaSmartRecommender.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DebugController : ControllerBase
    {
        private readonly MongoDbContext _context;
        private readonly IMLService _mlService;

        public DebugController(MongoDbContext context, IMLService mlService)
        {
            _context = context;
            _mlService = mlService;
        }


        //// GET /api/Debug/data-status - État données (DebugController → Parfum + Rating Models)
        [HttpGet("data-status")]
        public async Task<IActionResult> GetDataStatus()
        {
            try
            {
                var parfums = await _context.Parfums.Find(_ => true).ToListAsync();
                var ratings = await _context.Ratings.Find(_ => true).ToListAsync();

                return Ok(new
                {
                    parfums = new
                    {
                        count = parfums.Count,
                        details = parfums.Select(p => new { p.Id, p.Nom, p.Marque })
                    },
                    ratings = new
                    {
                        count = ratings.Count,
                        details = ratings.Select(r => new { r.UserId, r.ParfumId, r.Note }) // CORRIGÉ: ParfumId avec "f"
                    },
                    modelTrained = _mlService.IsModelTrained()
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }


        //// POST /api/Debug/force-train - Entraînement forcé (DebugController → MLService)
        [HttpPost("force-train")]
        public async Task<IActionResult> ForceTrainWithDebug()
        {
            try
            {
                var result = await _mlService.TrainModelAsync();
                return Ok(new
                {
                    success = result,
                    message = result ? "Modèle entraîné avec succès!" : "Échec de l'entraînement"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    error = ex.Message,
                    stackTrace = ex.StackTrace
                });
            }
        }
    }
}