using MaymaSmartRecommender.Models;

namespace MaymaSmartRecommender.Services
{
    public interface IMLService
    {


        // Entraîne le modèle IA avec les ratings existants
        // Utilise l'algorithme Matrix Factorization de ML.NET
        // Sauvegarde le modèle dans un fichier .zip
        Task<bool> TrainModelAsync();


        // Prédit les parfums qu'un utilisateur aimerait
        // Pour chaque parfum, devine la note que l'utilisateur donnerait
        // Retourne les topK parfums avec les meilleurs scores
        Task<List<Parfum>> GetRecommendationsAsync(string userId, int topK = 5);


        // Recommandations basées sur les caractéristiques (sans IA)
        // Filtre par catégories, notes olfactives, budget
        // Pour les nouveaux utilisateurs sans historique
        Task<List<Parfum>> GetContentBasedRecommendationsAsync(RecommendationRequest request);


        // Ajoute ou met à jour une note utilisateur
        // Ces données alimentent l'IA pour l'entraînement
        // Si rating existe → mise à jour, sinon → création
        Task AddOrUpdateRatingAsync(string userId, string parfumId, float rating);


        // Vérifie si un modèle IA est disponible
        // Regarde si le fichier modèle existe et est chargé
        bool IsModelTrained();
    }
}