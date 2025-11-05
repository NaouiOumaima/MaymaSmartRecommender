using MaymaSmartRecommender.Models;
using MaymaSmartRecommender.Services;
using Microsoft.AspNetCore.Mvc;

namespace MaymaSmartRecommender.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RecommendationController : ControllerBase
    {
        private readonly IMLService _mlService;

        public RecommendationController(IMLService mlService)
        {
            _mlService = mlService;
        }


        // POST /api/Recommendation/train - Entraîne modèle IA (MLService → Rating Model + ML.NET)
        [HttpPost("train")]
        public async Task<IActionResult> TrainModel()
        {
            var result = await _mlService.TrainModelAsync();

            if (result)
            {
                return Ok(new { message = "Modèle entraîné avec succès!" });
            }
            else
            {
                return BadRequest(new { message = "Échec de l'entraînement. Vérifiez les données." });
            }
        }


        // GET /api/Recommendation/collaborative/{userId} - Recommandations IA (MLService → Parfum Model + ML.NET)
        [HttpGet("collaborative/{userId}")]
        public async Task<IActionResult> GetCollaborativeRecommendations(string userId, [FromQuery] int topK = 5)
        {
            if (!_mlService.IsModelTrained())
            {
                return BadRequest(new { message = "Modèle non entraîné. Entraînez d'abord le modèle." });
            }

            var recommendations = await _mlService.GetRecommendationsAsync(userId, topK);
            return Ok(new
            {
                userId = userId,
                recommendations = recommendations,
                count = recommendations.Count
            });
        }


        // POST /api/Recommendation/content-based - Recommandations par contenu (MLService → Parfum Model + RecommendationRequest)
        [HttpPost("content-based")]
        public async Task<IActionResult> GetContentBasedRecommendations([FromBody] RecommendationRequest request)
        {
            var recommendations = await _mlService.GetContentBasedRecommendationsAsync(request);
            return Ok(new
            {
                criteria = request,
                recommendations = recommendations,
                count = recommendations.Count
            });
        }


        //// POST /api/Recommendation/rating - Ajoute évaluation (MLService → Rating Model)
        [HttpPost("rating")]
        public async Task<IActionResult> AddRating([FromBody] Rating rating)
        {
            try
            {
                await _mlService.AddOrUpdateRatingAsync(rating.UserId, rating.ParfumId, rating.Note);
                return Ok(new { message = "Évaluation enregistrée avec succès!" });
            }
            catch (Exception ex)
            {
                return BadRequest($"Erreur lors de l'enregistrement: {ex.Message}");
            }
        }


        //// GET /api/Recommendation/model-status - Statut modèle (MLService)
        [HttpGet("model-status")]
        public IActionResult GetModelStatus()
        {
            return Ok(new
            {
                isTrained = _mlService.IsModelTrained(),
                timestamp = DateTime.UtcNow
            });
        }
    }
}