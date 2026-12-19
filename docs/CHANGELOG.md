# Cirreum.ExpressionBuilder Changelog

All notable changes to **Cirreum.ExpressionBuilder** are documented in this file.

Format: [Keep a Changelog](https://keepachangelog.com/en/1.1.0/) — [SemVer](https://semver.org/spec/v2.0.0.html).

---

## [Unreleased]

## [1.0.109] - 2026-12-19

### Fixed

- `IsNullOrWhiteSpace` matches text made only of white space, and `IsNotNullNorWhiteSpace` no longer does.
- `Between`, `Contains`, `DoesNotContain`, `In` and `NotIn` have display names. Filter lists showed `DoesNotContain`.
- `GreaterThan`, `GreaterThanOrEqualTo`, `LessThan`, `LessThanOrEqualTo` and `Between` match nothing when the value is
  blank. On a nullable property they threw.
- `FilterStatement<Enum>` accepts `IsNull` and `IsNotNull`, for a nullable enum property.
- `PropertyCollection` finds a property by its path when the type holding it occurs more than once, such as `Work.City`
  next to `Home.City`.
- `IsNull` and `IsNullOrWhiteSpace` on a property several levels down match when any level above it is null.
- A filter on the items of a collection (`Tags[Name]`) matches nothing when the collection is null, where it threw. It
  also works on arrays and on the collection of a nested object (`Home.Tags[Name]`).
- `In` and `NotIn` accept a list whose type is nullable when the property is not, and `NotIn` one for a nullable property.
- A group without statements is ignored. It threw.
- The README no longer says that Entity Framework translates text operations, and its samples compile.

### Updated

- Added a test project.
