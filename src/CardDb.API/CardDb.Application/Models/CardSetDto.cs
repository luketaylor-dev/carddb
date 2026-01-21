using CardDb.Domain.Enums;

namespace CardDb.Application.Models;

public class CardSetDto
{
    public Guid Id { get; set; }
    public GameType GameType { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public DateTimeOffset? ReleaseDate { get; set; }
}
