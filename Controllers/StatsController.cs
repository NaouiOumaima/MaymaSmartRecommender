using MaymaSmartRecommender.Data;
using MaymaSmartRecommender.Models;
using MaymaSmartRecommender.Services;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Bson;
using MongoDB.Driver;

namespace MaymaSmartRecommender.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StatsController : ControllerBase
    {
        private readonly MongoDbContext _context;
        private readonly IMLService _mlService;

        public StatsController(MongoDbContext context, IMLService mlService)
        {
            _context = context;
            _mlService = mlService;
        }

        [HttpGet("dashboard")]
        public async Task<IActionResult> GetDashboardStats()
        {
            try
            {
                var parfumsCount = await _context.Parfums.Find(_ => true).CountDocumentsAsync();
                var ratingsCount = await _context.Ratings.Find(_ => true).CountDocumentsAsync();

                // Récupérer les utilisateurs uniques
                var users = await _context.Ratings
                    .Distinct(r => r.UserId, _ => true)
                    .ToListAsync();

                // Pipeline d'aggregation pour les top parfums
                var topRatedPipeline = new[]
                {
                    new BsonDocument("$group",
                        new BsonDocument
                        {
                            { "_id", "$parfumId" },
                            { "AvgRating", new BsonDocument("$avg", "$note") },
                            { "Count", new BsonDocument("$sum", 1) }
                        }),
                    new BsonDocument("$sort",
                        new BsonDocument("AvgRating", -1)),
                    new BsonDocument("$limit", 5)
                };

                var topRated = await _context.Ratings
                    .Aggregate<BsonDocument>(topRatedPipeline)
                    .ToListAsync();

                // Récupérer les noms des parfums top
                var topParfumsDetails = new List<object>();
                foreach (var top in topRated)
                {
                    var parfumId = top["_id"].AsString;
                    var parfum = await _context.Parfums.Find(p => p.Id == parfumId).FirstOrDefaultAsync();

                    // CORRECTION : Gérer les valeurs nulles explicitement
                    var nom = parfum?.Nom ?? "Inconnu";
                    var marque = parfum?.Marque ?? "Inconnue";
                    var noteMoyenne = Math.Round(top["AvgRating"].AsDouble, 2);
                    var nombreAvis = top["Count"].AsInt32;

                    topParfumsDetails.Add(new
                    {
                        Id = parfumId,
                        Nom = nom,
                        Marque = marque,
                        NoteMoyenne = noteMoyenne,
                        NombreAvis = nombreAvis
                    });
                }

                // CORRECTION : Créer l'objet summary avec des valeurs par défaut
                var summary = new
                {
                    totalParfums = (int)parfumsCount,
                    totalRatings = (int)ratingsCount,
                    totalUsers = users.Count,
                    modelTrained = _mlService.IsModelTrained()
                };

                return Ok(new
                {
                    summary = summary,
                    topRated = topParfumsDetails,
                    timestamp = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ssZ")
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }

        [HttpGet("user/{userId}/profile")]
        public async Task<IActionResult> GetUserProfile(string userId)
        {
            try
            {
                // CORRECTION : FilterDefinition correct
                var filter = Builders<Rating>.Filter.Eq(r => r.UserId, userId);
                var userRatings = await _context.Ratings.Find(filter).ToListAsync();

                if (!userRatings.Any())
                {
                    // CORRECTION : Type anonyme avec valeurs par défaut
                    return Ok(new
                    {
                        userId = userId,
                        message = "Aucune évaluation trouvée pour cet utilisateur",
                        ratingsCount = 0,
                        averageRating = 0.0,
                        favoriteCategories = new object[0],
                        lastActivity = (string?)null
                    });
                }

                // Récupérer les parfums notés par l'utilisateur
                var parfumIds = userRatings.Select(r => r.ParfumId).ToList();
                var parfumFilter = Builders<Parfum>.Filter.In(p => p.Id, parfumIds);
                var ratedParfums = await _context.Parfums.Find(parfumFilter).ToListAsync();

                // Analyser les préférences
                var favoriteCategories = ratedParfums
                    .SelectMany(p => p.Categories)
                    .GroupBy(c => c)
                    .OrderByDescending(g => g.Count())
                    .Select(g => new { Category = g.Key, Count = g.Count() })
                    .Take(3)
                    .ToList();

                var averageRating = userRatings.Average(r => r.Note);
                var lastActivity = userRatings.Max(r => r.DateRating);

                // CORRECTION : Type anonyme avec gestion des nulls
                return Ok(new
                {
                    userId = userId,
                    ratingsCount = userRatings.Count,
                    averageRating = Math.Round(averageRating, 2),
                    favoriteCategories = favoriteCategories,
                    lastActivity = lastActivity.ToString("yyyy-MM-ddTHH:mm:ssZ"),
                    parfumsNotes = userRatings.Count
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }
    }
}