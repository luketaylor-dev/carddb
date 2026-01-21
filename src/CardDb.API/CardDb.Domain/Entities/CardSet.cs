using CardDb.Domain.Enums;

namespace CardDb.Domain.Entities;

public class CardSet
{
    public Guid Id { get; set; }
    public GameType GameType { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public DateTimeOffset? ReleaseDate { get; set; }

    public ICollection<CardPrint> Prints { get; set; } = new List<CardPrint>();
}
