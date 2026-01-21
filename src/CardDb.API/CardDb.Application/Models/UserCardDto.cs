namespace CardDb.Application.Models;

public class UserCardDto
{
    public Guid Id { get; set; }
    public Guid CardId { get; set; }
    public Guid? CardSetId { get; set; }
    public Guid? CardPrintId { get; set; }
    public int Quantity { get; set; }
    public string CardName { get; set; } = string.Empty;
    public string? CardSetName { get; set; }
    public string? CardRarity { get; set; }
}
