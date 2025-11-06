namespace MaymaSmartRecommender.DTOs
{
    public class ParfumDetailDto
    {
        public string Id { get; set; } = string.Empty;
        public string Nom { get; set; } = string.Empty;
        public string Marque { get; set; } = string.Empty;
        public decimal Prix { get; set; }
        public string PrixFormate => $"{Prix} €";
        public string Type { get; set; } = string.Empty;

        // Notes olfactives regroupées
        public List<string> NotesTete { get; set; } = new();
        public List<string> NotesCoeur { get; set; } = new();
        public List<string> NotesFond { get; set; } = new();

        public List<string> Categories { get; set; } = new();
        public string GenreCible { get; set; } = string.Empty;
        public string SaisonNom => GetSaisonName(Saison);
        public int Saison { get; set; }

        // Métriques IA
        public double? ScoreRecommandation { get; set; }
        public string? RaisonRecommandation { get; set; }

        private string GetSaisonName(int saison)
        {
            return saison switch
            {
                1 => "Printemps",
                2 => "Été",
                3 => "Automne",
                4 => "Hiver",
                _ => "Toutes saisons"
            };
        }
    }
}