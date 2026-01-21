using CardDb.Domain.Enums;

namespace CardDb.Application.Models;

public class CardProviderResult
{
    public GameType GameType { get; set; }
    public string Name { get; set; } = string.Empty;
    public string ExternalId { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string? ImageUrl { get; set; }
    public string? SourceUrl { get; set; }
    public YugiohCardDetailDto? YugiohDetails { get; set; }
    public List<CardSetDto> CardSets { get; set; } = new();
    public List<CardPrintDto> Prints { get; set; } = new();
}
