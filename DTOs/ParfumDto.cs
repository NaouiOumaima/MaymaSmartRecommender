namespace MaymaSmartRecommender.DTOs
{
    public class ParfumDto
    {
        public string Id { get; set; } = string.Empty;
        public string Nom { get; set; } = string.Empty;
        public string Marque { get; set; } = string.Empty;
        public decimal Prix { get; set; }
        public string Type { get; set; } = string.Empty;
        public List<string> NotesTete { get; set; } = new();
        public List<string> NotesCoeur { get; set; } = new();
        public List<string> NotesFond { get; set; } = new();
        public List<string> Categories { get; set; } = new();
        public string GenreCible { get; set; } = string.Empty;
        public int Saison { get; set; }
    }
}