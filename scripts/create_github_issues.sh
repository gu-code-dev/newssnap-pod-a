#!/usr/bin/env bash
# NewsSnap - create labels, milestones and all issues for one pod
# Requires: gh CLI signed in (gh auth login) with write access to the repo.
# Uses only `gh api` REST calls. Safe to re-run: it skips labels, milestones and issues that already exist.
# Usage: bash scripts/create_github_issues.sh <owner/repo>   (pod A by default)
set -euo pipefail
REPO="${1:?usage: $0 <owner/repo> [A|B]}"
POD="${2:-A}"

# Labels (an existing label is left as is)
gh api "repos/$REPO/labels" -f name="agile" -f color="c5def5" >/dev/null 2>&1 || true
gh api "repos/$REPO/labels" -f name="ai" -f color="fbca04" >/dev/null 2>&1 || true
gh api "repos/$REPO/labels" -f name="api" -f color="0e8a16" >/dev/null 2>&1 || true
gh api "repos/$REPO/labels" -f name="cd" -f color="c5def5" >/dev/null 2>&1 || true
gh api "repos/$REPO/labels" -f name="ci" -f color="c5def5" >/dev/null 2>&1 || true
gh api "repos/$REPO/labels" -f name="cloud" -f color="c5def5" >/dev/null 2>&1 || true
gh api "repos/$REPO/labels" -f name="data" -f color="c5def5" >/dev/null 2>&1 || true
gh api "repos/$REPO/labels" -f name="db" -f color="006b75" >/dev/null 2>&1 || true
gh api "repos/$REPO/labels" -f name="design" -f color="c5def5" >/dev/null 2>&1 || true
gh api "repos/$REPO/labels" -f name="docker" -f color="c5def5" >/dev/null 2>&1 || true
gh api "repos/$REPO/labels" -f name="docs" -f color="c5def5" >/dev/null 2>&1 || true
gh api "repos/$REPO/labels" -f name="domain" -f color="c5def5" >/dev/null 2>&1 || true
gh api "repos/$REPO/labels" -f name="frontend" -f color="1d76db" >/dev/null 2>&1 || true
gh api "repos/$REPO/labels" -f name="infra" -f color="c5def5" >/dev/null 2>&1 || true
gh api "repos/$REPO/labels" -f name="integration" -f color="c5def5" >/dev/null 2>&1 || true
gh api "repos/$REPO/labels" -f name="k8s" -f color="c5def5" >/dev/null 2>&1 || true
gh api "repos/$REPO/labels" -f name="llm" -f color="fbca04" >/dev/null 2>&1 || true
gh api "repos/$REPO/labels" -f name="logging" -f color="c5def5" >/dev/null 2>&1 || true
gh api "repos/$REPO/labels" -f name="m1" -f color="1f6feb" >/dev/null 2>&1 || true
gh api "repos/$REPO/labels" -f name="m2" -f color="1f6feb" >/dev/null 2>&1 || true
gh api "repos/$REPO/labels" -f name="m3" -f color="1f6feb" >/dev/null 2>&1 || true
gh api "repos/$REPO/labels" -f name="m4" -f color="1f6feb" >/dev/null 2>&1 || true
gh api "repos/$REPO/labels" -f name="m5" -f color="1f6feb" >/dev/null 2>&1 || true
gh api "repos/$REPO/labels" -f name="m6" -f color="1f6feb" >/dev/null 2>&1 || true
gh api "repos/$REPO/labels" -f name="m7" -f color="1f6feb" >/dev/null 2>&1 || true
gh api "repos/$REPO/labels" -f name="m8" -f color="1f6feb" >/dev/null 2>&1 || true
gh api "repos/$REPO/labels" -f name="microservices" -f color="c5def5" >/dev/null 2>&1 || true
gh api "repos/$REPO/labels" -f name="ml" -f color="fbca04" >/dev/null 2>&1 || true
gh api "repos/$REPO/labels" -f name="mvc" -f color="c5def5" >/dev/null 2>&1 || true
gh api "repos/$REPO/labels" -f name="quality" -f color="c5def5" >/dev/null 2>&1 || true
gh api "repos/$REPO/labels" -f name="security" -f color="b60205" >/dev/null 2>&1 || true
gh api "repos/$REPO/labels" -f name="testing" -f color="c5def5" >/dev/null 2>&1 || true
gh api "repos/$REPO/labels" -f name="variant-a" -f color="5319e7" >/dev/null 2>&1 || true

# Milestones
gh api "repos/$REPO/milestones" -f title="M1: Scaffold, Pipeline and Domain Model" >/dev/null 2>&1 || true
gh api "repos/$REPO/milestones" -f title="M2: Database Design and Data" >/dev/null 2>&1 || true
gh api "repos/$REPO/milestones" -f title="M3: REST API" >/dev/null 2>&1 || true
gh api "repos/$REPO/milestones" -f title="M4: Security, Testing, Logging and Clean Code" >/dev/null 2>&1 || true
gh api "repos/$REPO/milestones" -f title="M5: AI I - Train and Serve the Models" >/dev/null 2>&1 || true
gh api "repos/$REPO/milestones" -f title="M6: Angular Front End" >/dev/null 2>&1 || true
gh api "repos/$REPO/milestones" -f title="M7: Integration, Microservice and AI II" >/dev/null 2>&1 || true
gh api "repos/$REPO/milestones" -f title="M8: Production Readiness and Demo" >/dev/null 2>&1 || true

# Look up milestone numbers and existing issue titles once.
# Plain strings, not associative arrays, so the script also runs on the bash 3.2 of macOS.
MS_LIST=$(gh api "repos/$REPO/milestones?state=all&per_page=100" --jq '.[] | "\(.number)\t\(.title)"')
EXISTING=""
for page in 1 2 3; do
  EXISTING+=$(gh api "repos/$REPO/issues?state=all&per_page=100&page=$page" --jq '.[] | select(.pull_request == null) | .title')$'\n'
done

create_issue() {
  local num="$1" title="$2" milestone="$3" labels="$4"
  local full="Issue $num - $title"
  local body ms l ls try
  body=$(cat)
  if printf '%s\n' "$EXISTING" | grep -Fxq -- "$full"; then echo "Skipping #$num (already exists)"; return; fi
  ms=$(printf '%s\n' "$MS_LIST" | awk -F'\t' -v t="$milestone" '$2 == t { print $1; exit }')
  if [ -z "$ms" ]; then echo "Milestone not found: $milestone" >&2; exit 1; fi
  local args=(-f "title=$full" -F "milestone=$ms" -F "body=@-")
  IFS=',' read -ra ls <<< "$labels"
  for l in "${ls[@]}"; do args+=(-f "labels[]=$l"); done
  echo "Creating #$num: $title"
  for try in 1 2 3; do
    if printf '%s\n' "$body" | gh api "repos/$REPO/issues" "${args[@]}" >/dev/null; then sleep 1; return; fi
    echo "GitHub refused the request. Waiting 60 seconds, then trying again ($try of 3)." >&2
    sleep 60
  done
  echo "Stopped at #$num. Run the script again later. It skips the issues that exist." >&2
  exit 1
}

create_issue 1 "Complete the solution scaffold, branch rules and README" "M1: Scaffold, Pipeline and Domain Model" "m1,infra" <<'BODY'
- **Milestone:** M1: Scaffold, Pipeline and Domain Model
- **Course modules:** 3, 4
- **Branch:** `feature/issue-1-scaffold`
- **Depends on:** nothing. You can start now.

## Why

- Clear layers and Git rules let the whole pod work in parallel.

## What to build

- [ ] Check the layers and project references in `NewsSnap.sln`.
- [ ] Make sure the Domain project references nothing.
- [ ] Keep `Directory.Build.props` and `.editorconfig`. Fix every warning.
- [ ] Check the branch rules on `main` and `dev`. The publish script set them: a PR, one approval and green CI.
- [ ] Each member clones the repo, builds it and runs the tests.
- [ ] Check the README quick start on a clean machine.

## Files to create or update

- `NewsSnap.sln`: the solution file that lists every project
- `Directory.Build.props`: shared build settings for every project
- `.editorconfig`: code style rules that `dotnet format` checks
- `README.md`: the project overview and quick start

## How this fits the project

- Every other issue starts from this structure.
- A broken layer rule spreads to every later issue.
- Later issues that need this work:
  - #2 Add the API Dockerfile and complete Docker Compose
  - #3 Make CI the gatekeeper for every PR
  - #4 Build the domain model for sources, articles, stories and snaps
  - #5 Build the RSS ingest worker and the reader simulator

## How to test

**Step 1: Run the checks**

```bash
git clone https://github.com/gu-code-dev/newssnap-pod-a.git
cd newssnap-pod-a
dotnet build
dotnet test
dotnet format --verify-no-changes
dotnet list src/NewsSnap.Domain reference
dotnet list src/NewsSnap.Domain package
```

**Step 2: Check the result**

- `dotnet build` ends with `0 Warning(s)` and `0 Error(s)`.
- Both `dotnet list` commands show no references.
- A direct push to `main` fails. The branch rules ask for a PR.

## Hints

- See every project with `dotnet sln list`.
- Only the course lead can change branch rules. Ask them if a rule blocks your work.
- `CONTRIBUTING.md` lists the branch and commit message rules.
- Ask the maintainer to review your first PR together with you.

## Done when

- [ ] `dotnet build` shows zero warnings.
- [ ] The Domain project has no package or project references.
- [ ] Every member has built the repo (screenshot in the PR).
- [ ] CI passes, and the maintainer merges the PR into `dev`.
- [ ] You can explain every line in Q&A.
BODY
create_issue 2 "Add the API Dockerfile and complete Docker Compose" "M1: Scaffold, Pipeline and Domain Model" "m1,infra,docker" <<'BODY'
- **Milestone:** M1: Scaffold, Pipeline and Domain Model
- **Course modules:** 18
- **Branch:** `feature/issue-2-docker-compose`
- **Depends on:** #1

## Why

- One command gives everyone the same databases and message broker.

## What to build

- [ ] Write a multi-stage Dockerfile for `NewsSnap.Api`.
- [ ] Use two stages:
  - the sdk image to build and publish
  - the aspnet image to run, as a non-root user
- [ ] Check the `infra` profile in `docker-compose.yml` (SQL Server, RabbitMQ, Ollama).
- [ ] Add volumes and health checks.
- [ ] Document every variable in `.env.example`. Keep `.env` out of Git.
- [ ] Add `.dockerignore` for bin, obj and node_modules.

## Files to create or update

- `src/NewsSnap.Api/Dockerfile`: the multi-stage Dockerfile for the API
- `docker-compose.yml`: every container, with the `infra` and `full` profiles
- `.dockerignore`: files that Docker must not copy into an image
- `.env.example`: every setting with a safe sample value

## How this fits the project

- Every issue that needs a database uses this setup.
- M8 builds on the same Dockerfile.
- Later issues that need this work:
  - #6 Design the schema with EF Core migrations, full-text search and seed data

## How to test

**Step 1: Run the checks**

```bash
cp -n .env.example .env
docker compose --profile infra up -d
docker compose ps
docker build -f src/NewsSnap.Api/Dockerfile -t newssnap-api .
docker run --rm -d -p 8081:8080 --name newssnap-api-test newssnap-api
docker exec newssnap-api-test whoami
curl http://localhost:8081/health/live
docker stop newssnap-api-test
```

**Step 2: Check the result**

- `docker compose ps` shows `healthy` for sqlserver and rabbitmq.
- `whoami` prints `app`, not `root`.
- The health call returns `Healthy`.

## Hints

- Add `USER $APP_UID` to the final stage. The .NET images define this user.
- Copy the `.csproj` files and run `dotnet restore` first. Docker then caches the restore step.
- Read a container's logs with `docker compose logs -f sqlserver`.
- Start again from zero with `docker compose down -v`. This deletes the database volume.

## Done when

- [ ] All databases report healthy.
- [ ] The API image runs as a non-root user.
- [ ] No compose or Docker file holds a secret.
- [ ] CI passes, and the maintainer merges the PR into `dev`.
- [ ] You can explain every line in Q&A.
BODY
create_issue 3 "Make CI the gatekeeper for every PR" "M1: Scaffold, Pipeline and Domain Model" "m1,infra,ci" <<'BODY'
- **Milestone:** M1: Scaffold, Pipeline and Domain Model
- **Course modules:** 18, 8
- **Branch:** `feature/issue-3-ci-gatekeeper`
- **Depends on:** #1

## Why

- CI catches broken builds, bad formatting and failing tests before review.

## What to build

- [ ] Check that `.github/workflows/ci.yml` runs on PRs to `dev` and `main`.
- [ ] Check that the branch rules require the `backend` and `frontend` checks.
- [ ] Install angular-eslint with `ng add angular-eslint`. Then add `ng lint` to CI.
- [ ] Upload test results as artifacts. Show them in the run summary.

## Files to create or update

- `.github/workflows/ci.yml`: the CI pipeline that runs on every PR

## How this fits the project

- From now on, every PR passes CI before review.
- Later issues add more jobs to this workflow.
- Later issues that need this work:
  - #21 Turn on the model quality gate in CI

## How to test

**Step 1: Run the checks**

```bash
git switch -c test/ci-check
printf 'class   Bad{ }\n' > src/NewsSnap.Api/Bad.cs
git add . && git commit -m "test: break formatting"
git push -u origin test/ci-check
# Open a PR to dev. Watch the checks fail.
git rm src/NewsSnap.Api/Bad.cs && git commit -m "test: fix formatting" && git push
cd web/newssnap-web && npx ng lint
```

**Step 2: Check the result**

- The PR shows a red CI check for the bad file.
- The check turns green after the fix.
- GitHub blocks the merge until the check passes.
- Close the test PR and delete the branch.

## Hints

- Run the CI commands on your laptop before you push: `dotnet format` and `dotnet test`.
- Open a failed run in the Actions tab. Then open the failed step to read its log.
- Keep job names stable. Branch rules match required checks by name.

## Done when

- [ ] CI runs on every PR to `dev`.
- [ ] A format or lint error fails the run.
- [ ] The run summary shows the test results.
- [ ] CI passes, and the maintainer merges the PR into `dev`.
- [ ] You can explain every line in Q&A.
BODY
create_issue 4 "Build the domain model for sources, articles, stories and snaps" "M1: Scaffold, Pipeline and Domain Model" "m1,domain" <<'BODY'
- **Milestone:** M1: Scaffold, Pipeline and Domain Model
- **Course modules:** 1, 2, 10
- **Branch:** `feature/issue-4-domain-model`
- **Depends on:** #1

## Why

- A clean model of the news makes every later stage simpler.

## What to build

- [ ] Add the entities Source, Article, Story, Snap, Category, Reader and Interaction.
- [ ] Add the enums SourceHealth and StoryStatus.
- [ ] Write a `NormalisedHeadline` value object that handles case, punctuation and spaces.
- [ ] Let a Story group articles and list its sources.
- [ ] Let a Snap hold its language and text.
- [ ] Add `FeedUnavailableException` and `DuplicateArticleException`.
- [ ] Add the events `ArticleIngested` and `StoryReady`.
- [ ] Write at least 15 xUnit tests. Use `[Theory]` for normalising and story rules.

## Files to create or update

- `src/NewsSnap.Domain/**`: entities, value objects, rules and events
- `tests/NewsSnap.UnitTests/Domain/**`: unit tests for the domain rules

## How this fits the project

- The API, the database and the UI all rely on these rules.
- A bug here spreads everywhere.
- Later issues that need this work:
  - #6 Design the schema with EF Core migrations, full-text search and seed data

## How to test

**Step 1: Run the checks**

```bash
dotnet test --filter Domain
```

**Step 2: Check the result**

- All tests pass.

## Hints

- Keep setters private. Change state only through methods that check the rules.
- Use a `record` for each value object.
- Name tests like `PlaceOrder_WhenClosed_Throws`. The name then tells the rule.
- Write the failing test first. Then make it pass.

## Done when

- [ ] Normalising works for Hindi and English text.
- [ ] A story never holds two articles with the same link.
- [ ] CI passes, and the maintainer merges the PR into `dev`.
- [ ] You can explain every line in Q&A.
BODY
create_issue 5 "Build the RSS ingest worker and the reader simulator" "M1: Scaffold, Pipeline and Domain Model" "m1,data" <<'BODY'
- **Milestone:** M1: Scaffold, Pipeline and Domain Model
- **Course modules:** 2, 1
- **Branch:** `feature/issue-5-rss-ingest-worker`
- **Depends on:** #1

## Why

- The pipeline needs real articles from day one.
- The recommender needs reader behaviour.

## What to build

- [ ] List 15 to 25 public RSS feeds in `config/sources.json`: name, URL, language and category.
- [ ] Read each feed every 10 minutes in PipelineWorker with `PeriodicTimer`.
- [ ] Parse feeds with System.ServiceModel.Syndication. Clean HTML with AngleSharp.
- [ ] Store the headline, link, time and an extract of up to 300 characters.
- [ ] Add the command `DataGen readers --seed 42` for simulated readers and interactions.
- [ ] Export article pairs to `data/pairs.csv` for labelling.

## Files to create or update

- `src/NewsSnap.PipelineWorker/**`: the PipelineWorker service
- `tools/NewsSnap.DataGen/**`: the data generator and import commands
- `config/sources.json`: the list of sources

## How this fits the project

- The seed data and the M5 models read this data.
- Bad data gives bad models.
- Later issues that need this work:
  - #18 Train duplicate detection and story clustering
  - #19 Train the personal ranking model

## How to test

**Step 1: Run the checks**

```bash
dotnet run --project src/NewsSnap.PipelineWorker
```

**Step 2: Check the result**

- The command ends with no errors and prints a summary.

## Hints

- Pass the seed to `new Random(seed)`. The same seed then gives the same data.
- Read big files line by line with `File.ReadLines`. Do not load the whole file.
- Commit only a small sample file. Keep generated data out of Git.

## Done when

- [ ] The database never stores scripts or styles.
- [ ] The same seed gives the same readers.
- [ ] CI passes, and the maintainer merges the PR into `dev`.
- [ ] You can explain every line in Q&A.
BODY
create_issue 6 "Design the schema with EF Core migrations, full-text search and seed data" "M2: Database Design and Data" "m2,db" <<'BODY'
- **Milestone:** M2: Database Design and Data
- **Course modules:** 5, 6
- **Branch:** `feature/issue-6-schema`
- **Depends on:** #4, #2

## Why

- The feed, search and recommender all depend on a sound schema.

## What to build

- [ ] Add a DbContext with Fluent API configurations for every table.
- [ ] Add a unique index on the article link.
- [ ] Add a full-text catalog and index on the headline and extract.
- [ ] Use (ReaderId, StoryId, Kind) as the key for interactions.
- [ ] Add the first migration and seed the sources.

## Files to create or update

- `src/NewsSnap.Infrastructure/Persistence/**`: the DbContext, table settings and migrations
- `docs/er-diagram.png`: the database diagram

## How this fits the project

- Every endpoint, report and model reads these tables.
- A late schema change touches many files.
- Later issues that need this work:
  - #7 Write trending and feed health views
  - #8 Add retention and batch clean-up
  - #9 Build the feed API with cursor paging and full-text search

## How to test

**Step 1: Start what you need**

```bash
cp -n .env.example .env              # first time only
docker compose --profile infra up -d
docker compose ps                     # wait until sqlserver shows healthy
dotnet ef database update --project src/NewsSnap.Infrastructure --startup-project src/NewsSnap.Api
```

**Step 2: Run the checks**

```bash
dotnet ef migrations add InitialCreate --project src/NewsSnap.Infrastructure --startup-project src/NewsSnap.Api
dotnet ef database update --project src/NewsSnap.Infrastructure --startup-project src/NewsSnap.Api
set -a; . ./.env; set +a
docker compose exec sqlserver /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -P "$MSSQL_SA_PASSWORD" -C -d "$DB_NAME" -Q "SELECT name FROM sys.tables ORDER BY name"
```

**Step 3: Check the result**

- The table list shows every entity.

## Hints

- Put each table's settings in its own `IEntityTypeConfiguration<T>` class.
- Add a migration: `dotnet ef migrations add InitialCreate --project src/NewsSnap.Infrastructure --startup-project src/NewsSnap.Api`.
- Read the SQL before you apply it: `dotnet ef migrations script`.
- Remove a migration that you have not pushed: `dotnet ef migrations remove`.

## Done when

- [ ] The database rejects a duplicate link.
- [ ] The migration runs on an empty database.
- [ ] CI passes, and the maintainer merges the PR into `dev`.
- [ ] You can explain every line in Q&A.
BODY
create_issue 7 "Write trending and feed health views" "M2: Database Design and Data" "m2,db" <<'BODY'
- **Milestone:** M2: Database Design and Data
- **Course modules:** 5
- **Branch:** `feature/issue-7-trending`
- **Depends on:** #6

## Why

- Editors need to see what is trending and which feeds fail.

## What to build

- [ ] Add the view `vw_TrendingStories`: sources and reads in the last 6 hours.
- [ ] Add feed health counters: last success, failures in a row, items per day.
- [ ] Add the procedure `sp_ReaderTopCategories(@ReaderId)`.
- [ ] Save the query plans in `docs/query-plans.md`.

## Files to create or update

- `src/NewsSnap.Infrastructure/Persistence/Migrations/**`: EF Core migrations
- `docs/query-plans.md`: query plans before and after indexing

## How this fits the project

- Reports and dashboards read these objects.
- The same numbers then appear on every screen.

## How to test

**Step 1: Start what you need**

```bash
cp -n .env.example .env              # first time only
docker compose --profile infra up -d
docker compose ps                     # wait until sqlserver shows healthy
dotnet ef database update --project src/NewsSnap.Infrastructure --startup-project src/NewsSnap.Api
```

**Step 2: Run the checks**

```bash
set -a; . ./.env; set +a
docker compose exec sqlserver /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -P "$MSSQL_SA_PASSWORD" -C -d "$DB_NAME" -Q "SELECT name, type_desc FROM sys.objects WHERE type IN ('V','P','FN','IF','TF') ORDER BY name"
docker compose exec sqlserver /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -P "$MSSQL_SA_PASSWORD" -C -d "$DB_NAME" -Q "SELECT TOP 5 * FROM vw_TrendingStories"
```

**Step 3: Check the result**

- The list shows `sp_ReaderTopCategories`, `vw_TrendingStories`.
- Compare the view output with LINQ in a test.

## Hints

- Add views, procedures and functions with `migrationBuilder.Sql(...)` inside a migration.
- Drop them in the `Down` method, so the migration can roll back.
- See a query plan in SSMS, or run `SET SHOWPLAN_TEXT ON` before the query.

## Done when

- [ ] The results match LINQ.
- [ ] The plans show index seeks.
- [ ] CI passes, and the maintainer merges the PR into `dev`.
- [ ] You can explain every line in Q&A.
BODY
create_issue 8 "Add retention and batch clean-up" "M2: Database Design and Data" "m2,db" <<'BODY'
- **Milestone:** M2: Database Design and Data
- **Course modules:** 5, 2
- **Branch:** `feature/issue-8-retention`
- **Depends on:** #6

## Why

- We keep extracts only as long as we need them.
- Large deletes need care.

## What to build

- [ ] Delete extracts older than `RETENTION_DAYS` in batches of 1,000.
- [ ] Run each batch in its own transaction.
- [ ] Keep stories and links for history.
- [ ] Write an integration test with a seeded old batch.

## Files to create or update

- `src/NewsSnap.Application/Retention/**`: services, DTOs and validators for retention
- `tests/NewsSnap.IntegrationTests/RetentionTests.cs`: tests for retention

## How this fits the project

- This is the safe pattern for every multi-step write in the project.

## How to test

**Step 1: Start what you need**

- Docker must run. The tests start SQL Server in a container.

**Step 2: Run the checks**

```bash
dotnet test --filter Retention
```

**Step 3: Check the result**

- All tests pass.

## Hints

- Use `await using var tx = await db.Database.BeginTransactionAsync(...)`.
- Call `tx.CommitAsync()` only after every step succeeds.
- Throw on purpose in a test to prove the rollback.

## Done when

- [ ] The job never locks a table for long.
- [ ] Links and stories stay.
- [ ] CI passes, and the maintainer merges the PR into `dev`.
- [ ] You can explain every line in Q&A.
BODY
create_issue 9 "Build the feed API with cursor paging and full-text search" "M3: REST API" "m3,api" <<'BODY'
- **Milestone:** M3: REST API
- **Course modules:** 6
- **Branch:** `feature/issue-9-feed-api`
- **Depends on:** #6

## Why

- The feed is the product.
- It must stay fast and stable while stories arrive.

## What to build

- [ ] Add `GET feed` with cursor paging and filters for category and language.
- [ ] Add `GET search` with `CONTAINSTABLE`.
- [ ] Add `GET stories/{id}` with sources and snaps.
- [ ] Use DTOs and FluentValidation. Return errors as ProblemDetails.

## Files to create or update

- `src/NewsSnap.Api/Controllers/FeedController.cs`: the feed endpoints
- `src/NewsSnap.Application/Feed/**`: services, DTOs and validators for feed

## How this fits the project

- This controller sets the pattern for every other endpoint.
- The Angular app calls it in M6.
- Later issues that need this work:
  - #10 Build like, bookmark and comment endpoints
  - #11 Build source admin with Razor pages and a versioned feed
  - #12 Document the API with OpenAPI and add Razor admin pages
  - #13 Add JWT authentication with refresh tokens and roles
  - #15 Add global error handling and structured logging
  - #31 [Pod A] Add campus news sources

## How to test

**Step 1: Start what you need**

```bash
cp -n .env.example .env              # first time only
docker compose --profile infra up -d
docker compose ps                     # wait until sqlserver shows healthy
dotnet ef database update --project src/NewsSnap.Infrastructure --startup-project src/NewsSnap.Api
dotnet run --project src/NewsSnap.Api       # terminal 1, keep it open
```

- The API runs on http://localhost:5080. Swagger is at http://localhost:5080/swagger.

**Step 2: Run the checks**

```bash
API=http://localhost:5080
curl -s "$API/openapi/v1.json" | jq -r '.paths | keys[]'   # list every endpoint
curl -s "$API/api/v1/feed" | jq   # change the path to match your endpoint
curl -i -X POST "$API/api/v1/feed" -H "Content-Type: application/json" -d '{}'   # expect 400 with field errors
```

**Step 3: Check the result**

- Page through the feed while the worker adds stories.

## Hints

- `[ApiController]` returns 400 for a bad model with no extra code.
- Return `CreatedAtAction(...)` from POST. It sets the Location header.
- Call `builder.Services.AddProblemDetails()` once in `Program.cs`.
- Never return an entity. Map it to a DTO in one place.

## Done when

- [ ] Pages show no duplicates and no gaps.
- [ ] Search ranks headline matches first.
- [ ] CI passes, and the maintainer merges the PR into `dev`.
- [ ] You can explain every line in Q&A.
BODY
create_issue 10 "Build like, bookmark and comment endpoints" "M3: REST API" "m3,api" <<'BODY'
- **Milestone:** M3: REST API
- **Course modules:** 6
- **Branch:** `feature/issue-10-like`
- **Depends on:** #9

## Why

- Interactions feed the recommender and build the community.

## What to build

- [ ] Add `POST` and `DELETE` for likes and bookmarks. Repeating a call changes nothing.
- [ ] Add comments with paging. Let editors remove comments.
- [ ] Record each interaction for the recommender.

## Files to create or update

- `src/NewsSnap.Api/Controllers/InteractionsController.cs`: the interactions endpoints
- `src/NewsSnap.Api/Controllers/CommentsController.cs`: the comments endpoints

## How this fits the project

- The Angular screens in M6 call these endpoints.
- Later features build on this flow.
- Later issues that need this work:
  - #17 Refactor the pipeline to SOLID patterns
  - #28 Split the pipeline into queue-based stages behind a YARP gateway

## How to test

**Step 1: Start what you need**

```bash
cp -n .env.example .env              # first time only
docker compose --profile infra up -d
docker compose ps                     # wait until sqlserver shows healthy
dotnet ef database update --project src/NewsSnap.Infrastructure --startup-project src/NewsSnap.Api
dotnet run --project src/NewsSnap.Api       # terminal 1, keep it open
```

- The API runs on http://localhost:5080. Swagger is at http://localhost:5080/swagger.

**Step 2: Run the checks**

```bash
API=http://localhost:5080
curl -s "$API/openapi/v1.json" | jq -r '.paths | keys[]'   # list every endpoint
```

**Step 3: Check the result**

- Like a story twice.
- Check the count.

## Hints

- `[ApiController]` returns 400 for a bad model with no extra code.
- Return `CreatedAtAction(...)` from POST. It sets the Location header.
- Call `builder.Services.AddProblemDetails()` once in `Program.cs`.
- Never return an entity. Map it to a DTO in one place.

## Done when

- [ ] A second like changes nothing.
- [ ] A removed comment disappears from every page.
- [ ] CI passes, and the maintainer merges the PR into `dev`.
- [ ] You can explain every line in Q&A.
BODY
create_issue 11 "Build source admin with Razor pages and a versioned feed" "M3: REST API" "m3,api,mvc" <<'BODY'
- **Milestone:** M3: REST API
- **Course modules:** 6
- **Branch:** `feature/issue-11-source-admin`
- **Depends on:** #9

## Why

- Editors manage sources without touching config files.

## What to build

- [ ] Add admin endpoints to add, pause and remove sources.
- [ ] Accept only http and https URLs. Reject private network addresses.
- [ ] Add Razor pages for the source list and feed health.
- [ ] Add feed v1 and v2. v2 adds the personal score and signals, filled in M5.

## Files to create or update

- `src/NewsSnap.Api/Controllers/SourcesController.cs`: the sources endpoints
- `src/NewsSnap.Api/Pages/Admin/**`: the Razor admin pages

## How this fits the project

- The Angular screens in M6 call these endpoints.
- Admin work starts here.

## How to test

**Step 1: Start what you need**

```bash
cp -n .env.example .env              # first time only
docker compose --profile infra up -d
docker compose ps                     # wait until sqlserver shows healthy
dotnet ef database update --project src/NewsSnap.Infrastructure --startup-project src/NewsSnap.Api
dotnet run --project src/NewsSnap.Api       # terminal 1, keep it open
```

- The API runs on http://localhost:5080. Swagger is at http://localhost:5080/swagger.

**Step 2: Run the checks**

```bash
API=http://localhost:5080
curl -s "$API/openapi/v1.json" | jq -r '.paths | keys[]'   # list every endpoint
```

**Step 3: Check the result**

- Try to add a feed with a localhost URL.

## Hints

- `[ApiController]` returns 400 for a bad model with no extra code.
- Return `CreatedAtAction(...)` from POST. It sets the Location header.
- Call `builder.Services.AddProblemDetails()` once in `Program.cs`.
- Never return an entity. Map it to a DTO in one place.

## Done when

- [ ] The API rejects private addresses.
- [ ] v1 responses stay the same after v2.
- [ ] CI passes, and the maintainer merges the PR into `dev`.
- [ ] You can explain every line in Q&A.
BODY
create_issue 12 "Document the API with OpenAPI and add Razor admin pages" "M3: REST API" "m3,api,mvc" <<'BODY'
- **Milestone:** M3: REST API
- **Course modules:** 6
- **Branch:** `feature/issue-12-openapi-admin-pages`
- **Depends on:** #9

## Why

- The API document is the contract for the Angular work.
- Admin pages practise MVC and Razor.

## What to build

- [ ] The starter code serves the OpenAPI document and Swagger UI. Complete the document.
- [ ] Add XML comments, request examples and error responses to every endpoint.
- [ ] Add Razor pages under `/admin` for:
  - sources and feed health
  - categories
  - moderation queue
- [ ] Use tag helpers, strongly typed models and validation.
- [ ] Add a shared layout and partial views.
- [ ] Show success messages with TempData.

## Files to create or update

- `src/NewsSnap.Api/Pages/Admin/**`: the Razor admin pages
- `src/NewsSnap.Api/Program.cs`: app start-up and service registration

## How this fits the project

- The OpenAPI document is the contract for the Angular work.
- Keep it up to date in every PR.

## How to test

**Step 1: Start what you need**

```bash
cp -n .env.example .env              # first time only
docker compose --profile infra up -d
docker compose ps                     # wait until sqlserver shows healthy
dotnet ef database update --project src/NewsSnap.Infrastructure --startup-project src/NewsSnap.Api
dotnet run --project src/NewsSnap.Api       # terminal 1, keep it open
```

- The API runs on http://localhost:5080. Swagger is at http://localhost:5080/swagger.

**Step 2: Run the checks**

```bash
API=http://localhost:5080
curl -s "$API/openapi/v1.json" | jq '.paths | keys'
# Open these pages in the browser:
#   http://localhost:5080/swagger
#   http://localhost:5080/admin
```

**Step 3: Check the result**

- Swagger shows a summary and the response codes for every endpoint.
- An admin form shows a validation message for bad data.
- A success message appears after a save.

## Hints

- Turn on XML docs: add `<GenerateDocumentationFile>true</GenerateDocumentationFile>` to the API project.
- Add `[ProducesResponseType]` to show each response code.
- Add Razor Pages with `builder.Services.AddRazorPages()` and `app.MapRazorPages()`.
- Put shared markup in `Pages/Shared/_Layout.cshtml`.

## Done when

- [ ] Every endpoint has a summary and documented responses.
- [ ] Admin pages use strongly typed models.
- [ ] CI passes, and the maintainer merges the PR into `dev`.
- [ ] You can explain every line in Q&A.
BODY
create_issue 13 "Add JWT authentication with refresh tokens and roles" "M4: Security, Testing, Logging and Clean Code" "m4,security" <<'BODY'
- **Milestone:** M4: Security, Testing, Logging and Clean Code
- **Course modules:** 7
- **Branch:** `feature/issue-13-jwt-auth`
- **Depends on:** #9

## Why

- Every action must belong to a verified user.
- Sessions must expire safely.

## What to build

- [ ] Add register, login, refresh and logout endpoints under `/api/v1/auth`.
- [ ] Return `accessToken` and `refreshToken` from login.
- [ ] Add `GET /api/v1/auth/me`. It returns the current user and role.
- [ ] Seed one demo user per role, such as `reader@demo.local`. Read the password from `DEMO_PASSWORD`.
- [ ] Hash passwords with the ASP.NET Core Identity password hasher.
- [ ] Issue a 15-minute JWT with one of these roles:
  - Reader
  - Editor
  - Admin
- [ ] Store refresh tokens as hashes.
- [ ] Rotate the refresh token on every use. Revoke it on logout.
- [ ] End the session when someone reuses an old refresh token.
- [ ] Read the signing key from user-secrets or environment variables.
- [ ] Lock the account after 5 failed logins.

## Files to create or update

- `src/NewsSnap.Api/Auth/**`: register, login, refresh and logout endpoints
- `src/NewsSnap.Infrastructure/Identity/**`: users, password hashing and refresh tokens

## How this fits the project

- Every protected endpoint and every Angular screen uses this login.
- The policies issue builds on these roles.
- Later issues that need this work:
  - #14 Add roles, rate limits and resilient feed fetching
  - #22 Build the Angular shell with routing, guards, interceptors and Bootstrap

## How to test

**Step 1: Start what you need**

```bash
cp -n .env.example .env              # first time only
docker compose --profile infra up -d
docker compose ps                     # wait until sqlserver shows healthy
dotnet ef database update --project src/NewsSnap.Infrastructure --startup-project src/NewsSnap.Api
dotnet run --project src/NewsSnap.Api       # terminal 1, keep it open
```

- The API runs on http://localhost:5080. Swagger is at http://localhost:5080/swagger.

**Step 2: Run the checks**

```bash
API=http://localhost:5080
set -a; . ./.env; set +a
curl -s -X POST "$API/api/v1/auth/login" -H "Content-Type: application/json" \
  -d "{\"email\":\"reader@demo.local\",\"password\":\"$DEMO_PASSWORD\"}" > login.json
TOKEN=$(jq -r .accessToken login.json); REFRESH=$(jq -r .refreshToken login.json)
curl -i "$API/api/v1/auth/me"                                   # no token: 401
curl -s "$API/api/v1/auth/me" -H "Authorization: Bearer $TOKEN"   # your user and role
curl -s -X POST "$API/api/v1/auth/refresh" -H "Content-Type: application/json" -d "{\"refreshToken\":\"$REFRESH\"}"
curl -i -X POST "$API/api/v1/auth/refresh" -H "Content-Type: application/json" -d "{\"refreshToken\":\"$REFRESH\"}"   # reuse: 401
rm login.json
```

**Step 3: Check the result**

- The call with no token returns 401.
- `/auth/me` returns your user and role.
- The second refresh with the same token returns 401.
- The logs show no token or password.

## Hints

- Keep the signing key in user-secrets: `dotnet user-secrets set "Jwt:SigningKey" "<32+ random characters>"`.
- Store only a SHA-256 hash of each refresh token.
- Read the role in C# with `User.FindFirstValue(ClaimTypes.Role)`.
- Set `ClockSkew` to a few seconds. The default allows 5 extra minutes.

## Done when

- [ ] Reuse of a rotated refresh token fails and ends the session.
- [ ] No log line contains a token or password.
- [ ] CI passes, and the maintainer merges the PR into `dev`.
- [ ] You can explain every line in Q&A.
BODY
create_issue 14 "Add roles, rate limits and resilient feed fetching" "M4: Security, Testing, Logging and Clean Code" "m4,security" <<'BODY'
- **Milestone:** M4: Security, Testing, Logging and Clean Code
- **Course modules:** 7, 20
- **Branch:** `feature/issue-14-roles`
- **Depends on:** #13

## Why

- Readers, editors and admins need different powers.
- Feeds fail in many ways.

## What to build

- [ ] Add Reader, Editor and Admin policies.
- [ ] Let readers edit only their own comments.
- [ ] Add the ASP.NET Core rate limiter to comments and questions.
- [ ] Add a Polly retry with backoff and a circuit breaker per feed.
- [ ] Write integration tests as the wrong user and for the rate limits.

## Files to create or update

- `src/NewsSnap.Api/Authorization/**`: policies and authorization handlers
- `src/NewsSnap.PipelineWorker/Resilience/**`: resilience code in the PipelineWorker

## How this fits the project

- Every write endpoint uses these policies.
- The M8 security review tests them again.
- Later issues that need this work:
  - #16 Reach 60% coverage and pass the Sonar quality gate
  - #37 Run the OWASP Top 10 and LLM Top 10 security review

## How to test

**Step 1: Run the checks**

```bash
dotnet test --filter Authorization
```

**Step 2: Check the result**

- All tests pass.

## Hints

- Use `IAuthorizationService.AuthorizeAsync(User, resource, "PolicyName")` for checks on one record.
- Test each action as the owner, as another user and with no token.
- Return 403 for the wrong user and 401 for no token.

## Done when

- [ ] Another reader's comment returns 403.
- [ ] A dead feed does not slow the other feeds.
- [ ] CI passes, and the maintainer merges the PR into `dev`.
- [ ] You can explain every line in Q&A.
BODY
create_issue 15 "Add global error handling and structured logging" "M4: Security, Testing, Logging and Clean Code" "m4,quality,logging" <<'BODY'
- **Milestone:** M4: Security, Testing, Logging and Clean Code
- **Course modules:** 6, 9
- **Branch:** `feature/issue-15-errors-logging`
- **Depends on:** #9

## Why

- Clear errors and searchable logs make the system easy to support.

## What to build

- [ ] Write exception middleware that maps:
  - domain exceptions to 400, 404, 409 or 422
  - everything else to 500
  - every error to ProblemDetails
- [ ] Log each request with Serilog.
- [ ] Add a correlation id (`X-Correlation-Id`) and the user id to every log line.
- [ ] Mask these fields in logs:
  - email addresses
  - comment author details
- [ ] Write plain console logs in development and JSON logs in containers.

## Files to create or update

- `src/NewsSnap.Api/Middleware/**`: error-handling and request-logging middleware
- `src/NewsSnap.Api/Program.cs`: app start-up and service registration

## How this fits the project

- Every later endpoint returns errors in this format.
- The Angular error interceptor reads it in M7.
- Later issues that need this work:
  - #16 Reach 60% coverage and pass the Sonar quality gate

## How to test

**Step 1: Start what you need**

```bash
cp -n .env.example .env              # first time only
docker compose --profile infra up -d
docker compose ps                     # wait until sqlserver shows healthy
dotnet ef database update --project src/NewsSnap.Infrastructure --startup-project src/NewsSnap.Api
dotnet run --project src/NewsSnap.Api       # terminal 1, keep it open
```

- The API runs on http://localhost:5080. Swagger is at http://localhost:5080/swagger.

**Step 2: Run the checks**

```bash
API=http://localhost:5080
set -a; . ./.env; set +a              # load DEMO_PASSWORD from .env
TOKEN=$(curl -s -X POST "$API/api/v1/auth/login" -H "Content-Type: application/json" \
  -d "{\"email\":\"reader@demo.local\",\"password\":\"$DEMO_PASSWORD\"}" | jq -r .accessToken)
curl -i "$API/api/v1/feed/999999" -H "Authorization: Bearer $TOKEN"                  # 404
curl -i -X POST "$API/api/v1/feed" -H "Authorization: Bearer $TOKEN" -H "Content-Type: application/json" -d '{}'   # 400
curl -i "$API/api/v1/feed/999999" -H "Authorization: Bearer $TOKEN" -H "X-Correlation-Id: test-123"
```

**Step 3: Check the result**

- Each error returns `application/problem+json`.
- No response shows a stack trace.
- The API log lines for the last call show `test-123`.

## Hints

- Write an `IExceptionHandler`. Register it with `AddExceptionHandler<T>()`.
- Add Serilog with `builder.Services.AddSerilog(...)`. Read its settings from `appsettings.json`.
- Add the correlation id to every log line with `LogContext.PushProperty`.
- Write a masking test: log a phone number, then check the output hides it.

## Done when

- [ ] No response contains a stack trace.
- [ ] All log lines for one request share one correlation id.
- [ ] A test proves the masking works.
- [ ] CI passes, and the maintainer merges the PR into `dev`.
- [ ] You can explain every line in Q&A.
BODY
create_issue 16 "Reach 60% coverage and pass the Sonar quality gate" "M4: Security, Testing, Logging and Clean Code" "m4,testing,ci" <<'BODY'
- **Milestone:** M4: Security, Testing, Logging and Clean Code
- **Course modules:** 8
- **Branch:** `feature/issue-16-coverage-sonar`
- **Depends on:** #14, #15

## Why

- Tests protect everything you build in M5 to M8.
- This issue is the Assessment 3 checkpoint.

## What to build

- [ ] Write unit tests for application services with Moq and `[Theory]` data.
- [ ] Verify calls with Moq. Use callbacks and `It` matchers where they help.
- [ ] Write integration tests with WebApplicationFactory and Testcontainers SQL Server.
- [ ] Share one container across tests with `ICollectionFixture`.
- [ ] Collect coverage in CI with coverlet. Show it in the run summary.
- [ ] Run SonarCloud (or a SonarQube container) on every PR with a quality gate.
- [ ] Ask the course lead to save `SONAR_TOKEN` as a repository secret.

## Files to create or update

- `tests/**`: unit and integration tests
- `.github/workflows/ci.yml`: the CI pipeline that runs on every PR
- `sonar-project.properties`: SonarCloud project settings

## How this fits the project

- These tests protect every change in M5 to M8.
- CI blocks any PR that breaks them.

## How to test

**Step 1: Start what you need**

- Docker must run. The tests start SQL Server in a container.

**Step 2: Run the checks**

```bash
dotnet test --collect:"XPlat Code Coverage"
dotnet tool install -g dotnet-reportgenerator-globaltool
reportgenerator -reports:"tests/**/coverage.cobertura.xml" -targetdir:coverage -reporttypes:"Html;TextSummary"
cat coverage/Summary.txt
```

**Step 3: Check the result**

- `Summary.txt` shows 60% line coverage or more for Application and Api.
- The SonarCloud check on the PR shows a passed quality gate.

## Hints

- Start with the services that hold the most rules.
- Use `[Theory]` with `[InlineData]` to test many cases in one test.
- Point `WebApplicationFactory<Program>` at the Testcontainers connection string.
- Sign in to SonarCloud with GitHub. The course lead saves `SONAR_TOKEN` as a repository secret.

## Done when

- [ ] Line coverage reaches 60% on Application and Api.
- [ ] The quality gate passes with no blocker or critical issue.
- [ ] CI passes, and the maintainer merges the PR into `dev`.
- [ ] You can explain every line in Q&A.
BODY
create_issue 17 "Refactor the pipeline to SOLID patterns" "M4: Security, Testing, Logging and Clean Code" "m4,design" <<'BODY'
- **Milestone:** M4: Security, Testing, Logging and Clean Code
- **Course modules:** 10
- **Branch:** `feature/issue-17-refactor-pipeline-solid`
- **Depends on:** #10

## Why

- A pipeline fits small steps that each do one job.

## What to build

- [ ] Split the pipeline into steps behind an `IPipelineStep` interface: fetch, clean, normalise, dedup.
- [ ] Add an adapter for RSS and Atom differences.
- [ ] Add a repository and a unit of work for articles and stories.
- [ ] Show one SOLID principle before and after in the PR.

## Files to create or update

- `src/NewsSnap.Application/**`: application services, DTOs and interfaces
- `src/NewsSnap.PipelineWorker/**`: the PipelineWorker service

## How this fits the project

- Clean interfaces make M5 and M7 easier.
- New features plug in without changes to old classes.

## How to test

**Step 1: Run the checks**

```bash
dotnet test
```

**Step 2: Check the result**

- All tests pass.

## Hints

- Change one thing at a time. Run the tests after each change.
- Register each strategy in DI. Pick one with a small factory.
- Show the before and after code in the PR description.

## Done when

- [ ] A new step needs no change to existing steps.
- [ ] Tests cover each step alone.
- [ ] CI passes, and the maintainer merges the PR into `dev`.
- [ ] You can explain every line in Q&A.
BODY
create_issue 18 "Train duplicate detection and story clustering" "M5: AI I - Train and Serve the Models" "m5,ai,ml" <<'BODY'
- **Milestone:** M5: AI I - Train and Serve the Models
- **Course modules:** 21
- **Branch:** `feature/issue-18-train-duplicate-detection`
- **Depends on:** #5

## Why

- Ten outlets covering one event should make one card, not ten.

## What to build

- [ ] Build `FeaturizeText` vectors from the headline and extract.
- [ ] Score pairs with cosine similarity.
- [ ] Tune the threshold on `data/pairs.csv`. Compare with exact match.
- [ ] Group stories with K-Means inside a 48-hour window.
- [ ] Check one day by hand. Report the purity.
- [ ] Write the metrics to `models/metrics.json`.

## Files to create or update

- `src/NewsSnap.ML/**`: model input and output classes and shared ML code
- `src/NewsSnap.ML.Trainer/**`: training commands, metrics and model files

## How this fits the project

- The serving issue loads this model.
- The CI model gate checks its metrics.
- Later issues that need this work:
  - #20 Use dedup and ranking in the pipeline and the feed
  - #21 Turn on the model quality gate in CI

## How to test

**Step 1: Start what you need**

```bash
dotnet run --project tools/NewsSnap.DataGen -- generate --seed 42 --out data/generated
```

**Step 2: Run the checks**

```bash
dotnet run --project src/NewsSnap.ML.Trainer -- train dedup
cat models/metrics.json
```

**Step 3: Check the result**

- `models/metrics.json` shows the new metrics.

## Hints

- Generate the data first: `dotnet run --project tools/NewsSnap.DataGen -- generate --seed 42 --out data/generated`.
- Use `new MLContext(seed: 42)`. Results then repeat on every run.
- Split time-based data by date. A random split leaks the future into training.
- Compare every model with a simple baseline, such as last week's average.

## Done when

- [ ] Dedup beats the baseline F1.
- [ ] The PR explains the threshold.
- [ ] CI passes, and the maintainer merges the PR into `dev`.
- [ ] You can explain every line in Q&A.
BODY
create_issue 19 "Train the personal ranking model" "M5: AI I - Train and Serve the Models" "m5,ai,ml" <<'BODY'
- **Milestone:** M5: AI I - Train and Serve the Models
- **Course modules:** 21
- **Branch:** `feature/issue-19-train-personal-ranking`
- **Depends on:** #5

## Why

- Readers should see what matters to them first, without missing breaking news.

## What to build

- [ ] Turn interactions into a reader and category or story matrix.
- [ ] Train `MatrixFactorization`. Compare with the popular list on a time-based split.
- [ ] Report hit rate and NDCG at 10.

## Files to create or update

- `src/NewsSnap.ML.Trainer/Ranking/**`: training code for ranking

## How this fits the project

- The serving issue loads this model.
- The CI model gate checks its metrics.
- Later issues that need this work:
  - #20 Use dedup and ranking in the pipeline and the feed

## How to test

**Step 1: Start what you need**

```bash
dotnet run --project tools/NewsSnap.DataGen -- generate --seed 42 --out data/generated
```

**Step 2: Run the checks**

```bash
dotnet run --project src/NewsSnap.ML.Trainer -- train ranking
cat models/metrics.json
```

**Step 3: Check the result**

- `models/metrics.json` shows the new metrics.

## Hints

- Generate the data first: `dotnet run --project tools/NewsSnap.DataGen -- generate --seed 42 --out data/generated`.
- Use `new MLContext(seed: 42)`. Results then repeat on every run.
- Split time-based data by date. A random split leaks the future into training.
- Compare every model with a simple baseline, such as last week's average.

## Done when

- [ ] The model beats the baseline.
- [ ] New readers get the popular list.
- [ ] CI passes, and the maintainer merges the PR into `dev`.
- [ ] You can explain every line in Q&A.
BODY
create_issue 20 "Use dedup and ranking in the pipeline and the feed" "M5: AI I - Train and Serve the Models" "m5,ai,api" <<'BODY'
- **Milestone:** M5: AI I - Train and Serve the Models
- **Course modules:** 21, 6
- **Branch:** `feature/issue-20-dedup`
- **Depends on:** #18, #19

## Why

- A model helps only when the app uses it safely.

## What to build

- [ ] Let the worker use dedup to place each article in a story.
- [ ] Serve the ranker with `PredictionEnginePool` and hot reload.
- [ ] Mix the ranking score with freshness.
- [ ] Return the score and top signals in feed v2.
- [ ] Fall back to the popular list when the model is missing.

## Files to create or update

- `src/NewsSnap.Application/Ranking/**`: services, DTOs and validators for ranking
- `src/NewsSnap.PipelineWorker/Dedup/**`: dedup code in the PipelineWorker

## How this fits the project

- The Angular screens and the M7 AI features call these endpoints.
- Later issues that need this work:
  - #29 Push breaking stories with SignalR
  - #30 Build checked summaries, translations and ask-the-story

## How to test

**Step 1: Start what you need**

```bash
cp -n .env.example .env              # first time only
docker compose --profile infra up -d
docker compose ps                     # wait until sqlserver shows healthy
dotnet ef database update --project src/NewsSnap.Infrastructure --startup-project src/NewsSnap.Api
dotnet run --project src/NewsSnap.Api       # terminal 1, keep it open
```

- The API runs on http://localhost:5080. Swagger is at http://localhost:5080/swagger.

**Step 2: Check the result**

- Compare feed v1 and v2 for two simulated readers.

## Hints

- Register `PredictionEnginePool<TIn, TOut>` with `FromFile(..., watchForChanges: true)`.
- Never create a `PredictionEngine` per request. It is slow and not thread-safe.
- Return the model version with each prediction. It helps in Q&A and debugging.

## Done when

- [ ] The two readers see different feeds.
- [ ] Responses include the model version.
- [ ] CI passes, and the maintainer merges the PR into `dev`.
- [ ] You can explain every line in Q&A.
BODY
create_issue 21 "Turn on the model quality gate in CI" "M5: AI I - Train and Serve the Models" "m5,ai,ci" <<'BODY'
- **Milestone:** M5: AI I - Train and Serve the Models
- **Course modules:** 18, 21
- **Branch:** `feature/issue-21-model-gate`
- **Depends on:** #18, #3

## Why

- A model that gets worse is a bug.
- CI must catch it like a failing test.

## What to build

- [ ] Add the commands that CI calls:
  - `DataGen generate --seed 42 --out data/generated`
  - `ML.Trainer train-all`
  - `ML.Trainer gate`
- [ ] Ask the course lead to set the repository variable `ENABLE_MODEL_GATE=true`. This switches on the model-gate job.
- [ ] Read the thresholds from configuration.
- [ ] Upload `metrics.json` and the models as artifacts.

## Files to create or update

- `.github/workflows/ci.yml`: the CI pipeline that runs on every PR
- `src/NewsSnap.ML.Trainer/QualityGate.cs`: compares model metrics with the thresholds

## How this fits the project

- Every later model change must pass this gate.
- The M8 pipeline runs it before it builds images.
- Later issues that need this work:
  - #34 Extend CI into a CI/CD pipeline

## How to test

**Step 1: Run the checks**

```bash
dotnet run --project tools/NewsSnap.DataGen -- generate --seed 42 --out data/generated
dotnet run --project src/NewsSnap.ML.Trainer -- train-all
dotnet run --project src/NewsSnap.ML.Trainer -- gate
echo "exit code: $?"
cat models/metrics.json
```

**Step 2: Check the result**

- The gate exits with 0 when every metric meets its threshold.
- The gate exits with 1 after you raise a threshold above the metric.
- The PR run summary shows the metrics table.

## Hints

- The course lead adds the variable under Settings, then Secrets and variables, then Actions.
- Return a non-zero exit code from the trainer when a check fails.
- Keep the thresholds in `appsettings.json`. Faculty can then review them in the PR.

## Done when

- [ ] The gate runs on every PR.
- [ ] The run summary shows the metrics.
- [ ] CI passes, and the maintainer merges the PR into `dev`.
- [ ] You can explain every line in Q&A.
BODY
create_issue 22 "Build the Angular shell with routing, guards, interceptors and Bootstrap" "M6: Angular Front End" "m6,frontend" <<'BODY'
- **Milestone:** M6: Angular Front End
- **Course modules:** 13, 14
- **Branch:** `feature/issue-22-angular-shell`
- **Depends on:** #13

## Why

- The shell decides how every later screen loads, signs in and looks.

## What to build

- [ ] Add lazy-loaded feature routes:
  - feed (swipe cards)
  - story detail
  - search
  - bookmarks
  - settings (language)
  - editor
  - admin
  - auth
- [ ] Build a Bootstrap 5 layout with a responsive navbar.
- [ ] Keep the current user in a signal inside an auth service.
- [ ] Add login and register pages.
- [ ] Write an auth interceptor. It adds the token and refreshes once on a 401.
- [ ] Add a role guard.
- [ ] Add typed environment files for the API base URL.

## Files to create or update

- `web/newssnap-web/src/app/**`: the Angular app

## How this fits the project

- Every M6 screen plugs into this shell.
- The interceptor and guards protect all of them.
- Later issues that need this work:
  - #23 Build the swipe-card feed
  - #24 Build search, bookmarks and the language switch
  - #25 Make the app an installable PWA and build editor screens

## How to test

**Step 1: Start what you need**

```bash
cp -n .env.example .env              # first time only
docker compose --profile infra up -d
docker compose ps                     # wait until sqlserver shows healthy
dotnet ef database update --project src/NewsSnap.Infrastructure --startup-project src/NewsSnap.Api
dotnet run --project src/NewsSnap.Api       # terminal 1, keep it open
cd web/newssnap-web && npm ci && npx ng serve   # terminal 2, keep it open
```

- Open http://localhost:4200.

**Step 2: Run the checks**

```bash
cd web/newssnap-web
npx ng build
npx ng test --watch=false --browsers=ChromeHeadless
```

**Step 3: Check the result**

- Each role sees only its own menu items.
- A route of another role sends you to the login page.
- The network tab loads a new file when you open a lazy route.
- `npx ng build` ends with no errors.

## Hints

- Generate a guard with `npx ng generate guard core/role`.
- Use `loadComponent` or `loadChildren` for lazy routes.
- Register interceptors with `provideHttpClient(withInterceptors([...]))`.
- Keep tokens out of URLs and out of console logs.

## Done when

- [ ] The network tab shows lazy-loaded routes.
- [ ] Guards block the wrong role.
- [ ] The code has no `any` types.
- [ ] CI passes, and the maintainer merges the PR into `dev`.
- [ ] You can explain every line in Q&A.
BODY
create_issue 23 "Build the swipe-card feed" "M6: Angular Front End" "m6,frontend" <<'BODY'
- **Milestone:** M6: Angular Front End
- **Course modules:** 11, 14
- **Branch:** `feature/issue-23-swipe-card-feed`
- **Depends on:** #22

## Why

- Readers should get each story in seconds on a phone.

## What to build

- [ ] Build swipe cards that work with touch, mouse and keyboard.
- [ ] Add category tabs.
- [ ] Show the sources on each card, with "what each outlet said".
- [ ] Add a "why am I seeing this?" sheet and a "less like this" button.

## Files to create or update

- `web/newssnap-web/src/app/feed/**`: Angular pages and services for feed

## How this fits the project

- The panel sees this screen in the final demo.
- The end-to-end issue connects it to the real backend.
- Later issues that need this work:
  - #26 Write Angular unit tests for components and services
  - #27 Connect Angular to the backend end to end
  - #29 Push breaking stories with SignalR
  - #30 Build checked summaries, translations and ask-the-story
  - #31 [Pod A] Add campus news sources

## How to test

**Step 1: Start what you need**

```bash
cp -n .env.example .env              # first time only
docker compose --profile infra up -d
docker compose ps                     # wait until sqlserver shows healthy
dotnet ef database update --project src/NewsSnap.Infrastructure --startup-project src/NewsSnap.Api
dotnet run --project src/NewsSnap.Api       # terminal 1, keep it open
cd web/newssnap-web && npm ci && npx ng serve   # terminal 2, keep it open
```

- Open http://localhost:4200.

**Step 2: Run the checks**

```bash
cd web/newssnap-web
npx ng test --watch=false --browsers=ChromeHeadless
```

**Step 3: Check the result**

- Swipe through 20 cards at 360 px width.
- The unit tests pass.

## Hints

- Generate parts with the CLI, such as `npx ng generate component <feature>/<name>`.
- Keep API calls in services. Components only call services.
- Use `takeUntilDestroyed()` to stop subscriptions when a component closes.
- Check every screen at 360 px width in the browser dev tools.

## Done when

- [ ] The feed works without touch.
- [ ] Each card always shows its sources.
- [ ] CI passes, and the maintainer merges the PR into `dev`.
- [ ] You can explain every line in Q&A.
BODY
create_issue 24 "Build search, bookmarks and the language switch" "M6: Angular Front End" "m6,frontend" <<'BODY'
- **Milestone:** M6: Angular Front End
- **Course modules:** 14
- **Branch:** `feature/issue-24-search`
- **Depends on:** #22

## Why

- Readers come back for saved stories and their own language.

## What to build

- [ ] Build search with `debounceTime` and `switchMap`.
- [ ] Add a bookmarks page.
- [ ] Add a language switch: English, Hindi and one more. Save it per reader.

## Files to create or update

- `web/newssnap-web/src/app/search/**`: Angular pages and services for search
- `web/newssnap-web/src/app/bookmarks/**`: Angular pages and services for bookmarks

## How this fits the project

- The panel sees this screen in the final demo.
- The end-to-end issue connects it to the real backend.
- Later issues that need this work:
  - #27 Connect Angular to the backend end to end

## How to test

**Step 1: Start what you need**

```bash
cp -n .env.example .env              # first time only
docker compose --profile infra up -d
docker compose ps                     # wait until sqlserver shows healthy
dotnet ef database update --project src/NewsSnap.Infrastructure --startup-project src/NewsSnap.Api
dotnet run --project src/NewsSnap.Api       # terminal 1, keep it open
cd web/newssnap-web && npm ci && npx ng serve   # terminal 2, keep it open
```

- Open http://localhost:4200.

**Step 2: Run the checks**

```bash
cd web/newssnap-web
npx ng test --watch=false --browsers=ChromeHeadless
```

**Step 3: Check the result**

- Type fast in the search box.
- The unit tests pass.

## Hints

- Generate parts with the CLI, such as `npx ng generate component <feature>/<name>`.
- Keep API calls in services. Components only call services.
- Use `takeUntilDestroyed()` to stop subscriptions when a component closes.
- Check every screen at 360 px width in the browser dev tools.

## Done when

- [ ] The app cancels old searches.
- [ ] The app remembers the language.
- [ ] CI passes, and the maintainer merges the PR into `dev`.
- [ ] You can explain every line in Q&A.
BODY
create_issue 25 "Make the app an installable PWA and build editor screens" "M6: Angular Front End" "m6,frontend" <<'BODY'
- **Milestone:** M6: Angular Front End
- **Course modules:** 14
- **Branch:** `feature/issue-25-app-installable-pwa`
- **Depends on:** #22

## Why

- Most readers use phones.
- Editors need a moderation queue.

## What to build

- [ ] Add the Angular service worker, a manifest and icons.
- [ ] Make bookmarks open offline.
- [ ] Build the editor screens: moderation queue and feed health.
- [ ] Save a Lighthouse PWA report in `docs/`.

## Files to create or update

- `web/newssnap-web/src/app/editor/**`: Angular pages and services for editor
- `web/newssnap-web/ngsw-config.json`: service worker cache rules

## How this fits the project

- The panel sees this screen in the final demo.
- The end-to-end issue connects it to the real backend.

## How to test

**Step 1: Start what you need**

```bash
cp -n .env.example .env              # first time only
docker compose --profile infra up -d
docker compose ps                     # wait until sqlserver shows healthy
dotnet ef database update --project src/NewsSnap.Infrastructure --startup-project src/NewsSnap.Api
dotnet run --project src/NewsSnap.Api       # terminal 1, keep it open
cd web/newssnap-web && npm ci && npx ng serve   # terminal 2, keep it open
```

- Open http://localhost:4200.

**Step 2: Run the checks**

```bash
cd web/newssnap-web
npx ng test --watch=false --browsers=ChromeHeadless
```

**Step 3: Check the result**

- Install the app on a phone.
- Then go offline.
- The unit tests pass.

## Hints

- Generate parts with the CLI, such as `npx ng generate component <feature>/<name>`.
- Keep API calls in services. Components only call services.
- Use `takeUntilDestroyed()` to stop subscriptions when a component closes.
- Check every screen at 360 px width in the browser dev tools.

## Done when

- [ ] Bookmarks open offline.
- [ ] Only editors can open editor pages.
- [ ] CI passes, and the maintainer merges the PR into `dev`.
- [ ] You can explain every line in Q&A.
BODY
create_issue 26 "Write Angular unit tests for components and services" "M6: Angular Front End" "m6,frontend,testing" <<'BODY'
- **Milestone:** M6: Angular Front End
- **Course modules:** 15
- **Branch:** `feature/issue-26-angular-unit-tests`
- **Depends on:** #23

## Why

- Frontend logic breaks quietly without tests.
- This issue is the Assessment 4 checkpoint.

## What to build

- [ ] Write Jasmine and Karma tests for at least 4 components and 3 services.
- [ ] Test API services with `HttpTestingController`.
- [ ] Test the refresh-on-401 path in the interceptor.
- [ ] Use spies for dependencies.
- [ ] Use `fakeAsync` for timers and debounced inputs.
- [ ] Run the tests in CI with ChromeHeadless.

## Files to create or update

- `web/newssnap-web/src/**/*.spec.ts`: Angular unit tests

## How this fits the project

- These tests protect the UI during M7 changes.
- The Assessment 4 checkpoint reviews them.

## How to test

**Step 1: Run the checks**

```bash
cd web/newssnap-web
npx ng test --watch=false --browsers=ChromeHeadless --code-coverage
# Open coverage/newssnap-web/index.html to see the report
```

**Step 2: Check the result**

- All specs pass.
- The report shows tests for at least 4 components and 3 services.
- CI runs the same command.

## Hints

- Call `httpMock.verify()` in `afterEach`. It fails a test on unexpected calls.
- Fake a service with `jasmine.createSpyObj`.
- Skip a debounce with `tick(300)` inside `fakeAsync`.
- `ChromeHeadless` needs Chrome or Chromium on the machine.

## Done when

- [ ] All specs pass in CI.
- [ ] A test covers the interceptor refresh path.
- [ ] CI passes, and the maintainer merges the PR into `dev`.
- [ ] You can explain every line in Q&A.
BODY
create_issue 27 "Connect Angular to the backend end to end" "M7: Integration, Microservice and AI II" "m7,integration" <<'BODY'
- **Milestone:** M7: Integration, Microservice and AI II
- **Course modules:** 16
- **Branch:** `feature/issue-27-angular-end-to-end`
- **Depends on:** #23, #24

## Why

- Each layer works alone.
- This issue makes the full flow work, from form to database and back.

## What to build

- [ ] Read the API base URL only from the environment files.
- [ ] Add environment files for development, staging and production.
- [ ] Point staging and production at the gateway URL.
- [ ] Add `proxy.conf.json` for `ng serve`.
- [ ] Allow only known origins in the gateway CORS policy.
- [ ] Write an error interceptor that shows ProblemDetails as inline or toast messages.
- [ ] Write `docs/end-to-end-flow.md` for this flow:
  - the feed page
  - `FeedController`
  - the feed service
  - EF Core and SQL Server
  - back to the swipe cards

## Files to create or update

- `web/newssnap-web/src/environments/**`: the API URL for each environment
- `web/newssnap-web/proxy.conf.json`: sends `/api` calls to the backend during `ng serve`
- `docs/end-to-end-flow.md`: the flow from the form to the database, step by step

## How this fits the project

- This is the first time the whole flow runs.
- The M8 demo follows the same path.
- Later issues that need this work:
  - #38 Prepare the demo, runbook, AI usage log and retro

## How to test

**Step 1: Start what you need**

```bash
cp -n .env.example .env              # first time only
docker compose --profile infra up -d
docker compose ps                     # wait until sqlserver shows healthy
dotnet ef database update --project src/NewsSnap.Infrastructure --startup-project src/NewsSnap.Api
dotnet run --project src/NewsSnap.Api       # terminal 1, keep it open
cd web/newssnap-web && npm ci && npx ng serve   # terminal 2, keep it open
```

- Open http://localhost:4200.

**Step 2: Run the checks**

```bash
cd web/newssnap-web
npx ng build --configuration production
# In the browser, run the main user journey from start to end
```

**Step 3: Check the result**

- The browser console shows no CORS errors.
- A validation error appears next to the right field.
- `docs/end-to-end-flow.md` lists every step with file names.

## Hints

- Create the environment files with `npx ng generate environments`.
- Add `"proxyConfig": "proxy.conf.json"` to the serve options in `angular.json`.
- Open the network tab. Check each request URL, status and response.

## Done when

- [ ] The browser shows no CORS errors.
- [ ] API validation errors appear next to the right field.
- [ ] CI passes, and the maintainer merges the PR into `dev`.
- [ ] You can explain every line in Q&A.
BODY
create_issue 28 "Split the pipeline into queue-based stages behind a YARP gateway" "M7: Integration, Microservice and AI II" "m7,microservices" <<'BODY'
- **Milestone:** M7: Integration, Microservice and AI II
- **Course modules:** 17
- **Branch:** `feature/issue-28-split-pipeline`
- **Depends on:** #10

## Why

- Ingest and processing scale differently.
- A queue between them absorbs bursts.

## What to build

- [ ] Let the ingest stage publish `ArticleIngested`.
- [ ] Let the process stage dedup and publish `StoryReady`.
- [ ] Keep a staging database for the PipelineWorker.
- [ ] Let the API store stories and snaps from `StoryReady`. Repeated messages change nothing.
- [ ] Add YARP routes for `/api/*` and the Angular app.
- [ ] Send a message to a dead-letter queue after 3 failures.

## Files to create or update

- `src/NewsSnap.PipelineWorker/**`: the PipelineWorker service
- `src/NewsSnap.Gateway/**`: the YARP gateway and its routes

## How this fits the project

- The production images and Kubernetes manifests in M8 include this service.
- Later issues that need this work:
  - #33 Build production images and the full Compose stack

## How to test

**Step 1: Start what you need**

```bash
cp -n .env.example .env              # first time only
docker compose --profile infra up -d
docker compose ps                     # wait until sqlserver shows healthy
dotnet ef database update --project src/NewsSnap.Infrastructure --startup-project src/NewsSnap.Api
dotnet run --project src/NewsSnap.Api       # terminal 1, keep it open
dotnet run --project src/NewsSnap.PipelineWorker       # terminal 2
dotnet run --project src/NewsSnap.Gateway      # terminal 3, http://localhost:5100
cd web/newssnap-web && npx ng serve           # terminal 4
```

- Open http://localhost:4200.
- Open the RabbitMQ admin page at http://localhost:15672.

**Step 2: Run the checks**

```bash
API=http://localhost:5080
set -a; . ./.env; set +a              # load DEMO_PASSWORD from .env
TOKEN=$(curl -s -X POST "$API/api/v1/auth/login" -H "Content-Type: application/json" \
  -d "{\"email\":\"reader@demo.local\",\"password\":\"$DEMO_PASSWORD\"}" | jq -r .accessToken)
# Call the API through the gateway. Change the path to one of your endpoints.
curl -s "http://localhost:5100/api/v1/feed" -H "Authorization: Bearer $TOKEN"
# Stop PipelineWorker with Ctrl+C in terminal 2. Repeat the main action. Then start it again.
```

**Step 3: Check the result**

- Stop the process stage and ingest a batch.
- Start it again.
- Check for one story per event.

## Hints

- Watch the queues on the RabbitMQ admin page at http://localhost:15672.
- Publish events only after the database commit.
- Store each handled message id. Skip a message you have seen before.

## Done when

- [ ] Repeated messages create one story.
- [ ] The feed keeps working while the pipeline is down.
- [ ] CI passes, and the maintainer merges the PR into `dev`.
- [ ] You can explain every line in Q&A.
BODY
create_issue 29 "Push breaking stories with SignalR" "M7: Integration, Microservice and AI II" "m7,integration" <<'BODY'
- **Milestone:** M7: Integration, Microservice and AI II
- **Course modules:** 16
- **Branch:** `feature/issue-29-push-breaking-stories`
- **Depends on:** #20, #23

## Why

- Breaking news should arrive without a refresh.

## What to build

- [ ] Add a breaking rule in the process stage: many sources in a short time.
- [ ] Add a SignalR hub that alerts readers by category.
- [ ] Show an Angular toast. Add reconnect and a fallback.

## Files to create or update

- `src/NewsSnap.Api/Hubs/**`: the SignalR hub
- `web/newssnap-web/src/app/core/live.service.ts`: the live service

## How this fits the project

- The panel sees this feature in the final demo.

## How to test

**Step 1: Start what you need**

```bash
cp -n .env.example .env              # first time only
docker compose --profile infra up -d
docker compose ps                     # wait until sqlserver shows healthy
dotnet ef database update --project src/NewsSnap.Infrastructure --startup-project src/NewsSnap.Api
dotnet run --project src/NewsSnap.Api       # terminal 1, keep it open
```

- The API runs on http://localhost:5080. Swagger is at http://localhost:5080/swagger.

**Step 2: Check the result**

- Simulate a burst of articles on one event.

## Hints

- Add the hub with `builder.Services.AddSignalR()` and `app.MapHub<T>("/hubs/...")`.
- Use `@microsoft/signalr` in Angular. Start the connection in a service.
- Reconnect on drop with `withAutomaticReconnect()`.

## Done when

- [ ] The toast appears within 5 seconds.
- [ ] Alerts continue after a reconnect.
- [ ] CI passes, and the maintainer merges the PR into `dev`.
- [ ] You can explain every line in Q&A.
BODY
create_issue 30 "Build checked summaries, translations and ask-the-story" "M7: Integration, Microservice and AI II" "m7,ai,llm,frontend" <<'BODY'
- **Milestone:** M7: Integration, Microservice and AI II
- **Course modules:** 21, 14
- **Branch:** `feature/issue-30-checked-summaries`
- **Depends on:** #20, #23

## Why

- The LLM writes and translates, but never beyond what the sources say.

## What to build

- [ ] Set up `IChatClient` with a provider switch: Ollama, AzureOpenAI, OpenAI or Fake.
- [ ] Write a summary from the story's extracts.
- [ ] Check that every name and number appears in the sources.
- [ ] Translate the summary into the configured languages.
- [ ] Add `POST /api/v1/stories/{id}/ask`. Answer only from stored extracts, with source ids.
- [ ] Show the source text first. Swap in the summary when it is ready.
- [ ] Test hostile article text and bad replies with `FakeChatClient`.

## Files to create or update

- `src/NewsSnap.Infrastructure/Llm/**`: the `IChatClient` setup and the provider switch
- `src/NewsSnap.Api/Controllers/AskController.cs`: the ask endpoints
- `web/newssnap-web/src/app/feed/ask/**`: Angular parts for feed ask

## How this fits the project

- The panel sees this feature in the final demo.
- Later issues that need this work:
  - #37 Run the OWASP Top 10 and LLM Top 10 security review

## How to test

**Step 1: Start what you need**

```bash
cp -n .env.example .env              # first time only
docker compose --profile infra up -d
docker compose ps                     # wait until sqlserver shows healthy
docker compose exec ollama ollama pull llama3.2:3b   # first time only
dotnet ef database update --project src/NewsSnap.Infrastructure --startup-project src/NewsSnap.Api
dotnet run --project src/NewsSnap.Api       # terminal 1, keep it open
cd web/newssnap-web && npm ci && npx ng serve   # terminal 2, keep it open
```

- Open http://localhost:4200.
- No model on your laptop? Set `Llm__Provider=Fake` before `dotnet run`.

**Step 2: Run the checks**

```bash
API=http://localhost:5080
set -a; . ./.env; set +a              # load DEMO_PASSWORD from .env
TOKEN=$(curl -s -X POST "$API/api/v1/auth/login" -H "Content-Type: application/json" \
  -d "{\"email\":\"reader@demo.local\",\"password\":\"$DEMO_PASSWORD\"}" | jq -r .accessToken)
# body.json: copy the example request body from Swagger
curl -i -X POST "$API/api/v1/stories/1/ask" -H "Authorization: Bearer $TOKEN" -H "Content-Type: application/json" -d @body.json
dotnet test --filter Llm
```

**Step 3: Check the result**

- All tests pass.

## Hints

- Set `Llm__Provider=Fake` to work without a model.
- Running the API outside Docker? Set `Llm__Endpoint` to `http://localhost:11434`.
- Ask the LLM for JSON. Parse and check it before you use it.
- The LLM never produces a number. Numbers come from the database or a model.
- Generate parts with the CLI, such as `npx ng generate component <feature>/<name>`.
- Keep API calls in services. Components only call services.

## Done when

- [ ] A summary that fails the check falls back to source text.
- [ ] Hostile text cannot change the app's behaviour.
- [ ] `docs/usability.md` holds the usability notes.
- [ ] CI passes, and the maintainer merges the PR into `dev`.
- [ ] You can explain every line in Q&A.
BODY
if [ "$POD" = "A" ]; then create_issue 31 "[Pod A] Add campus news sources" "M7: Integration, Microservice and AI II" "m7,variant-a" <<'BODY'
- **Milestone:** M7: Integration, Microservice and AI II
- **Course modules:** 6, 14
- **Branch:** `feature/issue-31-campus-news-sources`
- **Depends on:** #9, #23

## Why

- Students care about notices and placements as much as national news.

## What to build

- [ ] Add campus sources for notices, clubs and placements, with a Campus category.
- [ ] Let editors post campus items directly.
- [ ] Add a campus tab to the feed.

## Files to create or update

- `src/**/Campus/**`: all backend code for campus
- `web/newssnap-web/src/app/campus/**`: Angular pages and services for campus

## How this fits the project

- This feature belongs only to your pod.
- The panel compares the work of both pods.
- Later issues that need this work:
  - #32 [Pod A] Add event reminders for campus items

## How to test

**Step 1: Start what you need**

```bash
cp -n .env.example .env              # first time only
docker compose --profile infra up -d
docker compose ps                     # wait until sqlserver shows healthy
dotnet ef database update --project src/NewsSnap.Infrastructure --startup-project src/NewsSnap.Api
dotnet run --project src/NewsSnap.Api       # terminal 1, keep it open
cd web/newssnap-web && npm ci && npx ng serve   # terminal 2, keep it open
```

- Open http://localhost:4200.

**Step 2: Check the result**

- Post a notice.
- Check the campus tab.

## Hints

- Build in layers: domain rules and tests first, then the API, then the UI.
- Reuse the patterns from the core issues. Do not copy whole classes.
- Agree on the API shape in the PR description before you build the UI.

## Done when

- [ ] Campus items never merge with public stories.
- [ ] Only editors can post.
- [ ] CI passes, and the maintainer merges the PR into `dev`.
- [ ] You can explain every line in Q&A.
BODY
fi
if [ "$POD" = "A" ]; then create_issue 32 "[Pod A] Add event reminders for campus items" "M7: Integration, Microservice and AI II" "m7,variant-a" <<'BODY'
- **Milestone:** M7: Integration, Microservice and AI II
- **Course modules:** 14, 16
- **Branch:** `feature/issue-32-event-reminders`
- **Depends on:** #31

## Why

- Club events and placement drives have dates.
- Readers want reminders.

## What to build

- [ ] Add a date and place to campus items.
- [ ] Let readers subscribe to a reminder.
- [ ] Offer a calendar file download.

## Files to create or update

- `src/**/Events/**`: all backend code for events

## How this fits the project

- This feature belongs only to your pod.
- The panel compares the work of both pods.

## How to test

**Step 1: Start what you need**

```bash
cp -n .env.example .env              # first time only
docker compose --profile infra up -d
docker compose ps                     # wait until sqlserver shows healthy
dotnet ef database update --project src/NewsSnap.Infrastructure --startup-project src/NewsSnap.Api
dotnet run --project src/NewsSnap.Api       # terminal 1, keep it open
cd web/newssnap-web && npm ci && npx ng serve   # terminal 2, keep it open
```

- Open http://localhost:4200.

**Step 2: Check the result**

- Subscribe to an event.
- Trigger the reminder.

## Hints

- Build in layers: domain rules and tests first, then the API, then the UI.
- Reuse the patterns from the core issues. Do not copy whole classes.
- Agree on the API shape in the PR description before you build the UI.

## Done when

- [ ] Each reader gets one reminder.
- [ ] The app hides past events.
- [ ] CI passes, and the maintainer merges the PR into `dev`.
- [ ] You can explain every line in Q&A.
BODY
fi
create_issue 33 "Build production images and the full Compose stack" "M8: Production Readiness and Demo" "m8,docker" <<'BODY'
- **Milestone:** M8: Production Readiness and Demo
- **Course modules:** 18
- **Branch:** `feature/issue-33-production-images`
- **Depends on:** #28

## Why

- One command must start the complete system that the panel will see.

## What to build

- [ ] Write multi-stage Dockerfiles for Api, PipelineWorker and Gateway.
- [ ] Build the Angular app in one stage. Serve it with nginx in the next.
- [ ] Run every image as a non-root user.
- [ ] Add `/health/live` and `/health/ready` endpoints and `HEALTHCHECK` lines.
- [ ] Make the Compose `full` profile start everything.
- [ ] Mount the models folder as a volume.
- [ ] Report the image sizes in the PR.

## Files to create or update

- `src/*/Dockerfile`: one production Dockerfile for each .NET service
- `web/newssnap-web/Dockerfile`: builds the Angular app and serves it with nginx
- `web/newssnap-web/nginx.conf`: nginx settings for the Angular routes
- `docker-compose.yml`: every container, with the `infra` and `full` profiles

## How this fits the project

- The CI/CD pipeline and the Kubernetes manifests use these images.
- The final demo runs on this stack.
- Later issues that need this work:
  - #34 Extend CI into a CI/CD pipeline
  - #35 Write Kubernetes manifests and run on kind or minikube
  - #36 Write the cloud architecture and cost plan
  - #38 Prepare the demo, runbook, AI usage log and retro

## How to test

**Step 1: Start what you need**

```bash
cp -n .env.example .env
docker compose --profile full up -d --build
docker compose ps
```

- Open http://localhost:8080.

**Step 2: Run the checks**

```bash
docker images | grep newssnap
docker compose exec api whoami
curl -I http://localhost:8080
```

**Step 3: Check the result**

- `docker compose ps` shows every service as healthy.
- Each .NET image is under 250 MB.
- `whoami` prints `app`.
- http://localhost:8080 opens the app.

## Hints

- Use `mcr.microsoft.com/dotnet/sdk:10.0` to build and `aspnet:10.0` to run.
- Build Angular in a `node` LTS image. Serve it with `nginx:alpine`.
- Add `try_files $uri $uri/ /index.html;` to `nginx.conf` for Angular routes.
- Compare image sizes with `docker images`.

## Done when

- [ ] Each .NET image stays under 250 MB.
- [ ] All services report healthy.
- [ ] No container runs as root.
- [ ] CI passes, and the maintainer merges the PR into `dev`.
- [ ] You can explain every line in Q&A.
BODY
create_issue 34 "Extend CI into a CI/CD pipeline" "M8: Production Readiness and Demo" "m8,ci,cd" <<'BODY'
- **Milestone:** M8: Production Readiness and Demo
- **Course modules:** 18
- **Branch:** `feature/issue-34-cicd-pipeline`
- **Depends on:** #33, #21

## Why

- Build, test, scan and deploy must run the same way every time.

## What to build

- [ ] Add these jobs:
  - backend
  - frontend
  - sonar
  - model-gate
  - docker (build, then push to GHCR on `main`)
- [ ] Tag images with the commit SHA and `latest`.
- [ ] Add a deploy job for a staging environment.
- [ ] Use a VM with Compose, or Azure Container Apps if you have credits.
- [ ] Put a manual approval before the deploy. Ask the course lead to create the `staging` environment.
- [ ] Keep secrets only in GitHub Actions secrets. The course lead adds them.

## Files to create or update

- `.github/workflows/ci.yml`: the CI pipeline that runs on every PR
- `.github/workflows/cd.yml`: the deploy pipeline

## How this fits the project

- This pipeline ships the final system.
- The demo uses the images it builds.

## How to test

**Step 1: Run the checks**

```bash
# Merge a PR from dev into main. Then watch the Actions tab.
docker pull ghcr.io/gu-code-dev/newssnap-pod-a-api:latest
```

**Step 2: Check the result**

- A failing test stops the pipeline before the push.
- GHCR shows the image with the commit SHA tag.
- The deploy job waits for approval.

## Hints

- Log in to GHCR with `docker/login-action` and `secrets.GITHUB_TOKEN`.
- Give the job `permissions: packages: write`.
- The course lead creates a `staging` environment with required reviewers under Settings, then Environments.
- Use `needs:` so the docker job runs only after the tests pass.

## Done when

- [ ] A failing test blocks the image push.
- [ ] No log line prints a secret.
- [ ] CI passes, and the maintainer merges the PR into `dev`.
- [ ] You can explain every line in Q&A.
BODY
create_issue 35 "Write Kubernetes manifests and run on kind or minikube" "M8: Production Readiness and Demo" "m8,k8s" <<'BODY'
- **Milestone:** M8: Production Readiness and Demo
- **Course modules:** 18
- **Branch:** `feature/issue-35-kubernetes`
- **Depends on:** #33

## Why

- Most teams run containers on Kubernetes.
- A local cluster makes the ideas concrete.

## What to build

- [ ] Add a namespace, Deployments and Services for Api (2 replicas), PipelineWorker, Gateway and Web.
- [ ] Add a ConfigMap for settings and a Secret for keys and connection strings.
- [ ] Add an Ingress for the gateway.
- [ ] Add readiness and liveness probes.
- [ ] Add these CronJobs:
  - nightly recommender retraining
  - nightly clean-up of old extracts
- [ ] Run SQL Server and RabbitMQ as StatefulSets, or keep them outside the cluster.
- [ ] Explain your choice in the PR.

## Files to create or update

- `deploy/k8s/*.yaml`: the Kubernetes manifests

## How this fits the project

- This shows how the system runs at scale.
- Faculty asks about it in the M8 Q&A.

## How to test

**Step 1: Run the checks**

```bash
docker compose --profile full build
kind create cluster --name newssnap
kind load docker-image newssnap-api --name newssnap
kubectl apply -f deploy/k8s/
kubectl get pods -n newssnap
kubectl delete pod -n newssnap -l app=api --wait=false
kubectl get pods -n newssnap -w
kubectl create job --from=cronjob/<name> test-run -n newssnap
kind delete cluster --name newssnap      # when you finish
```

**Step 2: Check the result**

- All pods show `Running`.
- A new Api pod replaces the one you deleted.
- The test job ends with `Complete`.

## Hints

- Use `kubectl describe pod <name> -n newssnap` when a pod does not start.
- Read a pod's logs with `kubectl logs <name> -n newssnap`.
- Set `imagePullPolicy: IfNotPresent` for images that you load into kind.
- Create the Secret from your `.env` values. Never commit real secrets.

## Done when

- [ ] All pods show Ready.
- [ ] Requests keep working when you delete one Api pod.
- [ ] A CronJob runs on demand with `kubectl create job --from`.
- [ ] CI passes, and the maintainer merges the PR into `dev`.
- [ ] You can explain every line in Q&A.
BODY
create_issue 36 "Write the cloud architecture and cost plan" "M8: Production Readiness and Demo" "m8,cloud,docs" <<'BODY'
- **Milestone:** M8: Production Readiness and Demo
- **Course modules:** 19
- **Branch:** `feature/issue-36-cloud-plan`
- **Depends on:** #33

## Why

- Your pod must explain where the system would run and what it would cost.

## What to build

- [ ] Draw the Azure design (or the AWS version). Include:
  - Azure Container Apps, with separate scaling for workers
  - Azure SQL
  - Service Bus in place of RabbitMQ
  - Azure SignalR Service
  - Key Vault
  - Application Insights
- [ ] Map each local part to a managed service in a table.
- [ ] Mark each service as IaaS, PaaS or SaaS.
- [ ] Estimate the monthly cost with the provider's pricing calculator.
- [ ] Give one estimate for a pilot and one for 100 times the users.
- [ ] Add notes on backups, scaling and the cheapest pilot setup.

## Files to create or update

- `docs/cloud-architecture.md`: the cloud design, the service table and the cost plan
- `docs/cloud-architecture.png`: the architecture diagram

## How this fits the project

- The panel asks how the system would run for real users.
- This plan is your answer.

## How to test

**Step 1: Check the result**

- The diagram shows every part of the system.
- The table maps each local part to a cloud service.
- The cost plan lists the calculator inputs.

## Hints

- Draw the diagram in draw.io or Excalidraw. Export it as PNG.
- Use the Azure pricing calculator: https://azure.microsoft.com/pricing/calculator/
- Pick the cheapest tier that works for a pilot.

## Done when

- [ ] The plan maps every component.
- [ ] The cost estimate lists the calculator inputs.
- [ ] CI passes, and the maintainer merges the PR into `dev`.
- [ ] You can explain every line in Q&A.
BODY
create_issue 37 "Run the OWASP Top 10 and LLM Top 10 security review" "M8: Production Readiness and Demo" "m8,security" <<'BODY'
- **Milestone:** M8: Production Readiness and Demo
- **Course modules:** 20
- **Branch:** `feature/issue-37-security-review`
- **Depends on:** #30, #14

## Why

- Security is part of the capstone rubric.
- AI features add new kinds of risk.

## What to build

- [ ] Review the app against the OWASP Top 10.
- [ ] Check packages with `dotnet list package --vulnerable` and `npm audit`.
- [ ] Review the app against the OWASP Top 10 for LLM Applications:
  - prompt injection
  - leaks of private data
  - unsafe use of LLM output
  - unlimited usage and cost
- [ ] Test these risks for this project:
  - prompt injection through article text
  - HTML and script injection from feeds (clean with AngleSharp)
  - comment spam and abuse (rate limits)
  - admins adding a feed URL that points inside the network
- [ ] For each finding, write the risk, the fix and a test or screenshot.
- [ ] Add security headers on the gateway.

## Files to create or update

- `docs/security-review.md`: each finding with its risk, fix and proof

## How this fits the project

- The security review is part of the capstone rubric.
- Fixes here protect the final demo.

## How to test

**Step 1: Start what you need**

```bash
cp -n .env.example .env
docker compose --profile full up -d --build
docker compose ps
```

- Open http://localhost:8080.

**Step 2: Run the checks**

```bash
dotnet list package --vulnerable --include-transitive
cd web/newssnap-web && npm audit --omit=dev && cd ../..
curl -I http://localhost:8080      # check the security headers
```

**Step 3: Check the result**

- `docs/security-review.md` lists each finding with its risk, fix and proof.
- The package checks show no high-severity problem.
- The response headers include `X-Content-Type-Options` and `Content-Security-Policy`.

## Hints

- Try to change another user's data. Change an id in the URL.
- Paste a prompt-injection string into every text box that reaches the LLM.
- Search the logs for personal data after a full test run.

## Done when

- [ ] The review lists at least 8 findings with fixes.
- [ ] No high-severity package problem remains.
- [ ] CI passes, and the maintainer merges the PR into `dev`.
- [ ] You can explain every line in Q&A.
BODY
create_issue 38 "Prepare the demo, runbook, AI usage log and retro" "M8: Production Readiness and Demo" "m8,docs,agile" <<'BODY'
- **Milestone:** M8: Production Readiness and Demo
- **Course modules:** 22
- **Branch:** `feature/issue-38-demo-runbook`
- **Depends on:** #27, #33

## Why

- The panel judges what it sees in 15 minutes and how well you explain it.

## What to build

- [ ] Write a demo script with seeded data. Show these steps:
  - The worker ingests a fresh batch.
  - Three outlets' articles on one event become one story.
  - The snap appears in Hindi with every source linked.
  - A reader swipes, and the feed adapts.
  - "Why am I seeing this?" explains a card.
  - A breaking story arrives live.
  - A hostile article fails to take over the summariser.
- [ ] Write `docs/runbook.md`: start, stop, reseed, retrain and common failures.
- [ ] Complete `docs/ai-usage-log.md` and `docs/usability.md`.
- [ ] Write retro notes for each milestone.
- [ ] Add a screenshot of the final board.

## Files to create or update

- `docs/demo-script.md`: the demo steps, in order, with the data to use
- `docs/runbook.md`: how to start, stop, reseed and retrain the system
- `docs/ai-usage-log.md`: how the pod used AI tools, and what it fixed
- `docs/retro.md`: retro notes for each milestone

## How this fits the project

- This is the last step.
- The panel judges the project from this demo.

## How to test

**Step 1: Run the checks**

```bash
git clone https://github.com/gu-code-dev/newssnap-pod-a.git demo-check && cd demo-check
cp .env.example .env
docker compose --profile full up -d --build
# Follow docs/demo-script.md step by step, with a timer
```

**Step 2: Check the result**

- The demo runs from a clean clone.
- The demo ends within 15 minutes.
- Every member presents a part.

## Hints

- Practise the full demo twice before the panel.
- Record a backup video of the demo.
- Reseed the data before each run.

## Done when

- [ ] The demo runs from a clean clone with the documented commands.
- [ ] Every member presents a part.
- [ ] CI passes, and the maintainer merges the PR into `dev`.
- [ ] You can explain every line in Q&A.
BODY

echo "Done."
