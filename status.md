# Goat implementation status

Start at 100. All four features can run independently. On resume, use the selected row, the task checkboxes and its handoff. No implementation or test result is claimed by this initial plan.

| Feature | Command | State | Owner | Next task | Handoff within feature folder |
|---|---|---|---|---|---|
| [100-aspnet](specs/100-aspnet/tasks.md) | `/speckit-implement 100-aspnet` | In progress | Claude Code (session worker) | T010 · Operations tests | `handoff-100.md` |
| [101-python](specs/101-python/tasks.md) | `/speckit-implement 101-python` | Ready | Unassigned | T001 | `handoff-101.md` |
| [102-dotnet](specs/102-dotnet/tasks.md) | `/speckit-implement 102-dotnet` | Ready | Unassigned | T001 | `handoff-102.md` |
| [103-typescript](specs/103-typescript/tasks.md) | `/speckit-implement 103-typescript` | Ready | Unassigned | T001 | `handoff-103.md` |

Use Ready, In progress, Awaiting verification, Blocked or Complete. Update one row at a time. For a blocked task record the missing dependency and any independent next step in the handoff. Keep failed attempts and distinguish local results from observed deployment results.

## Handoff format

- Feature, owner, timestamp and source revision.
- Current state, last verified task and decisions still in force.
- Paths changed, test commands, outcomes and sanitised evidence references.
- Unresolved decisions, blockers, test environment and recovery steps.
- First unchecked task to resume and the exact next action.
