using System.ComponentModel.DataAnnotations;

namespace Kanban.API.Dtos
{
    public record CardDto(
        Guid Id,
        Guid ListId,
        string Title,
        string? Description,
        string? Status,
        int Position,
        DateTime UpdatedAt
    );

    public class CreateCardDto
    {
        [Required]
        public Guid ListId { get; set; }

        public string Title { get; set; } = string.Empty;

        public string? Description { get; set; }

        public string? Status { get; set; }

        public int Position { get; set; } = 0;
    }
}
