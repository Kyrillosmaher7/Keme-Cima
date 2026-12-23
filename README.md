<div align="center">

# 🎬 KEME-CIMA

### Discover Egyptian and world cinema, television and documentaries with AI

![.NET](https://img.shields.io/badge/.NET-8%20%2F%2010-512BD4?logo=dotnet&logoColor=white)
![React](https://img.shields.io/badge/React-18-61DAFB?logo=react&logoColor=black)
![TypeScript](https://img.shields.io/badge/TypeScript-5-3178C6?logo=typescript&logoColor=white)
![SQL Server](https://img.shields.io/badge/SQL%20Server-EF%20Core%208-CC2927?logo=microsoftsqlserver&logoColor=white)
![Qdrant](https://img.shields.io/badge/Qdrant-Vector%20DB-DC244C)
![ONNX](https://img.shields.io/badge/ONNX%20Runtime-multilingual--e5-005CED?logo=onnx&logoColor=white)
![Redis](https://img.shields.io/badge/Redis-Cache-DC382D?logo=redis&logoColor=white)

[✨ AI features](#-ai-features) · [🏗️ Architecture](#️-architecture) · [🚀 Quick start](#-quick-start) · [🔌 API](#-ai-api)

</div>

---

## ✨ AI features

| | Feature | What you get |
|---|---|---|
| 🔍 | **Semantic search** | Search by meaning, in Arabic or English, not just by title |
| 🧬 | **Similar content** | "More like this" for any movie, series or documentary |
| 🎯 | **Hybrid recommendations** | A home feed ranked from your own ratings and activity |
| 🏺 | **TUT, the AI film guide** | Type or speak your mood and get matching titles |

### 🔍 Semantic search

Ask for **“a film about artificial intelligence”** or **“عايز فيلم عن الذكاء الاصطناعي”**. The query and the catalog are compared as meanings.

```mermaid
flowchart LR
    Q["Your words"] --> E["multilingual-e5-base<br/>(ONNX, in process)"]
    E -->|768-d vector| V[("Qdrant<br/>cosine similarity")]
    V -->|ranked ids| S[("SQL Server")]
    S --> R["Matching titles"]
```

- The embedding model runs inside the API, so no external AI service is called.
- Text is encoded with the E5 `query:` and `passage:` prefixes.
- A background worker indexes catalog content into Qdrant.

### 🧬 Similar content

Each title has a vector in Qdrant. Its nearest neighbours are returned in similarity order, and the results are cached.

### 🎯 Hybrid recommendation system

```mermaid
flowchart TB
    subgraph Signals
        X["⭐ Explicit: ratings"]
        I["👀 Implicit: clicks, watched,<br/>watchlist, favorites"]
    end
    X --> MF["Matrix factorization (SGD)"]
    I --> ALS["Implicit ALS"]
    X -. liked titles .-> ALS
    P["🔥 Popularity"] --> H
    MF --> H{"Hybrid ranker"}
    ALS --> H
    H --> F["Recommended for you"]
```

| Behaviour | How it works |
|---|---|
| Blend | Up to 60% implicit, 30% explicit and 10% popularity, normalized by the signals available |
| New visitors | Popular and well-rated titles |
| Dislikes | A rating below 3 never counts as interest |
| No repeats | Rated, saved and watched titles are left out |
| Freshness | Retrains at startup and every 30 minutes; your latest activity is read on each request |

### 🏺 TUT, your AI guide

A 3D golden-mask companion that turns a typed or spoken request into a grid of film cards using semantic search, then offers more like the one you pick.

---

## 🎞️ Platform features

- Movies, series with episodes, documentaries, cast and crew, awards and genres
- Server-side filtering, search and paging
- Ratings and reviews, favorites, watchlist and watch history
- Email and Facebook sign-in, password reset and token refresh
- Arabic (RTL) and English, dark and light themes

## 🏗️ Architecture

```mermaid
flowchart LR
    UI["React SPA"] -->|REST + JWT| API["ASP.NET Core API"]
    API --> APP["Application"] --> DOM["Domain"]
    API --> INF["Infrastructure"]
    INF --> APP
    INF --> SQL[("SQL Server")]
    INF --> RED[("Redis")]
    INF --> QD[("Qdrant")]
    INF --> CL["Cloudinary"]
```

| Layer | Responsibility |
|---|---|
| `API` | Controllers, authentication, Swagger |
| `Application` | Use-case contracts, DTOs, validation, recommendation algorithms |
| `Domain` | Entities and repository interfaces |
| `Infrastructure` | EF Core, services, vector search, caching, background workers |
| `Frontend` | React, Vite, TanStack Query, Zustand, Tailwind CSS |

## 🚀 Quick start

### Requirements

.NET 10 SDK, Node.js with npm, SQL Server, Redis, Qdrant, and a Cloudinary account.

### 1. Add the embedding model

Get the ONNX model and tokenizer for [`intfloat/multilingual-e5-base`](https://huggingface.co/intfloat/multilingual-e5-base) and place them here:

```text
EyeScenceApp.Infrastructure/Models/multilingual-e5-base/
├── model.onnx
└── sentencepiece.bpe.model
```

### 2. Configure the backend

Keep secrets out of source control. Use user secrets or environment variables:

```bash
cd EyeScenceApp.API
dotnet user-secrets init
dotnet user-secrets set "ConnectionStrings:default" "<sql-server>"
dotnet user-secrets set "ConnectionStrings:Redis" "<redis>"
dotnet user-secrets set "QdrantOptions:Endpoint" "<qdrant-url>"
dotnet user-secrets set "QdrantOptions:ApiKey" "<qdrant-key>"
dotnet user-secrets set "JwtSettings:Key" "<long-random-key>"
```

Cloudinary, email and Facebook settings follow the same pattern.

### 3. Run the backend

From the solution folder:

```bash
dotnet ef database update -p EyeScenceApp.Infrastructure/EyeScenceApp.Infrastructure.csproj -s EyeScenceApp.API
dotnet run --project EyeScenceApp.API
```

The API listens on `http://localhost:5076`, with Swagger at `/swagger`.

### 4. Run the frontend

From the `Frontend` folder:

```bash
echo "VITE_API_HOST=http://localhost:5076" > .env.local
npm install
npm run dev
```

Open `http://localhost:5173`.

## 🔌 AI API

All routes are under `/EyeSceneAPI`.

| Method | Route | Purpose | Sign-in |
|---|---|---|---|
| `GET` | `/DigitalContents/semantic-search?query=…` | Search by meaning | See Swagger |
| `GET` | `/DigitalContents/{id}/similar` | Similar titles | See Swagger |
| `GET` | `/DigitalContents/for-user?pageNumber=1&pageSize=20` | Personal recommendations | Required |
| `POST` | `/digital-content/{id}/track-click` | Record a title visit | Required |

## 🧪 Testing

```bash
dotnet test EyeScenceApp.Tests      # backend
cd Frontend && npm run typecheck && npm test && npm run build
```

## 📦 Deployment

The frontend ships with a Dockerfile, Kubernetes manifests and an Azure VM guide. See `Frontend/docs/DEPLOYMENT.md` and `Frontend/docs/AZURE_VM.md`.

---

<div align="center">

**KEME-CIMA** · Stories from the land of Kemet 🏺

</div>
