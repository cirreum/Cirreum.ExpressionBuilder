# Cirreum.ExpressionBuilder v1 → v2 Migration

## Why v2

v2 is the package's move to .NET 11. The negative operators also change: "not equal to X" and "does not contain X" now
include rows without a value, which is what people expect of a filter on a list.

## Breaking Changes — Find/Replace Table

| Removed or changed | Replace with |
|---|---|
| `net10.0` | `net11.0`. A `net10.0` application stays on 1.x. |
| `NotEqualTo`, `DoesNotContain` and `NotIn` leave out `null` | Add `.And.By("Name", Operators.IsNotNull)` where those rows should stay out. |
| `In` on a nullable property ignores a `null` in the list | Remove the `null` from the list. |
| Text operators on `char` | `EqualTo` and `NotEqualTo` |
| `GetExpression(Expression, …)` on `IOperator` and `OperatorBase` | Nothing. Delete it from custom operators; only `GetExpression(MemberExpression, …)` was ever called. |
| `IOperatorHelper` | Nothing. Use the static `Operators` and `OperationHelper`. |
| `[Serializable]` on the public types | Nothing. `BinaryFormatter` is gone from .NET. |

## New Capabilities

| Capability | Use |
|---|---|
| Range operators for `DateOnly`, `TimeOnly` and `TimeSpan` | `filter.By("Born", Operators.Between, from, to)` |
| `null` for text in `EqualTo` and `NotEqualTo` | Same as `IsNull` and `IsNotNull` |

## Migration Walkthrough

1. **Target `net11.0`** and use the .NET 11 SDK.
2. **Review filters that use a negative operator**, above all on an `IQueryable`, where they can now return many more rows.
   Add `IsNotNull` where rows without a value should stay out.
3. **Delete the second `GetExpression` from custom operators.** The compiler reports it as having nothing to override.
4. **Review custom operators that set `expectNullValues`.** If one also takes a value, it now matches a nullable property
   without a value.

## What Didn't Change

- How filters are written, and the property conventions.
- `EqualTo`, `Contains` and the other positive operators.

## Downstream Package Impact

`Cirreum.Components.WebAssembly` moves to `net11.0` with its own major. The column filters of its `DataGrid` then include
rows without a value for "Not equal to" and "Does not contain".
