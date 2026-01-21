using System.Text.Json.Serialization;

namespace CardDb.Infrastructure.External.Ygoprodeck;

public class YgoprodeckCardResponse
{
    [JsonPropertyName("data")]
    public List<YgoprodeckCard> Data { get; set; } = new();
}

public class YgoprodeckCard
{
    [JsonPropertyName("id")]
    public long Id { get; set; }

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("type")]
    public string Type { get; set; } = string.Empty;

    [JsonPropertyName("frameType")]
    public string FrameType { get; set; } = string.Empty;

    [JsonPropertyName("desc")]
    public string Description { get; set; } = string.Empty;

    [JsonPropertyName("race")]
    public string Race { get; set; } = string.Empty;

    [JsonPropertyName("attribute")]
    public string? Attribute { get; set; }

    [JsonPropertyName("level")]
    public int? Level { get; set; }

    [JsonPropertyName("rank")]
    public int? Rank { get; set; }

    [JsonPropertyName("atk")]
    public int? Atk { get; set; }

    [JsonPropertyName("def")]
    public int? Def { get; set; }

    [JsonPropertyName("linkval")]
    public int? Link { get; set; }

    [JsonPropertyName("linkmarkers")]
    public List<string>? LinkMarkers { get; set; }

    [JsonPropertyName("scale")]
    public int? Scale { get; set; }

    [JsonPropertyName("archetype")]
    public string? Archetype { get; set; }

    [JsonPropertyName("ygoprodeck_url")]
    public string? SourceUrl { get; set; }

    [JsonPropertyName("card_sets")]
    public List<YgoprodeckCardSet>? CardSets { get; set; }

    [JsonPropertyName("card_images")]
    public List<YgoprodeckCardImage>? CardImages { get; set; }
}

public class YgoprodeckCardSet
{
    [JsonPropertyName("set_name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("set_code")]
    public string Code { get; set; } = string.Empty;

    [JsonPropertyName("set_rarity")]
    public string? Rarity { get; set; }

    [JsonPropertyName("set_rarity_code")]
    public string? RarityCode { get; set; }

    [JsonPropertyName("set_price")]
    public string? Price { get; set; }
}

public class YgoprodeckCardImage
{
    [JsonPropertyName("image_url")]
    public string ImageUrl { get; set; } = string.Empty;
}
