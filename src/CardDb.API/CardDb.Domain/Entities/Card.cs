using CardDb.Domain.Enums;

namespace CardDb.Domain.Entities;

public class Card
{
    public Guid Id { get; set; }
    public GameType GameType { get; set; }
    public string Name { get; set; } = string.Empty;
    public string ExternalId { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string? ImageUrl { get; set; }
    public string? SourceUrl { get; set; }
    public DateTimeOffset? LastFetchedAt { get; set; }
    public DateTimeOffset? NextRefreshAt { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }

    public YugiohCardDetail? YugiohDetails { get; set; }
    public ICollection<CardPrint> Prints { get; set; } = new List<CardPrint>();
}
