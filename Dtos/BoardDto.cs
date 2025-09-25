using System.ComponentModel.DataAnnotations;

namespace Kanban.API.Dtos
{
    public record BoardDto(Guid Id, string Title, string? Description);

    public class CreateBoardDto
    {
        [Required]
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
    }

    public class UpdateBoardDto
    {
        [Required]
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
    }

}
