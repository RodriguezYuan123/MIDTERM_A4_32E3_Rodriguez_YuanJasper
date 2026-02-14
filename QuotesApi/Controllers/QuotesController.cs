using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuotesApi.Data;
using QuotesApi.DTOs;
using QuotesApi.Models;

namespace QuotesApi.Controllers
{
    [Route("quotes")]
    [ApiController]
    public class QuotesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public QuotesController(AppDbContext context)
        {
            _context = context;
        }

        // GET: /quotes/random
        [HttpGet("random")]
        public async Task<ActionResult<QuoteDto>> GetRandomQuote([FromQuery] string? category)
        {
            var query = _context.Quotes.Include(q => q.Category).AsQueryable();

            // 1. Filter by category if requested
            if (!string.IsNullOrEmpty(category) && category != "all")
            {
                query = query.Where(q => q.Category!.Name == category.ToLower());
            }

            // 2. Fetch all matching IDs (efficient for SQLite)
            var ids = await query.Select(q => q.Id).ToListAsync();
            
            if (ids.Count == 0) return NotFound("No quotes found.");

            // 3. Pick a random ID from the list
            var randomId = ids[new Random().Next(0, ids.Count)];

            // 4. Retrieve and map that specific quote
            var quote = await _context.Quotes
                .Include(q => q.Category)
                .FirstOrDefaultAsync(q => q.Id == randomId);

            return Ok(new QuoteDto
            {
                Id = quote!.Id,
                Text = quote.Text,
                Author = quote.Author,
                Category = quote.Category!.Name
            });
        }
    }
}
