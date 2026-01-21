# Yu-Gi-Oh! Card Data Notes

This project uses YGOPRODeck's public API for card data. The fields below are based on the API responses for card lookups.

## Core fields used

- `name`, `id` (passcode), `type`, `frameType`
- `desc` (card text)
- Monster attributes: `race`, `attribute`, `level`, `rank`, `atk`, `def`
- Link monsters: `linkval`, `linkmarkers`
- Pendulum: `scale`
- `archetype` (if provided)
- `card_sets` (set name/code/rarity/price)

These map to `Card`, `YugiohCardDetail`, `CardSet`, and `CardPrint` in the domain model.
