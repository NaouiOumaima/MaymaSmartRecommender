namespace MaymaSmartRecommender.Models
{
    public class RecommendationRequest
    {
        public string? UserId { get; set; }
        public List<string> Categories { get; set; } = new();
        public List<string> Notes { get; set; } = new();
        public int TopK { get; set; } = 10;
        public decimal? BudgetMax { get; set; }
    }
}