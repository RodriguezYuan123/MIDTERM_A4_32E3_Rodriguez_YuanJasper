using System.Text.Json.Serialization;

namespace QuotesApi.Models
{
    public class Category
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        
        public ICollection<Quote> Quotes { get; set; } = new List<Quote>();
    }
}
