# Documentation Agent workshop

Start with `FACILITATOR-GUIDE.md`. Use the sample API at `../../src/OrderManagement.Api`.

The participant goal is to create a small .NET console application that:
1. Scans an explicitly selected repository folder.
2. Excludes generated folders and sensitive files.
3. Builds a bounded source context.
4. Calls an approved LLM endpoint.
5. Generates Markdown documentation into an output folder.
6. Validates claims against source files.

Recommended minimum output: `README.generated.md`, `Architecture.generated.md`, and `API.generated.md`.
