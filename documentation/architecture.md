# CardDb Architecture

## Overview

CardDb follows a clean architecture approach with a shared domain and a data provider abstraction, enabling multiple card games with minimal coupling.

### Projects

- `CardDb.Domain`: Entities, enums, and core domain rules.
- `CardDb.Application`: Interfaces and use-case services (lookup, collection).
- `CardDb.Infrastructure`: EF Core persistence, external API provider.
- `CardDb.API`: Web API, authentication, dependency injection.

## Data Flow

```mermaid
flowchart LR
  WebApp-->Api
  Api-->CardLookupService
  CardLookupService-->CardRepository
  CardLookupService-->CardProvider
  CardProvider-->YgoprodeckApi
  CardRepository-->Postgres
```

## Core Domain Model

- `Card`: Canonical card data (name, external id, description, cache timestamps).
- `YugiohCardDetail`: Yugioh-specific data (type, race, attribute, ATK/DEF, etc.).
- `CardSet`: Set metadata and code.
- `CardPrint`: Mapping between a card and a set print, with rarity + price.
- `UserCard`: Per-user ownership with quantity and set relationship.

## Cache Strategy

1. Lookup by name or id first checks local storage.
2. If `NextRefreshAt` is in the future, cached data is returned.
3. If stale, the external provider is called and the local store is updated.

The refresh window is configured via `CardCache:RefreshHours` in `appsettings.json`.
