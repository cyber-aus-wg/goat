# 103-typescript · Local principles for TypeScript and Express

[Goat design](../../design/Goat-design.md) · [Agent instructions](../../AGENTS.md) · [Specification](spec.md)

## I. Preserve the native application

Serve a single HTML form page from Express. Exercise the running compiled application with native URL-encoded form, JSON and multipart processing. Keep the implementation under `implementations/typescript/`. Use the same business operations for both entry points. Limit the implementation to one page, one test identity and one Goat record. Keep new abstractions proportional to actual use.

## II. Make mutations unambiguous

Only successful saves, uploads, Eat and authorised reset can advance the revision. Store the data change and revision together. A fresh process must recover the committed state from SQLite. Never use startup to perform reset.

## III. Keep the control path private

The ordinary session cannot authorise fixture reset. Keep credentials, control authority and diagnostic records off the public page. The gateway, server and handler must remain independently observable. Goat cannot recognise markers or decide the WAF verdict.

## IV. Verify the deployed runtime

Run the compiled output under Node.js. Compare form, JSON and multipart middleware behaviour, including repeated values. Distinguish a server-level request rejection from an Express parser error and a handler rejection. A pass against a local test double never substitutes for Node.js evidence.

## Review

A change to shared behaviour belongs in the design and must be reconciled across implementations. Keep framework decisions local. Recheck these principles at planning, implementation and release review. Record unresolved conflicts and affected tasks in `handoff-103.md`.
