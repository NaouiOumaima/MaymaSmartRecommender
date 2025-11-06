namespace MaymaSmartRecommender.DTOs
{
    public class ParfumListDto
    {
        public string Id { get; set; } = string.Empty;
        public string Nom { get; set; } = string.Empty;
        public string Marque { get; set; } = string.Empty;
        public decimal Prix { get; set; }
        public string PrixFormate => $"{Prix} €";
        public string Type { get; set; } = string.Empty;
        public List<string> Categories { get; set; } = new();
        public string GenreCible { get; set; } = string.Empty;

        // Pour l'UI
        public string ImageUrl => $"/images/parfums/{Marque.ToLower()}-{Nom.ToLower().Replace(" ", "-")}.jpg";
        public bool IsNouveau => DateTime.UtcNow.Year == 2025; // Exemple
    }
}