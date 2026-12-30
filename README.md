# NewsSnap

Multilingual news in 60-second snaps: one story, every source, your language.

> Galgotias University · .NET Full Stack capstone · Build, Understand, Defend

## Contents

- [Start here](#start-here)
- [Words you will see](#words-you-will-see)
- [The problem](#the-problem)
- [What you will build](#what-you-will-build)
- [The final demo as a story](#the-final-demo-as-a-story)
- [Why not just ask a chatbot?](#why-not-just-ask-a-chatbot)
- [The big picture](#the-big-picture)
- [One request, step by step](#one-request-step-by-step)
- [AI in this project](#ai-in-this-project)
- [Tech stack](#tech-stack)
- [Your first day](#your-first-day)
- [Solution structure](#solution-structure)
- [How you work on an issue](#how-you-work-on-an-issue)
- [The road: 8 milestones](#the-road-8-milestones)
- [Your pod's variant](#your-pods-variant)
- [Explore ideas](#explore-ideas)
- [Documents](#documents)
- [Course coverage](#course-coverage)

---

## Start here

- This repo holds your pod's capstone project: **NewsSnap**.
- Your pod builds it in 8 milestones, about one week each.
- Read this README first. It explains the words, the parts and your first day.
- Then read `POD_GUIDE.md` for roles and `CONTRIBUTING.md` for the PR rules.
- Then open issue #1 with your whole pod.

## Words you will see

- The word **project** has two meanings here. The table keeps them apart.

| Word | What it means | In this repo |
|---|---|---|
| Capstone project | The whole product your pod builds in 8 milestones | NewsSnap |
| Repo (repository) | The GitHub folder that holds all code, docs and issues | `newssnap-pod-a` |
| Pod | Your team of 4 or 5 students. The pod shares this repo | Pod A |
| Solution | One `.sln` file that lists every .NET project | `NewsSnap.sln` |
| .NET project | One folder with a `.csproj` file. It builds one part of the system | `src/NewsSnap.Api` |
| Layer | A group of .NET projects with one job, such as rules or database | Domain, Application, Infrastructure, Api |
| Issue | One task with a why, steps, files, tests and a done list | #1 to #38 |
| Milestone | A group of issues for one week, with a Q&A at the end | M1 to M8 |
| Branch | Your own line of work. It keeps `dev` safe until review | `feature/issue-4-domain-model` |
| PR (pull request) | Your request to merge a branch into `dev` | Opened on GitHub |
| CI | GitHub Actions builds and tests every PR | The green or red check |
| Maintainer | The person who reviews and merges PRs | Faculty, later a student co-maintainer too |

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

## The final demo as a story

- At the end, your pod shows the panel this story:

1. The worker ingests a fresh batch.
2. Three outlets' articles on one event become one story.
3. The snap appears in Hindi with every source linked.
4. A reader swipes, and the feed adapts.
5. "Why am I seeing this?" explains a card.
6. A breaking story arrives live.
7. A hostile article fails to take over the summariser.

## Why not just ask a chatbot?

- A chatbot cannot watch 25 feeds every 10 minutes.
- A chatbot cannot remember which articles cover the same event.
- A chatbot cannot track what each reader liked or show the source of every sentence.
- In NewsSnap, workers and queues move articles through a pipeline.
- Trained models find duplicates and rank the feed.
- The LLM only writes and translates summaries. A check compares them with the sources.

---

## The big picture

```mermaid
flowchart LR
  U0(["Reader"]) --> Web
  U1(["Editor"]) --> Web
  U2(["Admin"]) --> Web
  Web["Angular web app"] --> GW["YARP gateway"]
  GW --> Api["NewsSnap.Api"]
  GW --> Svc["NewsSnap.PipelineWorker"]
  Api --> SQL[("SQL Server")]
  Api -- events --> MQ[["RabbitMQ"]] --> Svc
  Svc --> SQL2[("PipelineWorker database")]
  Api --> ML["trained ML.NET models"]
  Api --> LLM["LLM through IChatClient"]
```

- **Users** (Reader, Editor, Admin) open the Angular app in a browser.
- **The gateway** is the one front door. It sends each call to the right service.
- **NewsSnap.Api** holds most features. It saves data in SQL Server.
- **NewsSnap.PipelineWorker** is a separate service. It gets events through RabbitMQ.
- **Trained models** give numbers. **The LLM** helps only with words.

## One request, step by step

- This is the main path through the system. The end-to-end issue builds it.

1. The user starts at the feed page.
2. The call reaches `FeedController`.
3. The feed service runs the rules.
4. EF Core and SQL Server save the change.
5. The answer goes back to the swipe cards.

```mermaid
sequenceDiagram
  participant U as Reader
  participant W as the feed page
  participant A as FeedController
  participant S as the feed service
  participant D as EF Core and SQL Server
  U->>W: fill and submit
  W->>A: HTTP call with JWT
  A->>S: call the use case
  S->>D: save
  D-->>S: saved
  S-->>A: result
  A-->>W: 201 Created
  W-->>U: show the result
```

## AI in this project

| Feature | Approach | Why this approach |
|---|---|---|
| Duplicate detection | Trained: ML.NET text features and cosine similarity | Fast, easy to explain, works offline |
| Story clustering | Trained: ML.NET K-Means on text features | Groups coverage of one event |
| Personal ranking | Trained: ML.NET matrix factorisation | A classic recommender on your own reading data |
| Summary and translation | AI call: LLM, checked against the source extracts | LLMs write and translate short text well |
| Ask the story | AI call: LLM answers only from the story's extracts | Grounded answers that name their sources |

- **Trained model:** you train it on data with ML.NET. It gives numbers, ranges and labels.
- **LLM call:** a language model turns words into fields or writes a sentence.
- The LLM provider is a setting: Ollama (local and free), Azure OpenAI, OpenAI or a fake client.
- Tests and CI use the fake client. They need no key.
- Numbers come from the database or a trained model. The LLM never makes up a number.
- `AI_GUIDE.md` explains the models, the LLM calls and the AI-native UX rules.

```mermaid
flowchart LR
  Q{"What does the feature need?"} -- a number or a label --> M["trained ML.NET model"]
  Q -- words --> L["LLM call"] --> C["your code checks the reply"]
```

## Tech stack

| Layer | Tools | What it does for you |
|---|---|---|
| Backend API | ASP.NET Core Web API on .NET 10 (LTS), controllers, Razor admin pages | Answers every request from the app |
| Data | SQL Server 2022, EF Core, migrations, views, stored procedures | Stores data and keeps it correct |
| Validation and errors | FluentValidation, ProblemDetails, global exception middleware | Rejects bad input with clear messages |
| Auth | JWT access tokens, refresh tokens, role and resource policies | Knows who you are and what you may do |
| Logging | Serilog with correlation ids | Records what happened, so you can find bugs |
| Messaging | RabbitMQ | Carries messages between services |
| Gateway | YARP reverse proxy | One front door for all services |
| Machine learning | ML.NET, Microsoft.Extensions.ML | Trains and runs your own models in C# |
| LLM | Microsoft.Extensions.AI (`IChatClient`) | Calls a language model for words, never numbers |
| Feeds and HTML | System.ServiceModel.Syndication, AngleSharp, Polly | Extra tool for this project |
| Real time | ASP.NET Core SignalR | Extra tool for this project |
| PWA | Angular service worker | Extra tool for this project |
| Frontend | Angular 22, TypeScript, RxJS, signals, Bootstrap 5 | The screens users see on phone and laptop |
| Tests | xUnit, Moq, WebApplicationFactory, Testcontainers, Jasmine, Karma | Prove the code works, on every PR |
| Quality | dotnet format, SonarCloud or SonarQube, coverlet | Check style, coverage and risky code |
| DevOps | Docker, Docker Compose, GitHub Actions, GHCR, Kubernetes (kind or minikube) | Build, ship and run the system the same way everywhere |
| Cloud (design only) | Azure | Where the system would run for real users |

---

## Your first day

1. **Install the tools**
   - Git, the .NET 10 SDK, Node.js 22 LTS and Docker Desktop.
   - Check with `dotnet --version`, `node --version` and `docker --version`.
2. **Get the code**
   - Run the clone commands below.
   - You should see the solution file and the `src` folder.
3. **Create your settings**
   - Copy `.env.example` to `.env`.
   - `.env` holds local passwords. Git never commits it.
4. **Start the databases**
   - Docker starts SQL Server, RabbitMQ and Ollama.
   - Wait until `docker compose ps` shows `healthy`.
5. **Build and test**
   - `dotnet build` should end with `0 Warning(s)` and `0 Error(s)`.
   - `dotnet test` should show every test as passed.
6. **Run the API**
   - Open http://localhost:5080/swagger.
   - You should see the Swagger page.
7. **Run the web app**
   - Open http://localhost:4200.
   - You should see the Angular start page.
8. **Pick your first issue**
   - Open the Issues tab. Start with #1 as a pod.
   - Read `CONTRIBUTING.md` before your first PR.

```bash
git clone https://github.com/gu-code-dev/newssnap-pod-a.git
cd newssnap-pod-a
cp .env.example .env                    # set local passwords

docker compose --profile infra up -d    # SQL Server, RabbitMQ, Ollama
docker compose ps                       # wait for "healthy"
dotnet build                            # expect 0 warnings, 0 errors
dotnet test                             # expect all tests passed

dotnet run --project src/NewsSnap.Api        # terminal 1: http://localhost:5080/swagger

cd web/newssnap-web                       # terminal 2
npm ci
npx ng serve                            # http://localhost:4200
```

- The repo starts as a scaffold.
- Every .NET project exists, builds and passes its first tests.
- The issues add the features, one milestone at a time.
- The Compose `full` profile works after you add the Dockerfiles.
- `DEVELOPMENT_GUIDE.md` has the full setup and fixes for common problems.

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

- Each folder under `src/`, `tests/` and `tools/` is one **.NET project** with a `.csproj` file.
- The table shows the job of each one and what it may reference.

| .NET project | Its job | What goes inside | May reference |
|---|---|---|---|
| `NewsSnap.Domain` | The business rules | Entities, value objects, enums, rules, events | Nothing |
| `NewsSnap.Application` | The use cases | Services, DTOs, validators, interfaces | Domain |
| `NewsSnap.Infrastructure` | Talks to the outside world | EF Core, repositories, RabbitMQ, ML and LLM clients | Application, ML |
| `NewsSnap.Api` | Answers HTTP requests | Controllers, middleware, auth, Razor admin pages | Application, Infrastructure |
| `NewsSnap.PipelineWorker` | News pipeline worker (rss ingest, clean-up, dedup) | Message handlers, its own DbContext | Domain |
| `NewsSnap.Gateway` | The single front door | YARP routes and clusters | Nothing |
| `NewsSnap.ML` | Model input and output shapes | Input and output classes | Nothing |
| `NewsSnap.ML.Trainer` | Trains and checks the models | Training commands, metrics, the quality gate | ML |
| `NewsSnap.DataGen` | Makes and imports data | Import and generate commands | Domain |
| `NewsSnap.UnitTests` | Fast tests with no database | xUnit and Moq tests | Domain, Application, PipelineWorker |
| `NewsSnap.IntegrationTests` | Tests with a real API and database | WebApplicationFactory and Testcontainers tests | Api |

```mermaid
flowchart TB
  Api["NewsSnap.Api"] --> App["NewsSnap.Application"]
  Api --> Infra["NewsSnap.Infrastructure"]
  Infra --> App
  App --> Dom["NewsSnap.Domain"]
  Infra --> MLp["NewsSnap.ML"]
  Trainer["NewsSnap.ML.Trainer"] --> MLp
  Svc["NewsSnap.PipelineWorker"] --> Dom
```

- Arrows point from the user to the used .NET project.
- `NewsSnap.Domain` has no arrows out. It must stay free of EF Core, HTTP and other .NET projects.

---

## How you work on an issue

```mermaid
flowchart LR
  A["Pick an issue"] --> B["Create a branch from dev"]
  B --> C["Code + tests"] --> D["Run build, format, tests"]
  D --> E["Open a PR to dev"] --> F{"CI green?"}
  F -- no --> C
  F -- yes --> G["Maintainer reviews"] --> H{"Changes asked?"}
  H -- yes --> C
  H -- no --> I["Merge into dev"] --> J["Close the issue"]
```

1. Assign the issue to yourself on GitHub.
2. Create the branch named in the issue: `git switch dev && git pull && git switch -c <branch>`.
3. Write the code and the tests. Commit in small steps.
4. Run `dotnet build`, `dotnet format` and `dotnet test` before you push.
5. Open a PR to `dev`. Write `Closes #<number>` in the description.
6. Fix any red CI check and any review comment.
7. The maintainer merges. GitHub closes the issue.

## The road: 8 milestones

```mermaid
flowchart LR
  M1["M1 Scaffold"] --> M2["M2 Database"] --> M3["M3 REST API"] --> M4["M4 Security and tests"]
  M4 --> M5["M5 AI models"] --> M6["M6 Angular"] --> M7["M7 Integration and AI"] --> M8["M8 Production and demo"]
```

| Milestone | You build | You have at the end |
|---|---|---|
| M1 | Scaffold, Pipeline and Domain Model | A layered solution in Docker and CI, a news domain model and a live RSS worker. |
| M2 | Database Design and Data | A clean schema with full-text search and trending reports. |
| M3 | REST API | A documented feed API with cursor paging, search, interactions and source admin. |
| M4 | Security, Testing, Logging and Clean Code | A secure, tested and observable backend that passes the quality gate. |
| M5 | AI I - Train and Serve the Models | Duplicate detection, story clusters and a personal ranker, served and checked in CI. |
| M6 | Angular Front End | An installable Angular PWA with swipe cards, categories, search, bookmarks and languages. |
| M7 | Integration, Microservice and AI II | A queue-based pipeline, checked summaries and translations, live alerts and story Q&A. |
| M8 | Production Readiness and Demo | Images, CI/CD, local Kubernetes, a cloud plan, a security review and the final demo. |

- `MILESTONES.md` lists the acceptance criteria and defense questions for each milestone.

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

After setting the connection string, create the tables with dotnet ef database update --project src/NewsSnap.Infrastructure --startup-project src/NewsSnap.Api, then add the sources with dotnet run --project src/NewsSnap.Api -- --seed
