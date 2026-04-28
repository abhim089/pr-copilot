# PR Copilot — AI GitHub Helper

> An open-source AI assistant for **nonprofits, student groups, civic-tech teams, and small open-source projects**.  
> Powered by **NVIDIA Nemotron-3-Super** · Built with **Angular 19** · **.NET 10 Web API** · **Docker**

---

## What It Does

PR Copilot reads your GitHub issues, PRs, and docs — then helps your team:

| Feature | What it does |
|---|---|
| 🏷️ **Issue Triage** | Classifies type, assigns priority, suggests labels, detects duplicates |
| 🐛 **Bug Reproduction** | Extracts steps-to-reproduce, expected/actual behavior, root cause hypotheses |
| 📂 **Codebase Grounding** | Maps issues to relevant files and modules using repo context |
| 🔍 **PR Review** | Evaluates completeness, edge cases, risks, and breaking changes |
| 🤝 **Contributor Guide** | Generates step-by-step onboarding for new contributors |
| 📋 **Release Notes** | Drafts changelogs from merged PRs — grouped by Features, Fixes, Breaking Changes |
| 🚀 **Newcomer Onboarding** | Creates beginner-friendly contribution guides tailored to a specific issue |

All responses follow the rules defined in `GEMINI.md` — never hallucinating APIs, never making destructive suggestions, always grounded in real context.

---

## Quick Start

### Prerequisites
- [Docker Desktop](https://www.docker.com/products/docker-desktop/)
- A free [NVIDIA API key](https://build.nvidia.com) *(for Nemotron-Super)*

### 1. Configure environment

```bash
cp .env.example .env
```

Edit `.env` and add your keys:

```env
NVIDIA_API_KEY=nvapi-xxxxxxxxxxxxxxxxxxxx
GITHUB_TOKEN=ghp_xxxxxxxxxxxxxxxxxxxx   # optional — needed for private repos
```

> **Get your NVIDIA key free** at [build.nvidia.com](https://build.nvidia.com) — Nemotron-Super is available on the free tier.

### 2. Run

```bash
docker compose up --build
```

| Service | URL |
|---|---|
| **Angular UI** | http://localhost |
| **API Swagger** | http://localhost:5001/swagger |

---

## Local Development (without Docker)

### Backend — .NET 10 API

```bash
cd backend
export DOTNET_CLI_HOME="$HOME"          # macOS only
dotnet run
# API runs on http://localhost:5000
# Swagger at http://localhost:5000/swagger
```

### Frontend — Angular 19

```bash
cd frontend
npm install
npm start
# UI at http://localhost:4200
# Automatically proxies /api → http://localhost:5000
```

---

## API Reference

All endpoints: `POST` · `Content-Type: application/json`

| Endpoint | Body | Description |
|---|---|---|
| `POST /api/triage` | `{ text, repoUrl?, issueNumber? }` | Issue triage with type, priority, labels |
| `POST /api/bug` | `{ text, repoUrl?, issueNumber? }` | Bug reproduction steps |
| `POST /api/codebase` | `{ text, repoUrl?, fileTree? }` | File/module mapping |
| `POST /api/pr` | `{ text, repoUrl?, prNumber? }` | PR review |
| `POST /api/contributor` | `{ text, repoUrl? }` | Contribution guide |
| `POST /api/release-notes` | `{ repoUrl?, since?, text? }` | Changelog from merged PRs |
| `POST /api/onboarding` | `{ text, repoUrl?, issueNumber? }` | Newcomer onboarding guide |

**Standard response shape:**
```json
{
  "summary": "...",
  "analysis": "...",
  "recommendations": "...",
  "confidence": "high | medium | low",
  "confidenceReason": "...",
  "metadata": {}
}
```

> When `repoUrl` and `issueNumber`/`prNumber` are provided, the backend fetches live context from the GitHub API before calling Nemotron-Super — no copy-paste needed.

---

## Architecture

```
Browser (http://localhost)
        │
        ▼
   nginx:80  ───────────────────────────────┐
        │  Static Angular SPA               │  Proxy /api/*
        │  (7 lazy-loaded routes)           ▼
        │                         .NET 10 API :5000
        │                         (7 controllers)
        └──────── HTTP /api/* ──────────────┤
                                            │
                               ┌────────────┴───────────────┐
                      NvidiaLlmService               SafetyGuardService
                  nvidia/nemotron-3-super-120b-a12b   (blocks hallucinations)
                  integrate.api.nvidia.com/v1
                               │
                      GitHubService
                      api.github.com
                      (issues, PRs, README, diffs)
```

### Project Structure

```
/PR Copilot/
├── .env                        ← Your API keys (gitignored)
├── .env.example                ← Template to copy
├── .gitignore
├── docker-compose.yml
├── CLAUDE.md                   ← Claude instruction file (mirrors GEMINI.md)
├── README.md
│
├── backend/                    ← ASP.NET Core .NET 10
│   ├── Dockerfile
│   ├── PRCopilot.API.csproj
│   ├── Program.cs
│   ├── Controllers/
│   │   └── Controllers.cs      ← 7 API controllers
│   ├── Models/
│   │   └── Models.cs
│   └── Services/
│       ├── NvidiaLlmService.cs ← Nemotron-Super client
│       ├── GitHubService.cs    ← GitHub REST API client
│       ├── TriageService.cs
│       ├── BugService.cs
│       ├── OtherServices.cs    ← Codebase, PrReview, Contributor
│       ├── ReleaseNotesService.cs
│       ├── OnboardingService.cs
│       └── SafetyGuardService.cs
│
└── frontend/                   ← Angular 19
    ├── Dockerfile
    ├── nginx.conf              ← SPA fallback + /api proxy
    ├── proxy.conf.json         ← Dev proxy (npm start only)
    └── src/app/
        ├── core/
        │   ├── models.ts
        │   └── services/       ← 7 Angular services
        ├── features/
        │   ├── issue-triage/
        │   ├── bug-reproduction/
        │   ├── codebase-grounding/
        │   ├── pr-review/
        │   ├── contributor-guide/
        │   ├── release-notes/  ← NEW
        │   └── onboarding/     ← NEW
        └── shared/components/
            ├── sidebar/
            └── response-panel/ ← Renders markdown from LLM
```

---

## AI Model

This project uses **NVIDIA Nemotron-3-Super** (`nvidia/nemotron-3-super-120b-a12b`) via the [NVIDIA NIM](https://build.nvidia.com) OpenAI-compatible API.

NVIDIA highlights this model specifically for:
- ✅ Coding tasks
- ✅ Planning and reasoning
- ✅ Tool calling
- ✅ Collaborative-agent workloads

The backend calls `https://integrate.api.nvidia.com/v1/chat/completions` with a system prompt derived from `GEMINI.md`, ensuring all responses follow the same safety and quality rules.

---

## Safety Rules

All AI responses are post-processed by `SafetyGuardService` which enforces:
- **No hallucinations** — never invents APIs, files, or functions
- **Uncertainty flagging** — downgrades confidence when language is uncertain
- **No destructive suggestions** — blocks commands like `rm -rf`, `DROP TABLE`

These rules are derived from `GEMINI.md` (at `~/.gemini/GEMINI.md`) and mirrored in `CLAUDE.md`.

---

## Contributing

This project itself is a great first open-source contribution! Use the **Newcomer Onboarding** feature to generate your own guide:

1. Open http://localhost after running `docker compose up --build`
2. Go to **Onboarding** in the sidebar
3. Paste the issue you want to work on
4. Get a step-by-step guide tailored to this codebase

---

*Built for nonprofits, student groups, civic-tech teams, and small open-source projects.*
