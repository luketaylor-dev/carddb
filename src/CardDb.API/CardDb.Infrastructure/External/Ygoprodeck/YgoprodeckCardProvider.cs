using System.Globalization;
using System.Text.Json;
using CardDb.Application.Interfaces;
using CardDb.Application.Models;
using CardDb.Domain.Enums;
using Microsoft.Extensions.Options;

namespace CardDb.Infrastructure.External.Ygoprodeck;

public class YgoprodeckCardProvider : ICardProvider
{
    private readonly HttpClient _httpClient;
    private readonly YgoprodeckOptions _options;

    public YgoprodeckCardProvider(HttpClient httpClient, IOptions<YgoprodeckOptions> options)
    {
        _httpClient = httpClient;
        _options = options.Value;
    }

    public Task<CardProviderResult?> FetchByNameAsync(string name, CancellationToken cancellationToken)
    {
        var url = $"{_options.BaseUrl}/cardinfo.php?name={Uri.EscapeDataString(name)}";
        return FetchAsync(url, cancellationToken);
    }

    public Task<CardProviderResult?> FetchByExternalIdAsync(string externalId, CancellationToken cancellationToken)
    {
        var url = $"{_options.BaseUrl}/cardinfo.php?id={Uri.EscapeDataString(externalId)}";
        return FetchAsync(url, cancellationToken);
    }

    private async Task<CardProviderResult?> FetchAsync(string url, CancellationToken cancellationToken)
    {
        var payload = await _httpClient.GetStringAsync(url, cancellationToken);
        var response = JsonSerializer.Deserialize<YgoprodeckCardResponse>(payload);
        var card = response?.Data.FirstOrDefault();
        if (card is null)
        {
            return null;
        }

        var imageUrl = card.CardImages?.FirstOrDefault()?.ImageUrl;
        if (string.IsNullOrWhiteSpace(imageUrl))
        {
            imageUrl = TryReadImageUrl(payload);
        }

        var result = new CardProviderResult
        {
            GameType = GameType.Yugioh,
            Name = card.Name,
            ExternalId = card.Id.ToString(CultureInfo.InvariantCulture),
            Description = card.Description,
            ImageUrl = imageUrl,
            SourceUrl = card.SourceUrl,
            YugiohDetails = new YugiohCardDetailDto
            {
                Type = card.Type,
                FrameType = card.FrameType,
                Race = card.Race,
                Attribute = card.Attribute,
                Level = card.Level,
                Rank = card.Rank,
                Atk = card.Atk,
                Def = card.Def,
                Link = card.Link,
                LinkMarkers = card.LinkMarkers is null ? null : string.Join(",", card.LinkMarkers),
                Scale = card.Scale,
                Archetype = card.Archetype
            }
        };

        if (card.CardSets is not null)
        {
            foreach (var set in card.CardSets)
            {
                result.CardSets.Add(new CardSetDto
                {
                    Id = Guid.Empty,
                    GameType = GameType.Yugioh,
                    Name = set.Name,
                    Code = set.Code
                });

                result.Prints.Add(new CardPrintDto
                {
                    CardSetId = Guid.Empty,
                    SetName = set.Name,
                    SetCode = set.Code,
                    Rarity = set.Rarity,
                    RarityCode = set.RarityCode,
                    Price = ParsePrice(set.Price)
                });
            }
        }

        return result;
    }

    private static string? TryReadImageUrl(string payload)
    {
        try
        {
            using var document = JsonDocument.Parse(payload);
            var data = document.RootElement.GetProperty("data");
            if (data.GetArrayLength() == 0)
            {
                return null;
            }

            var card = data[0];
            if (!card.TryGetProperty("card_images", out var images) || images.GetArrayLength() == 0)
            {
                return null;
            }

            var firstImage = images[0];
            return firstImage.TryGetProperty("image_url", out var imageUrl)
                ? imageUrl.GetString()
                : null;
        }
        catch (JsonException)
        {
            return null;
        }
    }

    private static decimal? ParsePrice(string? raw)
    {
        if (string.IsNullOrWhiteSpace(raw))
        {
            return null;
        }

        return decimal.TryParse(raw, NumberStyles.Any, CultureInfo.InvariantCulture, out var price)
            ? price
            : null;
    }
}
