using MaymaSmartRecommender.Data;
using MaymaSmartRecommender.Models;
using Microsoft.ML;
using Microsoft.ML.Data;
using Microsoft.ML.Trainers;
using MongoDB.Driver;

namespace MaymaSmartRecommender.Services
{
    public class MLService : IMLService
    {
        private readonly MLContext _mlContext;
        private ITransformer? _model;
        private readonly MongoDbContext _context;
        private readonly string _modelPath;

        public MLService(MongoDbContext context)
        {
            _mlContext = new MLContext(seed: 0);
            _context = context;

            // Chemin temporaire pour les tests
            _modelPath = Path.Combine(Directory.GetCurrentDirectory(), "MLModel", "perfume-model.zip");

            // Créer le dossier MLModel s'il n'existe pas
            Directory.CreateDirectory(Path.GetDirectoryName(_modelPath)!);

            LoadModel();
            LoadRatingsFromCsv().Wait();
        }

        public async Task<bool> TrainModelAsync()
        {
            try
            {
                Console.WriteLine("🔮 DÉBUT ENTRAÎNEMENT - Debug détaillé...");

                // 1. Vérifier la connexion MongoDB
                Console.WriteLine("📡 Test connexion MongoDB...");
                var parfumsCount = await _context.Parfums.Find(_ => true).CountDocumentsAsync();
                var ratingsCount = await _context.Ratings.Find(_ => true).CountDocumentsAsync();

                Console.WriteLine($"📊 Statistiques: {parfumsCount} parfums, {ratingsCount} ratings");

                // 2. Récupérer les ratings
                var ratings = await _context.Ratings.Find(_ => true).ToListAsync();
                Console.WriteLine($"🎯 {ratings.Count} ratings récupérés");

                // 3. Afficher les détails des ratings pour debug
                foreach (var rating in ratings)
                {
                    Console.WriteLine($"   👤 User: {rating.UserId}, 🎯 Parfum: {rating.ParfumId}, ⭐ Note: {rating.Note}");
                }

                if (ratings.Count < 2)
                {
                    Console.WriteLine("❌ Pas assez de ratings pour l'entraînement");
                    return false;
                }

                // 4. Préparer les données ML.NET
                Console.WriteLine("🔄 Préparation des données ML.NET...");
                var trainingData = ratings.Select(r => new ModelInput
                {
                    UserId = r.UserId,
                    ParfumId = r.ParfumId, // CORRIGÉ: ParfumId avec "f"
                    Label = r.Note
                });

                Console.WriteLine("📦 Chargement des données dans ML.NET...");
                var dataView = _mlContext.Data.LoadFromEnumerable(trainingData);

                // 5. Vérifier le schéma des données
                Console.WriteLine("🔍 Inspection du schéma des données...");
                var schema = dataView.Schema;
                foreach (var column in schema)
                {
                    Console.WriteLine($"   📋 Colonne: {column.Name}, Type: {column.Type}");
                }

                // 6. Configuration du pipeline
                Console.WriteLine("⚙️ Configuration du pipeline ML...");
                var pipeline = _mlContext.Transforms.Conversion.MapValueToKey("UserIdEncoded", nameof(ModelInput.UserId))
                    .Append(_mlContext.Transforms.Conversion.MapValueToKey("ParfumIdEncoded", nameof(ModelInput.ParfumId))) // CORRIGÉ: ParfumId avec "f"
                    .Append(_mlContext.Recommendation().Trainers.MatrixFactorization(
                        new MatrixFactorizationTrainer.Options
                        {
                            MatrixColumnIndexColumnName = "UserIdEncoded",
                            MatrixRowIndexColumnName = "ParfumIdEncoded", // CORRIGÉ: ParfumId avec "f"
                            LabelColumnName = "Label",
                            NumberOfIterations = 10,
                            ApproximationRank = 50,
                            LearningRate = 0.01
                        }));

                // 7. Entraînement
                Console.WriteLine("🎯 Début de l'entraînement...");
                _model = pipeline.Fit(dataView);
                Console.WriteLine("✅ Entraînement terminé!");

                // 8. Sauvegarde
                Console.WriteLine("💾 Sauvegarde du modèle...");
                _mlContext.Model.Save(_model, dataView.Schema, _modelPath);
                Console.WriteLine("✅ Modèle sauvegardé!");

                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ ERREUR CRITIQUE: {ex.Message}");
                Console.WriteLine($"📝 StackTrace: {ex.StackTrace}");
                if (ex.InnerException != null)
                {
                    Console.WriteLine($"🔍 Inner Exception: {ex.InnerException.Message}");
                }
                return false;
            }
        }

        private async Task AddSampleRatings()
        {
            // Récupérer quelques parfums existants
            var parfums = await _context.Parfums.Find(_ => true).ToListAsync();

            if (!parfums.Any())
            {
                Console.WriteLine("❌ Aucun parfum trouvé. Créez d'abord des parfums.");
                return;
            }

            var sampleRatings = new List<Rating>
            {
                new Rating { UserId = "1", ParfumId = parfums[0].Id, Note = 4.5f },
                new Rating { UserId = "1", ParfumId = parfums[1].Id, Note = 3.0f },
                new Rating { UserId = "2", ParfumId = parfums[0].Id, Note = 2.0f },
                new Rating { UserId = "2", ParfumId = parfums[1].Id, Note = 4.5f },
                new Rating { UserId = "3", ParfumId = parfums[0].Id, Note = 5.0f }
            };

            await _context.Ratings.InsertManyAsync(sampleRatings);
            Console.WriteLine($"✅ {sampleRatings.Count} ratings d'exemple ajoutés");
        }

        public async Task<List<Parfum>> GetRecommendationsAsync(string userId, int topK = 5)
        {
            if (_model == null)
            {
                Console.WriteLine("❌ Modèle non entraîné");
                return new List<Parfum>();
            }

            try
            {
                var allParfums = await _context.Parfums.Find(_ => true).ToListAsync();
                var predictions = new List<(Parfum Parfum, float Score)>();

                var predictionEngine = _mlContext.Model.CreatePredictionEngine<ModelInput, ModelOutput>(_model);

                foreach (var parfum in allParfums)
                {
                    var input = new ModelInput { UserId = userId, ParfumId = parfum.Id };
                    var prediction = predictionEngine.Predict(input);
                    predictions.Add((parfum, prediction.Score));
                }

                var recommendations = predictions
                    .OrderByDescending(p => p.Score)
                    .Take(topK)
                    .Select(p => p.Parfum)
                    .ToList();

                Console.WriteLine($"🎯 {recommendations.Count} recommandations générées pour l'utilisateur {userId}");
                return recommendations;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Erreur lors des recommandations: {ex.Message}");
                return new List<Parfum>();
            }
        }

        public async Task<List<Parfum>> GetContentBasedRecommendationsAsync(RecommendationRequest request)
        {
            try
            {
                var allParfums = await _context.Parfums.Find(_ => true).ToListAsync();
                var filteredParfums = new List<Parfum>();

                foreach (var parfum in allParfums)
                {
                    if (MatchesCriteria(parfum, request))
                    {
                        filteredParfums.Add(parfum);
                    }
                }

                var result = filteredParfums.Take(request.TopK).ToList();
                Console.WriteLine($"🔍 {result.Count} recommandations basées sur le contenu");
                return result;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Erreur recommandations basées contenu: {ex.Message}");
                return new List<Parfum>();
            }
        }

        private bool MatchesCriteria(Parfum parfum, RecommendationRequest request)
        {
            // Filtre par catégories
            if (request.Categories.Any() && !request.Categories.Any(c => parfum.Categories.Contains(c)))
                return false;

            // Filtre par notes
            if (request.Notes.Any())
            {
                var allNotes = parfum.NotesTete.Concat(parfum.NotesCoeur).Concat(parfum.NotesFond);
                if (!request.Notes.Any(n => allNotes.Contains(n)))
                    return false;
            }

            // Filtre par budget
            if (request.BudgetMax.HasValue && parfum.Prix > request.BudgetMax.Value)
                return false;

            return true;
        }

        public async Task AddOrUpdateRatingAsync(string userId, string parfumId, float rating)
        {
            try
            {
                var existingRating = await _context.Ratings
                    .Find(r => r.UserId == userId && r.ParfumId == parfumId)
                    .FirstOrDefaultAsync();

                if (existingRating != null)
                {
                    existingRating.Note = rating;
                    existingRating.DateRating = DateTime.UtcNow;
                    await _context.Ratings.ReplaceOneAsync(r => r.Id == existingRating.Id, existingRating);
                    Console.WriteLine($"✏️ Rating mis à jour: User={userId}, Parfum={parfumId}, Note={rating}");
                }
                else
                {
                    var newRating = new Rating
                    {
                        UserId = userId,
                        ParfumId = parfumId,
                        Note = rating,
                        DateRating = DateTime.UtcNow
                    };
                    await _context.Ratings.InsertOneAsync(newRating);
                    Console.WriteLine($"⭐ Nouveau rating: User={userId}, Parfum={parfumId}, Note={rating}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Erreur ajout rating: {ex.Message}");
                throw;
            }
        }

        public bool IsModelTrained()
        {
            return _model != null && File.Exists(_modelPath);
        }

        private void LoadModel()
        {
            if (File.Exists(_modelPath))
            {
                try
                {
                    _model = _mlContext.Model.Load(_modelPath, out _);
                    Console.WriteLine("✅ Modèle IA chargé depuis le fichier");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"❌ Erreur chargement modèle: {ex.Message}");
                }
            }
            else
            {
                Console.WriteLine("ℹ️ Aucun modèle sauvegardé trouvé. Un entraînement sera nécessaire.");
            }
        }

        private async Task LoadRatingsFromCsv()
        {
            var csvPath = Path.Combine(Directory.GetCurrentDirectory(), "MLModel", "Data", "ratings-training.csv");

            if (!File.Exists(csvPath))
            {
                Console.WriteLine("❌ Fichier de données d'entraînement non trouvé");
                return;
            }

            try
            {
                var ratings = new List<Rating>();
                var lines = await File.ReadAllLinesAsync(csvPath);

                // Sauter l'en-tête
                foreach (var line in lines.Skip(1))
                {
                    var parts = line.Split(',');
                    if (parts.Length == 3 && int.TryParse(parts[0], out _) && int.TryParse(parts[1], out _))
                    {
                        ratings.Add(new Rating
                        {
                            UserId = parts[0],
                            ParfumId = parts[1],
                            Note = float.Parse(parts[2]),
                            DateRating = DateTime.UtcNow
                        });
                    }
                }

                if (ratings.Any())
                {
                    // Vérifier si des données existent déjà
                    var existingCount = await _context.Ratings.Find(_ => true).CountDocumentsAsync();

                    if (existingCount < 10) // Seulement si peu de données existent
                    {
                        await _context.Ratings.InsertManyAsync(ratings);
                        Console.WriteLine($"✅ {ratings.Count} évaluations chargées depuis le CSV!");
                    }
                    else
                    {
                        Console.WriteLine($"ℹ️ Données existantes suffisantes ({existingCount} ratings)");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Erreur chargement CSV: {ex.Message}");
            }
        }
    }

    // Modèles ML.NET internes
    public class ModelInput
    {
        public string UserId { get; set; } = string.Empty;
        public string ParfumId { get; set; } = string.Empty;
        public float Label { get; set; }
    }

    public class ModelOutput
    {
        public float Score { get; set; }
    }
}