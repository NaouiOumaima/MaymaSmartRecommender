using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace MaymaSmartRecommender.Models
{
    public class Parfum
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; } = string.Empty;

        [BsonElement("nom")]
        public string Nom { get; set; } = string.Empty;

        [BsonElement("marque")]
        public string Marque { get; set; } = string.Empty;

        [BsonElement("prix")]
        public decimal Prix { get; set; }

        [BsonElement("type")]
        public string Type { get; set; } = string.Empty;

        [BsonElement("notesTete")]
        public List<string> NotesTete { get; set; } = new();

        [BsonElement("notesCoeur")]
        public List<string> NotesCoeur { get; set; } = new();

        [BsonElement("notesFond")]
        public List<string> NotesFond { get; set; } = new();

        [BsonElement("categories")]
        public List<string> Categories { get; set; } = new();

        [BsonElement("genreCible")]
        public string GenreCible { get; set; } = string.Empty;

        [BsonElement("saison")]
        public int Saison { get; set; }
    }
}