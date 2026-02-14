namespace QuotesApi.DTOs
{
    public class QuoteDto
    {
        public int Id { get; set; }
        public required string Text { get; set; }
        public required string Author { get; set; }
        public required string Category { get; set; }
    }
}
