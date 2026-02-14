using System.Text.Json.Serialization;

namespace QuotesApi.Models
{
    public class Quote
    {
        public int Id { get; set; }
        public required string Text { get; set; }
        public required string Author { get; set; }
        
        public int CategoryId { get; set; }
        
        [JsonIgnore]
        public Category? Category { get; set; }
    }
}
