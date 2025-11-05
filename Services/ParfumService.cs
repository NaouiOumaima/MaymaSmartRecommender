using MaymaSmartRecommender.Data;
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
    }
}