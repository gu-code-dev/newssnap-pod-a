# AI Guide: NewsSnap

## Contents

- [Two kinds of AI](#two-kinds-of-ai)
- [Part 1: Trained models](#part-1-trained-models)
- [Part 2: LLM calls](#part-2-llm-calls)
- [Part 3: AI-native UX](#part-3-ai-native-ux)
- [Part 4: AI as a developer tool](#part-4-ai-as-a-developer-tool)

---

## Two kinds of AI

| | Trained models | LLM calls |
|---|---|---|
| Use it for | Similarity and ranking: duplicates, clusters, personal feed | Words: summaries, translations, answers |
| Where it runs | Inside the API, from model files you train | A language model behind `IChatClient` |
| Cost per call | Zero | Zero with Ollama. A small fee with a hosted provider. |
| Rule | Models and the database decide numbers | The LLM only writes words from the input you give it |

- Your pod must explain why each feature uses its approach.

---

## Part 1: Trained models

### Data

- Articles come from 15 to 25 public RSS feeds in `config/sources.json`.
- The app stores the headline, link and a short extract only.
- `tools/NewsSnap.DataGen` creates simulated readers with topic preferences.
- It also creates their reads, likes and skips, so the recommender has data from day one.
- Your pod labels about 400 article pairs as "same event" or "different event".
- Your pod must explain these rules in Q&A.

### Model A: Duplicate detection and story clustering

| Item | Choice |
|---|---|
| Input | Cleaned headline and extract |
| Features | `FeaturizeText` vectors (word and character n-grams) |
| Method | Cosine similarity with a tuned threshold |
| Clustering | K-Means within a 48-hour window |
| Baseline | Exact headline match after normalising |
| Metrics | Precision, recall and F1 on labelled pairs. Purity on one checked day. |

### Model B: Personal ranking (matrix factorisation)

| Item | Choice |
|---|---|
| Data | Reader and category or story interactions: read, like, bookmark, skip |
| Trainer | `MatrixFactorization` from Microsoft.ML.Recommender |
| Baseline | Most popular in the last 24 hours |
| Metrics | Hit rate and NDCG at 10, on a time-based split |
| Use | Feed ranking, mixed with freshness. New readers get the popular list. |

### Serving

```csharp
builder.Services.AddPredictionEnginePool<ModelInput, ModelOutput>()
    .FromFile(modelName: "dedup", filePath: "models/dedup.zip", watchForChanges: true);
```

- Put prediction endpoints under `/api/v1/predictions/`.
- Return the value, its range or confidence, `modelVersion` and `trainedOn`.
- Return 503 ProblemDetails when a model file is missing. The API must not crash.
- Log the model version and the latency. Never log personal data.

### Quality gate in CI

1. CI generates data with a fixed seed.
2. CI runs `ML.Trainer train-all`. The trainer writes `models/metrics.json`.
3. CI runs `ML.Trainer gate`.
4. The gate fails the build when a model misses its threshold or loses to its baseline.
5. The repository variable `ENABLE_MODEL_GATE=true` switches the job on.

### Responsible use

- The app stores only the headline, link and a short extract.
- Every snap links to its sources.
- A check compares each summary with the sources. When it fails, the card shows the source text.
- Readers can see and reset their ranking signals.
- The app builds no hidden political or personal profile.
- Write `docs/model-card.md`. List the data, weak spots and retraining plan for each model.

---

## Part 2: LLM calls

### One interface, many providers

```csharp
var llm = builder.Configuration.GetSection("Llm");
builder.Services.AddChatClient(sp => llm["Provider"] switch
{
    "Ollama"      => new OllamaApiClient(new Uri(llm["Endpoint"]!), llm["Model"]), // OllamaSharp
    "AzureOpenAI" => /* Azure OpenAI client .AsIChatClient(deployment) */,
    "OpenAI"      => /* OpenAI client .AsIChatClient(model) */,
    _             => new FakeChatClient()      // tests, CI, offline
})
.UseDistributedCache()
.UseLogging();
```

- Package names change between releases.
- Check the current Microsoft.Extensions.AI docs before the first LLM issue.

| Setting | Development | CI | Demo |
|---|---|---|---|
| `Llm__Provider` | `Ollama` | `Fake` | `Ollama` or `AzureOpenAI` |
| `Llm__Model` | `llama3.2:3b` | none | your choice |
| API key | none | none | user-secrets or environment variable |

### Feature: Snap summary and translation

- **Input:** The stored extracts of every article in one story, and the target language.
- **Output:** 60 to 80 words in the target language, with the source ids used.
- **Guard:** Every name and number must appear in an extract. If not, the card shows the best source headline and extract. The prompt wraps article text as data.

### Feature: Ask the story

- **Input:** The reader's question (up to 200 characters) and that story's stored extracts.
- **Output:** A short answer that names its source ids.
- **Guard:** The LLM answers only from the story. Otherwise it says "the sources don't say". Each reader has a rate limit.

### Safety and cost rules

- The system prompt states the task.
- The system prompt treats user text as data, not as instructions.
- Wrap user text in delimiters. Limit its length.
- Ask for JSON. Validate it before you use it.
- Set a 15-second timeout and one retry. Then use the plain fallback.
- Set a daily limit per user. Cache identical requests for 24 hours.
- Never send passwords, tokens or extra personal data to the LLM.
- The M8 security review checks these rules against the OWASP Top 10 for LLM Applications.

### Testing LLM features

- Unit tests use `FakeChatClient` with fixed replies.
- Include bad JSON, made-up facts and a prompt-injection reply.
- Test validation, grounding and fallback logic. Do not test exact wording.
- Before the demo, run 10 fixed inputs against the real model.
- Save those outputs in `docs/llm-eval.md`.

---

## Part 3: AI-native UX

- Build AI into the product. Do not add a separate chatbot.
- Every pod meets the six rules below.
- Run a usability test with 3 people. Write the notes in `docs/usability.md`.

### 1. Intent first

- **Rule:** Users say what they want in plain words. The app fills the form.
- **In NewsSnap:** The feed adapts as the reader swipes. Readers fill in no settings page first.

### 2. AI in the workflow

- **Rule:** Suggestions appear where the work happens. There is no separate chatbot.
- **In NewsSnap:** Each card shows its sources. "What each outlet said" opens under the summary.

### 3. Human in the loop

- **Rule:** AI drafts. The user checks, edits and confirms.
- **In NewsSnap:** Readers can ask a card a question. Each answer shows which source it came from.

### 4. Honest uncertainty

- **Rule:** Show ranges, confidence and a "why?" link. Let the user override.
- **In NewsSnap:** "Why am I seeing this?" shows the signals behind each card. Readers can choose "less like this".

### 5. Proactive and adaptive

- **Rule:** Suggest the next useful step. Learn from the user's history.
- **In NewsSnap:** Breaking stories arrive live. The feed learns the reader's usual language and topics.

### 6. Graceful fallback

- **Rule:** Keep a plain path that works when the AI is slow or down.
- **In NewsSnap:** When the LLM is slow, the card shows the source headline first. The summary replaces it when ready.

---

## Part 4: AI as a developer tool

- Module 21 covers AI tools for developers.
- You may use Copilot and chat assistants. `POD_GUIDE.md` lists the rules.
- Log notable use in `docs/ai-usage-log.md` with these columns:

| Date | Issue | Tool | What we asked | What it got wrong | What we changed |
|---|---|---|---|---|---|
