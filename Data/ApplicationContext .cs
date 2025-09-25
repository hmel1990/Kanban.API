using Kanban.API.Models;
using Microsoft.EntityFrameworkCore;

namespace Kanban.API.Data
{
    public class ApplicationContext : DbContext
    {
        public DbSet<Board> Boards { get; set; } = null!;
        public DbSet<BoardList> Lists { get; set; } = null!;
        public DbSet<Card> Cards { get; set; } = null!;

        public ApplicationContext(DbContextOptions<ApplicationContext> opts) : base(opts) { }
    }

}
