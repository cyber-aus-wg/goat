# 100-aspnet · Local principles for ASP.NET Framework 4.8.1

[Goat design](../../design/Goat-design.md) · [Agent instructions](../../AGENTS.md) · [Specification](spec.md)

## I. Preserve the native application

Web Forms server controls must submit genuine postbacks with ViewState and event validation enabled. A browser API call cannot stand in for this test. Keep the implementation under `implementations/aspnet/`. Use the same business operations for both entry points. Limit the implementation to one page, one test identity and one Goat record. Keep new abstractions proportional to actual use.

## II. Make mutations unambiguous

Only successful saves, uploads, Eat and authorised reset can advance the revision. Store the data change and revision together. A fresh process must recover the committed state from SQLite. Never use startup to perform reset.

## III. Keep the control path private

The ordinary session cannot authorise fixture reset. Keep credentials, control authority and diagnostic records off the public page. The gateway, server and handler must remain independently observable. Goat cannot recognise markers or decide the WAF verdict.

## IV. Verify the deployed runtime

Capture a real postback, verify framework state fields were present without storing their contents, and match it to one handler call. Compare with an equivalent Web API 2 transaction. Check an early IIS denial separately. A pass against a local test double never substitutes for IIS on Windows Server 2025 evidence.

## Review

A change to shared behaviour belongs in the design and must be reconciled across implementations. Keep framework decisions local. Recheck these principles at planning, implementation and release review. Record unresolved conflicts and affected tasks in `handoff-100.md`.
