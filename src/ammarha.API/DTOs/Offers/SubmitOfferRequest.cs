namespace ammarha.API.DTOs.Offers
{
    public class SubmitOfferRequest
    {
        public decimal Price { get; set; }
        public int DurationInMinutes { get; set; }
        public string Notes { get; set; } = string.Empty;
    }
}
