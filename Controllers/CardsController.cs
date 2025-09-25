using Kanban.API.Data;
using Kanban.API.Dtos;
using Kanban.API.Models;
using Kanban.API.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Kanban.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CardsController : ControllerBase
    {
        private readonly ApplicationContext _context;
        private readonly RedisCacheService _cache;
        private readonly ILogger<CardsController> _logger;
        private static readonly TimeSpan CacheTtl = TimeSpan.FromSeconds(60);

        public CardsController(ApplicationContext context, RedisCacheService cache, ILogger<CardsController> logger)
        {
            _context = context;
            _cache = cache;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var cards = await _context.Cards.ToListAsync();
            return Ok(cards.Select(c => new CardDto(c.Id, c.ListId, c.Title, c.Description, c.Status, c.Position, c.UpdatedAt)));
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> Get(Guid id)
        {
            string key = $"card:{id}";
            var cached = await _cache.GetAsync<CardDto>(key);
            if (cached != null)
            {
                _logger.LogInformation("Cards - Get: Returned from cache");
                return Ok(cached);
            }

            var c = await _context.Cards.FindAsync(id);
            if (c == null) return NotFound();
            var dto = new CardDto(c.Id, c.ListId, c.Title, c.Description, c.Status, c.Position, c.UpdatedAt);

            await _cache.SetAsync(key, dto, CacheTtl);
            _logger.LogInformation("Cards - Get: Returned from DB. Saved to cache.");
            return Ok(dto);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateCardDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var card = new Card
            {
                Id = Guid.NewGuid(),
                ListId = dto.ListId,
                Title = dto.Title,
                Description = dto.Description,
                Status = dto.Status,
                Position = dto.Position,
                UpdatedAt = DateTime.Now
            };

            _context.Cards.Add(card);
            await _context.SaveChangesAsync();

            await _cache.DeleteAsync($"card:{card.Id}");
            return CreatedAtAction(nameof(Get), new { id = card.Id },
                new CardDto(card.Id, card.ListId, card.Title, card.Description, card.Status, card.Position, card.UpdatedAt));
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] CreateCardDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var c = await _context.Cards.FindAsync(id);
            if (c == null) return NotFound();

            c.ListId = dto.ListId;
            c.Title = dto.Title;
            c.Description = dto.Description;
            c.Status = dto.Status;
            c.Position = dto.Position;
            c.UpdatedAt = DateTime.Now;

            await _context.SaveChangesAsync();
            await _cache.DeleteAsync($"card:{id}");
            return NoContent();
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var c = await _context.Cards.FindAsync(id);
            if (c == null) return NotFound();

            _context.Cards.Remove(c);
            await _context.SaveChangesAsync();

            await _cache.DeleteAsync($"card:{id}");
            return NoContent();
        }
    }
}
