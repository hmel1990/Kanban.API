namespace Kanban.API.Dtos
{
    public record ListDto(Guid Id, Guid BoardId, string Title, int Position);

    public class CreateListDto
    {
        public Guid BoardId { get; set; }
        public string Title { get; set; } = string.Empty;
        public int Position { get; set; } = 0;
    }

    public class UpdateListDto
    {
        public string Title { get; set; } = string.Empty;
        public int Position { get; set; } = 0;
    }

}
