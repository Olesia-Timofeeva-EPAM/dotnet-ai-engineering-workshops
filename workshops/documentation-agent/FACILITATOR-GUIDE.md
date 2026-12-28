# Facilitator guide — Build Your AI Documentation Agent

**Duration:** 2 hours  
**Audience:** .NET developers, QA automation engineers, tech leads, architects  
**Format:** teams of 2–4 people  
**Outcome:** each team builds a small .NET tool that scans a sample repository and generates a README, architecture overview, and API reference with an LLM.

## Before the workshop

### Organizer checklist
- Confirm the LLM endpoint/model and participant access with the relevant EPAM platform/security owners. See `LLM-SETUP.md`.
- Use only the synthetic sample code in this repository.
- Prepare a working starter branch or a facilitator solution in case setup takes longer than expected.
- Verify the .NET SDK and package restore on the room network.
- Prepare a short demo of the expected generated Markdown.
- Ask participants to bring a laptop with .NET 10 SDK, an IDE, and Git.

### Recommended technical shape
Keep the first workshop deliberately small:
- .NET console application.
- A safe repository scanner.
- A deterministic context builder.
- An LLM call through `Microsoft.Extensions.AI` (`IChatClient`) and the approved provider integration.
- Markdown output files.
- A human verification checklist.

Do not introduce embeddings, vector databases, multi-agent orchestration, or autonomous tool execution in this first session. Explain that these are possible next steps, not prerequisites for a useful documentation assistant.

## Minute-by-minute runbook

### 00:00–00:08 — Welcome and show the result
Show three example deliverables:
1. `README.generated.md`
2. `Architecture.generated.md`
3. `API.generated.md`

Ask participants what they would expect a documentation assistant to get wrong. Capture answers such as invented persistence, missing endpoints, and incorrect business rules.

### 00:08–00:15 — Explain the pipeline
Draw this flow:
Repository -> Safe file scanner -> Context builder -> LLM -> Structured result -> Markdown files -> Human review.

Emphasize:
- Source code is untrusted input.
- Never include secrets or production code.
- Context limits matter.
- The model can be wrong; generated docs are drafts.
- The first version is a bounded repository summarizer, not a full RAG system.

### 00:15–00:25 — Setup and run the sample
Participants:
1. Clone the repository.
2. Check `dotnet --info` (must show .NET 10 SDK).
3. Run the API using the root README instructions.
4. Call `/health` and `GET /api/orders`.
5. Open the `src/OrderManagement.Api` folder in their IDE.
6. Create a separate console project named `DocumentationAgent` (or use the supplied starter if organizer provides one).

Facilitator checks that everyone can run the sample before proceeding. Keep a pre-restored starter package ready.

### 00:25–00:40 — Implement safe repository scanning
Participants implement a scanner that:
- Accepts a repository root path.
- Allows only `.cs`, `.csproj`, `.json` (excluding secrets), and `.md` files.
- Excludes `.git`, `bin`, `obj`, `node_modules`, and `**/secrets*`.
- Rejects paths outside the selected root.
- Enforces a per-file and total character limit.
- Returns relative path plus file contents.

Ask: "Why is an allowlist safer than reading every file?" Expected answer: it reduces accidental disclosure of secrets, binaries, and irrelevant files.

### 00:40–00:55 — Build context selection
Start with deterministic selection, not embeddings:
- Always include `.csproj`, `Program.cs`, architecture guidelines.
- Include controllers, DTOs, domain models, interfaces, services and repository implementations.
- Include relevant configuration keys only after redaction; for this exercise omit appsettings files entirely.
- Add each file path as a heading.
- Stop at a configured total context budget and report omitted files.

Explain that a larger codebase needs symbol extraction, chunking, retrieval, or RAG. Do not add that complexity in this first 2-hour exercise.

### 00:55–01:15 — Connect the model and generate README
Participants configure the approved model client using the supplied provider-specific starter. Keep endpoint, deployment/model name, and credential outside source control.

Prompt requirements:
- Document only facts evidenced by supplied files.
- Cite relative file paths and symbols for important claims.
- Separate observed facts, assumptions, and unknowns.
- Never invent database, authentication, broker, or external provider integrations.
- Return exactly one structured JSON object with `readmeMarkdown`, `architectureMarkdown`, and `apiMarkdown`.

First generate README only if the full three-file response is too large. Show the request and response shape; do not hardcode a secret in code or slides.

### 01:15–01:30 — Generate architecture and API docs
Use the same selected context to generate:
- Architecture overview and Mermaid component diagram.
- Endpoint table with HTTP method, route, inputs, outputs, and observed status codes.
- Domain model summary.
- Known limitations and unknowns.

Save the files under `docs/generated/`. Never overwrite the source README.

### 01:30–01:42 — Verification challenge
Give teams this checklist:
- Does the agent claim SQL/EF Core exists? It should not.
- Does it claim authentication exists? It should not.
- Are all listed routes present in `OrdersController`?
- Does it correctly identify the in-memory repository?
- Does it describe status updates accurately?
- Does the Mermaid diagram render?

Participants must correct the prompt or context builder and regenerate.

### 01:42–01:52 — Bonus challenge
Choose one:
- Add a maximum file count and token/context budget.
- Extract class/interface names using Roslyn.
- Add a "source evidence" section with file paths and symbols.
- Add a fourth `BusinessFlows.md` artifact.

### 01:52–02:00 — Demo and close
Each team has 60–90 seconds to show generated files and one hallucination or limitation they caught. Close with the distinction between deterministic code analysis and probabilistic model-generated explanation.

## Success criteria
A team succeeds when it can run the console app, select this repository, generate at least README/architecture/API Markdown, and identify at least one incorrect or unsupported claim before accepting the output.
