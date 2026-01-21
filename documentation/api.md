# API Endpoints

Base URL defaults to `http://localhost:5121` (configure via `NEXT_PUBLIC_API_BASE_URL`).

## Auth

- `POST /auth/register`
- `POST /auth/login`

Both return a JWT token used for authenticated requests.

## Cards

- `GET /cards/lookup?name={name}`
- `GET /cards/lookup?id={externalId}`

Returns a cached or freshly fetched card response with card set prints.

## Card Sets

- `GET /card-sets`

Returns all cached sets currently stored.

## User Cards

- `GET /users/me/cards` (requires Bearer token)
- `POST /users/me/cards` (requires Bearer token)

Request body:

```json
{
  "cardId": "guid",
  "cardSetId": "guid | null",
  "quantity": 1
}
```
