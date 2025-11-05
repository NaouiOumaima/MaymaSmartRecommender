using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace MaymaSmartRecommender.Models
{
    public class UserPreference
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; } = string.Empty;

        [BsonElement("userId")]
        public string UserId { get; set; } = string.Empty;

        [BsonElement("categoriesPreferees")]
        public List<string> CategoriesPreferees { get; set; } = new();

        [BsonElement("notesPreferees")]
        public List<string> NotesPreferees { get; set; } = new();

        [BsonElement("genre")]
        public string Genre { get; set; } = string.Empty;

        [BsonElement("saisonsPreferees")]
        public List<int> SaisonsPreferees { get; set; } = new();

        [BsonElement("budgetMin")]
        public decimal BudgetMin { get; set; }

        [BsonElement("budgetMax")]
        public decimal BudgetMax { get; set; }
    }
}