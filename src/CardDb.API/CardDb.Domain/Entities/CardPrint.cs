namespace CardDb.Domain.Entities;

public class CardPrint
{
    public Guid Id { get; set; }
    public Guid CardId { get; set; }
    public Guid CardSetId { get; set; }
    public string? Rarity { get; set; }
    public string? RarityCode { get; set; }
    public decimal? Price { get; set; }

    public Card Card { get; set; } = null!;
    public CardSet CardSet { get; set; } = null!;
}
