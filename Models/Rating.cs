using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace MaymaSmartRecommender.Models
{
    public class Rating
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; } = string.Empty;

        [BsonElement("userId")]
        public string UserId { get; set; } = string.Empty;

        [BsonElement("parfumId")]
        public string ParfumId { get; set; } = string.Empty;

        [BsonElement("note")]
        public float Note { get; set; }

        [BsonElement("dateRating")]
        public DateTime DateRating { get; set; } = DateTime.UtcNow;
    }
}