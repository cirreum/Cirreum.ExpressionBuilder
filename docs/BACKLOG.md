# Backlog

Deferred work for **Cirreum.ExpressionBuilder**. Items here are tracked but not yet ready
to ship — either because the cost outweighs the benefit in isolation, or
because they're waiting on a forcing function (a related change, a consumer
upgrade, a coordinated multi-repo rollout).

## How this file works

- Each item is a `###` heading so it can be linked to and parsed.
- Each item declares **`SemVer:`** (`Patch` | `Minor` | `Major` | `Unspecified`),
  **`Trigger:`** (the human-readable condition that will make it ready), and
  **`Noted:`** (the date the item was added). Write them one per line, with or
  without a leading `- ` bullet — both parse:

  ```markdown
  ### A short imperative title

  **SemVer:** Patch
  **Trigger:** What will make this ready.
  **Noted:** 2026-01-01

  What the work is and why it was deferred.
  ```
- The Cirreum DevOps release scripts (`PatchRelease`, `MinorRelease`,
  `MajorRelease`) surface items at-or-below the requested bump level so the
  operator can decide whether to fold them in before tagging.
- Items that ship: move from this file to `docs/CHANGELOG.md` under
  `[Unreleased]`. Items that grow into design discussions: promote to an ADR.

- **File cross-repo work in the repo where it *starts*** — the lowest layer in the
  chain — not only where the symptom is felt. Releases climb bottom-up, so an item
  filed only at the top surfaces after every rung it depends on has already shipped.

## Queued

### Match rows without a value by "not equal" and "does not contain"

**SemVer:** Major
**Trigger:** 2.0 (.NET 11).
**Noted:** 2026-12-19

`NotEqualTo`, `DoesNotContain` and `NotIn` leave out rows whose own value is `null`, as SQL does. In a list on screen,
people expect "does not contain X" to include them.

### Compare DateOnly, TimeOnly and TimeSpan

**SemVer:** Minor
**Trigger:** 2.0 (.NET 11).
**Noted:** 2026-12-19

They support only `EqualTo` and `NotEqualTo`. Add them to the range operators.

### Small corrections for the major

**SemVer:** Major
**Trigger:** 2.0 (.NET 11).
**Noted:** 2026-12-19

- Remove `[Serializable]` from the public types.
- `Filter.ToString()` leaves out the connector between groups.
- `char` is offered the text operators, and most of them throw for it.
