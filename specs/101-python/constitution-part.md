# 101-python · Local principles for Python and Flask

[Goat design](../../design/Goat-design.md) · [Agent instructions](../../AGENTS.md) · [Specification](spec.md)

## I. Preserve the native application

Use Jinja-rendered forms, Flask sessions and Werkzeug request processing. Exercise a real Gunicorn deployment separately from the Flask test client. Keep the implementation under `implementations/python/`. Use the same business operations for both entry points. Limit the implementation to one page, one test identity and one Goat record. Keep new abstractions proportional to actual use.

## II. Make mutations unambiguous

Only successful saves, uploads, Eat and authorised reset can advance the revision. Store the data change and revision together. A fresh process must recover the committed state from SQLite. Never use startup to perform reset.

## III. Keep the control path private

The ordinary session cannot authorise fixture reset. Keep credentials, control authority and diagnostic records off the public page. The gateway, server and handler must remain independently observable. Goat cannot recognise markers or decide the WAF verdict.

## IV. Verify the deployed runtime

Submit the same Unicode edit as a Jinja form and JSON request. Compare a Flask test-client result with real Gunicorn behaviour for duplicate values and file-size limits. Correlate Gunicorn receipts independently. A pass against a local test double never substitutes for Gunicorn evidence.

## Review

A change to shared behaviour belongs in the design and must be reconciled across implementations. Keep framework decisions local. Recheck these principles at planning, implementation and release review. Record unresolved conflicts and affected tasks in `handoff-101.md`.
