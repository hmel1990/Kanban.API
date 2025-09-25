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
    public class BoardsController : ControllerBase
    {
        private readonly ApplicationContext _context;
        private readonly RedisCacheService _cache;
        private readonly ILogger<BoardsController> _logger;
        private static readonly TimeSpan CacheTtl = TimeSpan.FromSeconds(60);

        public BoardsController(ApplicationContext context, RedisCacheService cache, ILogger<BoardsController> logger)
        {
            _context = context;
            _cache = cache;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var boards = await _context.Boards.ToListAsync();
            return Ok(boards.Select(b => new BoardDto(b.Id, b.Title, b.Description)));
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> Get(Guid id)
        {
            string key = $"board:{id}";
            var cached = await _cache.GetAsync<BoardDto>(key);
            if (cached != null)
            {
                _logger.LogInformation("Boards - Get: Returned from cache");
                return Ok(cached);
            }

            var b = await _context.Boards.FindAsync(id);
            if (b == null) return NotFound();
            var dto = new BoardDto(b.Id, b.Title, b.Description);
            await _cache.SetAsync(key, dto, CacheTtl);
            _logger.LogInformation("Boards - Get: Returned from DB. Saved to cache.");
            return Ok(dto);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateBoardDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            var board = new Board { Id = Guid.NewGuid(), Title = dto.Title, Description = dto.Description };
            _context.Boards.Add(board);
            await _context.SaveChangesAsync();

            await _cache.DeleteAsync($"board:{board.Id}");
            return CreatedAtAction(nameof(Get), new { id = board.Id }, new BoardDto(board.Id, board.Title, board.Description));
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateBoardDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var b = await _context.Boards.FindAsync(id);
            if (b == null) return NotFound();
            b.Title = dto.Title;
            b.Description = dto.Description;
            await _context.SaveChangesAsync();
            await _cache.DeleteAsync($"board:{id}");
            return NoContent();
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var b = await _context.Boards.FindAsync(id);
            if (b == null) return NotFound();
            _context.Boards.Remove(b);
            await _context.SaveChangesAsync();

            await _cache.DeleteAsync($"board:{id}");
            return NoContent();
        }
    }
}