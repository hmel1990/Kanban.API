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
    public class ListsController : ControllerBase
    {
        private readonly ApplicationContext _context;
        private readonly RedisCacheService _cache;
        private readonly ILogger<ListsController> _logger;
        private static readonly TimeSpan CacheTtl = TimeSpan.FromSeconds(60);

        public ListsController(ApplicationContext context, RedisCacheService cache, ILogger<ListsController> logger)
        {
            _context = context;
            _cache = cache;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var lists = await _context.Lists.ToListAsync();
            return Ok(lists.Select(l => new ListDto(l.Id, l.BoardId, l.Title, l.Position)));
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> Get(Guid id)
        {
            string key = $"list:{id}";
            var cached = await _cache.GetAsync<ListDto>(key);
            if (cached != null)
            {
                _logger.LogInformation("Lists - Get: Returned from cache");
                return Ok(cached);
            }

            var l = await _context.Lists.FindAsync(id);
            if (l == null) return NotFound();
            var dto = new ListDto(l.Id, l.BoardId, l.Title, l.Position);

            await _cache.SetAsync(key, dto, CacheTtl);
            _logger.LogInformation("Lists - Get: Returned from DB. Saved to cache.");
            return Ok(dto);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateListDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var list = new BoardList
            {
                Id = Guid.NewGuid(),
                BoardId = dto.BoardId,
                Title = dto.Title,
                Position = dto.Position
            };

            _context.Lists.Add(list);
            await _context.SaveChangesAsync();

            await _cache.DeleteAsync($"list:{list.Id}");
            return CreatedAtAction(nameof(Get), new { id = list.Id },
                new ListDto(list.Id, list.BoardId, list.Title, list.Position));
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateListDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var l = await _context.Lists.FindAsync(id);
            if (l == null) return NotFound();

            l.Title = dto.Title;
            l.Position = dto.Position;

            await _context.SaveChangesAsync();
            await _cache.DeleteAsync($"list:{id}");
            return NoContent();
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var l = await _context.Lists.FindAsync(id);
            if (l == null) return NotFound();

            _context.Lists.Remove(l);
            await _context.SaveChangesAsync();

            await _cache.DeleteAsync($"list:{id}");
            return NoContent();
        }
    }
}
