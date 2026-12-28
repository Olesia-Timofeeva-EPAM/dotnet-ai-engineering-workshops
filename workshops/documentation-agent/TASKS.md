# Participant tasks

## Task 1 — Safe scanner
Create `RepositoryScanner` with `ScanAsync(rootPath)` returning a list of `{ RelativePath, Content }`.

Acceptance criteria:
- Root path is explicit.
- Only allowlisted extensions are read.
- `bin`, `obj`, `.git`, `node_modules` and secret-like files are excluded.
- Files outside root are rejected.
- Per-file and total character limits are enforced.
- The scanner reports skipped files and reasons.

## Task 2 — Context builder
Create `CodeContextBuilder` that prioritizes:
1. `Program.cs` and `.csproj`
2. Controllers
3. DTOs
4. Domain models
5. Services and interfaces
6. Repository implementations
7. `architecture-guidelines.md`

Acceptance criteria:
- Each source section includes its relative path.
- Context never exceeds the configured maximum.
- Omitted files are listed in metadata.

## Task 3 — Documentation generator
Use the approved `IChatClient` provider integration or the preconfigured workshop adapter.

Request structured output:
- `readmeMarkdown`
- `architectureMarkdown`
- `apiMarkdown`

Acceptance criteria:
- Model and endpoint configuration are not hardcoded.
- Errors/timeouts are handled.
- Output is parsed/validated before writing.
- The app does not execute model-produced code.

## Task 4 — Write and verify
Save outputs under `docs/generated/` and run the verification checklist in the facilitator guide.
