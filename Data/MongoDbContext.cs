using MaymaSmartRecommender.Models;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace MaymaSmartRecommender.Data
{
    public class MongoDbContext
    {
        private readonly IMongoDatabase _database;

        public MongoDbContext(IOptions<MongoDBSettings> settings)
        {
            var client = new MongoClient(settings.Value.ConnectionString);
            _database = client.GetDatabase(settings.Value.DatabaseName);
        }

        //Table de Parfums
        public IMongoCollection<Parfum> Parfums => _database.GetCollection<Parfum>("Parfums");  

        //Table de Préférences
        public IMongoCollection<UserPreference> UserPreferences => _database.GetCollection<UserPreference>("UserPreferences");

        //Table des évaluations 
        public IMongoCollection<Rating> Ratings => _database.GetCollection<Rating>("Ratings");
    }

    public class MongoDBSettings
    {
        public string ConnectionString { get; set; } = string.Empty;
        public string DatabaseName { get; set; } = string.Empty;
    }
}