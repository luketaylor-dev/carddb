# CardDb

CardDb is a clean-architecture .NET + Next.js app for tracking trading card collections.

## Quickstart

### 1. Start PostgreSQL

```bash
docker-compose up -d
```

### 2. Run the API

```bash
cd src/CardDb.API/CardDb.API
dotnet run
```

API will run on `http://localhost:5121` (see `launchSettings.json`).

### 3. Run the frontend

```bash
cd src/CardDb.App
pnpm dev
```

### Environment

Frontend base URL:

```
NEXT_PUBLIC_API_BASE_URL=http://localhost:5121
```

## Documentation

- `documentation/architecture.md`
- `documentation/api.md`
