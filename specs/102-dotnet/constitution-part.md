# 102-dotnet · Local principles for ASP.NET Core

[Goat design](../../design/Goat-design.md) · [Agent instructions](../../AGENTS.md) · [Specification](spec.md)

## I. Preserve the native application

Host one Razor Page and the Minimal API in the same application. Exercise native Razor form handling and the JSON endpoints separately on Kestrel. Keep the implementation under `implementations/dotnet/`. Use the same business operations for both entry points. Limit the implementation to one page, one test identity and one Goat record. Keep new abstractions proportional to actual use.

## II. Make mutations unambiguous

Only successful saves, uploads, Eat and authorised reset can advance the revision. Store the data change and revision together. A fresh process must recover the committed state from SQLite. Never use startup to perform reset.

## III. Keep the control path private

The ordinary session cannot authorise fixture reset. Keep credentials, control authority and diagnostic records off the public page. The gateway, server and handler must remain independently observable. Goat cannot recognise markers or decide the WAF verdict.

## IV. Verify the deployed runtime

Round-trip a Razor edit through a Minimal API read and a JSON edit through a fresh page load. Compare Kestrel early rejection evidence with application validation and verify that API authentication failures retain the expected status. A pass against a local test double never substitutes for Kestrel evidence.

## Review

A change to shared behaviour belongs in the design and must be reconciled across implementations. Keep framework decisions local. Recheck these principles at planning, implementation and release review. Record unresolved conflicts and affected tasks in `handoff-102.md`.
