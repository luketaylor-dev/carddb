namespace CardDb.Domain.Entities;

public class YugiohCardDetail
{
    public Guid CardId { get; set; }
    public string Type { get; set; } = string.Empty;
    public string FrameType { get; set; } = string.Empty;
    public string Race { get; set; } = string.Empty;
    public string? Attribute { get; set; }
    public int? Level { get; set; }
    public int? Rank { get; set; }
    public int? Atk { get; set; }
    public int? Def { get; set; }
    public int? Link { get; set; }
    public string? LinkMarkers { get; set; }
    public int? Scale { get; set; }
    public string? Archetype { get; set; }

    public Card Card { get; set; } = null!;
}
