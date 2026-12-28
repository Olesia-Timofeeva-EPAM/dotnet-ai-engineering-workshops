# Solution Architect workshop feature brief

## Business request
Implement an order notification capability.

When an order changes status, the customer should receive a notification. The first release should support email. The design should allow additional channels such as SMS later.

Requirements:
- Notify customers when an order changes status.
- Support configurable customer notification preferences.
- Retry transient delivery failures.
- Avoid sending duplicate notifications for the same order-status event.
- Keep notification delivery from slowing down the order status API.
- Provide a way to inspect notification delivery status.

## Constraints
- Existing sample API is ASP.NET Core.
- Existing persistence is in-memory and is not production-ready.
- No email provider, message broker, database, or authentication integration currently exists in the sample.
- The proposal must distinguish current components from proposed components.

## Expected architecture proposal
- Context and assumptions
- Functional and non-functional requirements
- Component responsibilities
- Mermaid component and sequence diagrams
- Proposed API contracts
- Proposed data model
- Event/message contract
- Retry and idempotency strategy
- Security and privacy considerations
- Failure modes and operational observability
- Risks and trade-offs
- Ordered implementation plan with acceptance criteria
- Open questions for product/security/platform owners
