using MaymaSmartRecommender.DTOs;
using MaymaSmartRecommender.Models;

namespace MaymaSmartRecommender.Services
{
    public interface IParfumService
    {

        //// Récupère tous les parfums - Pour l'affichage du catalogue
        Task<List<Parfum>> GetAllParfumsAsync();

        //// Trouve un parfum par ID - Pour la page détail d'un parfum  
        Task<Parfum?> GetParfumByIdAsync(string id);

        //// Crée un nouveau parfum - Pour l'admin qui ajoute des produits
        Task<Parfum> CreateParfumAsync(Parfum parfum);

        //// Recherche dans nom, marque, catégories - Pour la barre de recherche
        Task<List<Parfum>> SearchParfumsAsync(string query);


        Task<ParfumDetailDto?> GetParfumDetailAsync(string id);
        Task<List<ParfumListDto>> GetAllParfumsListAsync();
        Task<List<ParfumListDto>> SearchParfumsListAsync(string query);
    }
}