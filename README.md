# NewsSnap

Multilingual news in 60-second snaps: one story, every source, your language.

> Galgotias University · .NET Full Stack capstone · Build, Understand, Defend

## Contents

- [The problem](#the-problem)
- [What you will build](#what-you-will-build)
- [Why not just ask a chatbot?](#why-not-just-ask-a-chatbot)
- [AI in this project](#ai-in-this-project)
- [Tech stack](#tech-stack)
- [Quick start](#quick-start)
- [Solution structure](#solution-structure)
- [Your pod's variant](#your-pods-variant)
- [Explore ideas](#explore-ideas)
- [Documents](#documents)
- [Course coverage](#course-coverage)

---

## The problem

- Readers see the same story repeated across dozens of sources.
- Most coverage is in English.
- Readers have no quick way to get the gist in their own language.
- NewsSnap groups duplicate coverage into one story and writes a short summary in Indian languages.
- NewsSnap stores only the headline, link and a short extract. Every snap links to its sources.

## What you will build

- **Ingest:** A worker reads 15 to 25 public RSS feeds every 10 minutes. It cleans the HTML and tracks feed health.
- **One story, many sources:** Trained text models group duplicate articles into one story.
- **Snaps:** A 60 to 80 word summary per story, with a link to every source.
- **Languages:** Snaps in English, Hindi and one more Indian language.
- **Personal feed:** A recommender ranks stories for each reader. "Why am I seeing this?" shows the signals.
- **Ask the story:** Readers ask a question. The answer comes only from that story's stored articles.
- **Editor tools:** A moderation queue, source management and breaking-story alerts.

## Why not just ask a chatbot?

- A chatbot cannot watch 25 feeds every 10 minutes.
- A chatbot cannot remember which articles cover the same event.
- A chatbot cannot track what each reader liked or show the source of every sentence.
- In NewsSnap, workers and queues move articles through a pipeline.
- Trained models find duplicates and rank the feed.
- The LLM only writes and translates summaries. A check compares them with the sources.

---

## AI in this project

| Feature | Approach | Why this approach |
|---|---|---|
| Duplicate detection | Trained: ML.NET text features and cosine similarity | Fast, easy to explain, works offline |
| Story clustering | Trained: ML.NET K-Means on text features | Groups coverage of one event |
| Personal ranking | Trained: ML.NET matrix factorisation | A classic recommender on your own reading data |
| Summary and translation | AI call: LLM, checked against the source extracts | LLMs write and translate short text well |
| Ask the story | AI call: LLM answers only from the story's extracts | Grounded answers that name their sources |

- The LLM provider is a setting: Ollama (local and free), Azure OpenAI, OpenAI or a fake client.
- Tests and CI use the fake client. They need no key.
- Numbers come from the database or a trained model. The LLM never makes up a number.
- `AI_GUIDE.md` explains the models, the LLM calls and the AI-native UX rules.

## Tech stack

| Layer | Tools |
|---|---|
| Backend API | ASP.NET Core Web API on .NET 10 (LTS), controllers, Razor admin pages |
| Data | SQL Server 2022, EF Core, migrations, views, stored procedures |
| Validation and errors | FluentValidation, ProblemDetails, global exception middleware |
| Auth | JWT access tokens, refresh tokens, role and resource policies |
| Logging | Serilog with correlation ids |
| Messaging | RabbitMQ |
| Gateway | YARP reverse proxy |
| Machine learning | ML.NET, Microsoft.Extensions.ML |
| LLM | Microsoft.Extensions.AI (`IChatClient`) |
| Feeds and HTML | System.ServiceModel.Syndication, AngleSharp, Polly |
| Real time | ASP.NET Core SignalR |
| PWA | Angular service worker |
| Frontend | Angular 22, TypeScript, RxJS, signals, Bootstrap 5 |
| Tests | xUnit, Moq, WebApplicationFactory, Testcontainers, Jasmine, Karma |
| Quality | dotnet format, SonarCloud or SonarQube, coverlet |
| DevOps | Docker, Docker Compose, GitHub Actions, GHCR, Kubernetes (kind or minikube) |
| Cloud (design only) | Azure |

---

## Quick start

```bash
git clone https://github.com/gu-code-dev/newssnap-pod-a.git
cd newssnap-pod-a
cp .env.example .env                    # set local passwords

docker compose --profile infra up -d    # SQL Server, RabbitMQ, Ollama
dotnet build
dotnet test

cd web/newssnap-web
npm ci
npx ng serve                            # http://localhost:4200
```

- The repo starts as a scaffold.
- Every project exists, builds and passes its first tests.
- The issues add the features, one milestone at a time.
- The Compose `full` profile works after you add the Dockerfiles.
- `DEVELOPMENT_GUIDE.md` has the full setup.

## Solution structure

```
NewsSnap.sln
src/
  NewsSnap.Domain/            entities, value objects, rules, events
  NewsSnap.Application/       services, DTOs, validators, interfaces
  NewsSnap.Infrastructure/    EF Core, repositories, RabbitMQ, ML and LLM clients
  NewsSnap.Api/               controllers, middleware, auth, Razor admin pages
  NewsSnap.PipelineWorker/ news pipeline worker (RSS ingest, clean-up, dedup)
  NewsSnap.Gateway/           YARP gateway
  NewsSnap.ML/                model input and output classes
  NewsSnap.ML.Trainer/        console app that trains and checks models
tools/NewsSnap.DataGen/       data importer and generator
tests/
  NewsSnap.UnitTests/
  NewsSnap.IntegrationTests/
web/newssnap-web/          Angular app
models/                  trained model files
data/                    sample data
deploy/k8s/              Kubernetes manifests
docs/                    plans, reviews and logs
```

---

## Your pod's variant

- This repository belongs to **Pod A**.
- Your variant: **Campus news**. University notices, club events and placement updates next to public news.
- The other pod builds **Fact-check mode** in its own repository.
- Both pods build the same core issues.

## Explore ideas

- **When:** Start only after faculty accept M6.
- **How many:** Pick at most two.

### Ideas

- Use local ONNX sentence embeddings for better duplicate detection.
- Show how different outlets framed one story.
- Read a daily audio briefing with the browser's speech API.
- Add regional-language feeds.

## Documents

| File | Use it for |
|---|---|
| `MILESTONES.md` | Key output, acceptance criteria and defense questions for each milestone |
| `POD_GUIDE.md` | Roles, ways of working, timeline and Q&A rules |
| `ISSUES_TRACKER.md` | All issues at a glance |
| `GITHUB_ISSUES.md` | Full text of each issue |
| `AI_GUIDE.md` | Trained models, LLM calls and AI-native UX rules |
| `CONTRIBUTING.md` | Branches, commits, PRs and coding rules |
| `DEVELOPMENT_GUIDE.md` | Setup and daily workflow |

## Course coverage

| Course modules | Where you use them |
|---|---|
| 1 to 2: C#, modern .NET | M1 domain model, data generator, async, LINQ, configuration |
| 3 to 4: Git, tooling | M1 branches, PR flow, CI, debugging exercises |
| 5: SQL | M2 schema, constraints, views, procedures, transactions, indexes |
| 6: ASP.NET Core, EF Core | M3 REST API, DTOs, versioning, concurrency, Razor admin |
| 7, 9, 10: Security, logging, SOLID | M4 JWT, policies, Serilog, patterns |
| 8: Testing | M4 onward, coverage gate in CI |
| 11 to 15: HTML, CSS, JS, TS, Angular | M6 Angular app and tests |
| 16 to 17: Integration, microservices | M7 end-to-end flow, PipelineWorker, gateway |
| 18: Docker, CI/CD, Kubernetes | M1 Compose and CI, M8 images, CD and Kubernetes |
| 19: Cloud | M8 cloud plan and cost |
| 20: OWASP | M4 and M8 security review, including the LLM Top 10 |
| 21: AI | M5 model training, M7 LLM features and AI-native UX |
| 22: Agile | Board, standups, PR reviews and retros |
