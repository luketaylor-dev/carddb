using CardDb.Domain.Enums;

namespace CardDb.Application.Models;

public class CardDetailsDto
{
    public Guid Id { get; set; }
    public GameType GameType { get; set; }
    public string Name { get; set; } = string.Empty;
    public string ExternalId { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string? ImageUrl { get; set; }
    public string? SourceUrl { get; set; }
    public YugiohCardDetailDto? YugiohDetails { get; set; }
    public IReadOnlyList<CardPrintDto> Prints { get; set; } = Array.Empty<CardPrintDto>();
}
