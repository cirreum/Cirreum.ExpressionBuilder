# Cirreum.ExpressionBuilder 2.0.0-preview.1 — "not equal" includes rows without a value

The first preview of Cirreum.ExpressionBuilder 2.0.0, the package's move to .NET 11.

## What's in this preview

**Targets `net11.0`.** `net10.0` applications stay on 1.x, which continues to be serviced.

**"Not equal to X" and "does not contain X" include rows without a value.** They used to leave them out, as SQL does. The
same goes for `NotIn`, and for a nested property when an object above it is null.

**`DateOnly`, `TimeOnly` and `TimeSpan` can be compared**, with `GreaterThan`, `LessThan`, `Between` and the rest.

**`In` and `NotIn` treat a `null` in the list like any other value.**

**A custom operator implements one `GetExpression` instead of two.** The second was never called.

**`Filter.ToString()` shows how groups are combined.**

## Compatibility

Breaking: see [MIGRATION-v2.md](MIGRATION-v2.md). This is a prerelease; the 2.0.0 surface may still change
before GA.

## See also

- [MIGRATION-v2.md](MIGRATION-v2.md)
- [CHANGELOG.md](CHANGELOG.md) — `[Unreleased]` collects every 2.0.0 change across the previews.
