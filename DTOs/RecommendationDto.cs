using MaymaSmartRecommender.Models;

namespace MaymaSmartRecommender.DTOs
{
    public class RecommendationDto
    {
        public Parfum Parfum { get; set; } = new();
        public float Score { get; set; }
        public string Reason { get; set; } = string.Empty;
    }
}