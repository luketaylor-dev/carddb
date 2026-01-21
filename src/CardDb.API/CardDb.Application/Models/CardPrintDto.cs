namespace CardDb.Application.Models;

public class CardPrintDto
{
    public Guid Id { get; set; }
    public Guid CardSetId { get; set; }
    public string SetName { get; set; } = string.Empty;
    public string SetCode { get; set; } = string.Empty;
    public string? Rarity { get; set; }
    public string? RarityCode { get; set; }
    public decimal? Price { get; set; }
}
