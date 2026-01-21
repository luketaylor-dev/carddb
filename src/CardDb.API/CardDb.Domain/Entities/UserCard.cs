namespace CardDb.Domain.Entities;

public class UserCard
{
    public Guid Id { get; set; }
    public string UserId { get; set; } = string.Empty;
    public Guid CardId { get; set; }
    public Guid? CardSetId { get; set; }
    public Guid? CardPrintId { get; set; }
    public int Quantity { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }

    public Card Card { get; set; } = null!;
    public CardSet? CardSet { get; set; }
    public CardPrint? CardPrint { get; set; }
}
