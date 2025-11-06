using MaymaSmartRecommender.Data;
using MaymaSmartRecommender.DTOs;
using MaymaSmartRecommender.Models;
using MongoDB.Driver;

namespace MaymaSmartRecommender.Services
{
    public class ParfumService : IParfumService
    {
        private readonly MongoDbContext _context;

        public ParfumService(MongoDbContext context)
        {
            _context = context;
        }

        public async Task<List<Parfum>> GetAllParfumsAsync()
        {
            return await _context.Parfums.Find(_ => true).ToListAsync();
        }

        public async Task<Parfum?> GetParfumByIdAsync(string id)
        {
            return await _context.Parfums.Find(p => p.Id == id).FirstOrDefaultAsync();
        }

        public async Task<Parfum> CreateParfumAsync(Parfum parfum)
        {
            await _context.Parfums.InsertOneAsync(parfum);
            return parfum;
        }

        public async Task<List<Parfum>> SearchParfumsAsync(string query)
        {
            if (string.IsNullOrWhiteSpace(query))
                return await GetAllParfumsAsync();

            var filter = Builders<Parfum>.Filter.Or(
                Builders<Parfum>.Filter.Regex(p => p.Nom, new MongoDB.Bson.BsonRegularExpression(query, "i")),
                Builders<Parfum>.Filter.Regex(p => p.Marque, new MongoDB.Bson.BsonRegularExpression(query, "i")),
                Builders<Parfum>.Filter.AnyEq(p => p.Categories, query) 
            );

            return await _context.Parfums.Find(filter).ToListAsync();
        }

        public async Task<ParfumDetailDto?> GetParfumDetailAsync(string id)
        {
            var parfum = await GetParfumByIdAsync(id);
            if (parfum == null) return null;

            return new ParfumDetailDto
            {
                Id = parfum.Id,
                Nom = parfum.Nom,
                Marque = parfum.Marque,
                Prix = parfum.Prix,
                Type = parfum.Type,
                NotesTete = parfum.NotesTete,
                NotesCoeur = parfum.NotesCoeur,
                NotesFond = parfum.NotesFond,
                Categories = parfum.Categories,
                GenreCible = parfum.GenreCible,
                Saison = parfum.Saison
            };
        }

        public async Task<List<ParfumListDto>> GetAllParfumsListAsync()
        {
            var parfums = await GetAllParfumsAsync();
            return parfums.Select(p => new ParfumListDto
            {
                Id = p.Id,
                Nom = p.Nom,
                Marque = p.Marque,
                Prix = p.Prix,
                Type = p.Type,
                Categories = p.Categories,
                GenreCible = p.GenreCible
            }).ToList();
        }

        public async Task<List<ParfumListDto>> SearchParfumsListAsync(string query)
        {
            var parfums = await SearchParfumsAsync(query);
            return parfums.Select(p => new ParfumListDto
            {
                Id = p.Id,
                Nom = p.Nom,
                Marque = p.Marque,
                Prix = p.Prix,
                Type = p.Type,
                Categories = p.Categories,
                GenreCible = p.GenreCible
            }).ToList();
        }
    }
}