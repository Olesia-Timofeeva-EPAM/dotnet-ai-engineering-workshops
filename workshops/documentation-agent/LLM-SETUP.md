# LLM access — organizer decision required

This file intentionally does not prescribe an unapproved provider or model.

## Preferred enterprise pattern
Use an EPAM-approved enterprise AI gateway or Azure OpenAI/Azure AI Foundry resource, if the relevant EPAM platform, security, privacy, procurement, and legal owners confirm it is approved for this use case.

Ask the service owner for:
- Approved endpoint/base URL.
- Approved model or deployment name.
- Authentication method (prefer managed identity or organizational SSO/token flow where supported).
- Network allowlist/proxy requirements.
- Data classification permitted for prompts.
- Retention, logging, residency, and abuse-monitoring rules.
- Rate limits, token limits, quota, and cost owner.
- Whether participant access can be provisioned individually or via a workshop backend.

## Do not assume
- That an employee's ChatGPT subscription includes API access.
- That a personal OpenAI API key is approved for EPAM work.
- That Azure OpenAI is automatically approved merely because EPAM uses Azure.
- That a public model endpoint may receive internal source code.
- That one shared API key may be distributed to all attendees.

## Safe workshop fallback
Use only the synthetic sample project in this repository. If enterprise endpoint access is not ready, use a facilitator-controlled demo with pre-generated output, or an explicitly approved public endpoint with synthetic data and individual controlled credentials. Do not bypass company controls to keep the workshop running.

## Configuration pattern
Keep settings in environment variables or a local user-secrets store. Example names (placeholders only):

```text
LLM_ENDPOINT=
LLM_MODEL=
LLM_API_KEY=
```

Do not commit `.env`, keys, tokens, or local secret files. Prefer the organization's approved identity-based authentication over API keys where available.
