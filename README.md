# Cirreum.ExpressionBuilder

[![NuGet Version](https://img.shields.io/nuget/v/Cirreum.ExpressionBuilder.svg?style=flat-square)](https://www.nuget.org/packages/Cirreum.ExpressionBuilder/)
[![NuGet Downloads](https://img.shields.io/nuget/dt/Cirreum.ExpressionBuilder.svg?style=flat-square)](https://www.nuget.org/packages/Cirreum.ExpressionBuilder/)
[![GitHub Release](https://img.shields.io/github/v/release/cirreum/Cirreum.ExpressionBuilder?style=flat-square)](https://github.com/cirreum/Cirreum.ExpressionBuilder/releases)
[![.NET](https://img.shields.io/badge/.NET-11.0-003D8F?style=flat-square)](https://dotnet.microsoft.com/)

A powerful, fluent C# library for dynamically building LINQ expressions and lambda functions. Build complex queries programmatically from property names and values known only at run time.

## Features

- **Fluent API**: Intuitive, chainable syntax for building complex filters
- **Checked Types**: A value or operator that does not suit the property fails when the filter is built
- **Dynamic Querying**: Build expressions from user input, configuration, or runtime conditions
- **Null Safety**: Automatic null-checking prevents runtime exceptions
- **Collection Support**: Query nested collections and complex object graphs
- **Extensible**: Create custom operators for domain-specific filtering
- **Query Providers**: Converts to an expression tree for `IQueryable`, within the limits of the provider
- **Client-Side Ready**: Perfect for Blazor and other client-side scenarios where dynamic filtering needs to be built from user input

## Quick Start

### Installation

```bash
dotnet add package Cirreum.ExpressionBuilder
```

### Basic Usage

```csharp
using Cirreum.ExpressionBuilder;

// Simple property filtering
var filter = new Filter<Person>();
filter.By("Age", Operators.GreaterThan, 18)
      .And.By("Name", Operators.Contains, "John");

var adults = people.Where(filter).ToList();
```

### Complex Queries

```csharp
// Grouped conditions with nested properties
var filter = new Filter<Person>();
filter.By("Age", Operators.Between, 18, 65)
      .And.Group
          .By("Department.Name", Operators.EqualTo, "Engineering")
          .Or.By("Department.Name", Operators.EqualTo, "Product")
      .And.By("Contacts[Type]", Operators.EqualTo, ContactType.Email);

var results = employees.Where(filter).ToList();
```

## Property Conventions

The library uses a simple convention for referencing properties:

| Pattern | Example | Description |
|---------|---------|-------------|
| `PropertyName` | `"Age"` | Direct property access |
| `Parent.Property` | `"Department.Name"` | Nested object properties |
| `Collection[Property]` | `"Contacts[Email]"` | Any item of the collection matches |

## Supported Operations

Text is compared without regard to case, except by `IsEmpty`, `IsNotEmpty`, `In` and `NotIn`.

### Text Operations

- `Contains`, `DoesNotContain`
- `StartsWith`, `EndsWith`
- `EqualTo`, `NotEqualTo`
- `IsEmpty`, `IsNotEmpty`
- `IsNull`, `IsNotNull`
- `IsNullOrWhiteSpace`, `IsNotNullNorWhiteSpace`

### Numeric, Date and Time Operations

- `EqualTo`, `NotEqualTo`
- `GreaterThan`, `GreaterThanOrEqualTo`
- `LessThan`, `LessThanOrEqualTo`
- `Between`

A range comparison (`GreaterThan`, `LessThan`, `Between` and so on) with a blank (`null`) value matches nothing.

`NotEqualTo`, `DoesNotContain` and `NotIn` match a property without a value: one that is `null`, or that belongs to an
object that is `null`. To leave those out, add `.And.By("Name", Operators.IsNotNull)`. `In` and `NotIn` treat a `null` in the list
like any other value.

### Collection Operations

- `In`, `NotIn` (check if a value exists in an array of values)

### Boolean Operations

- `EqualTo`, `NotEqualTo`

## Advanced Examples

### Dynamic Filtering from User Input

```csharp
public IQueryable<Product> FilterProducts(IQueryable<Product> products, 
                                        FilterRequest request)
{
    var filter = new Filter<Product>();
    
    // Statements are combined with And unless Or is used
    if (request.CategoryId.HasValue) {
        filter.By("CategoryId", Operators.EqualTo, request.CategoryId.Value);
    }

    if (request.MinPrice.HasValue) {
        filter.By("Price", Operators.GreaterThanOrEqualTo, request.MinPrice.Value);
    }

    if (request.MaxPrice.HasValue) {
        filter.By("Price", Operators.LessThanOrEqualTo, request.MaxPrice.Value);
    }

    return products.Where(filter);
}
```

### Grouping Conditions

```csharp
var filter = new Filter<Employee>();

// (Department = 'IT' OR Department = 'Engineering') 
// AND (Status = 'Active' AND HireDate > '2020-01-01')
filter.By("Department", Operators.EqualTo, "IT")
      .Or.By("Department", Operators.EqualTo, "Engineering")
      .And.Group
          .By("Status", Operators.EqualTo, "Active")
          .And.By("HireDate", Operators.GreaterThan, new DateTime(2020, 1, 1));

var results = employees.Where(filter).ToList();
```

### Custom Operators

Create domain-specific operators for specialized filtering:

```csharp
using Cirreum.ExpressionBuilder;
using Cirreum.ExpressionBuilder.Common;
using System.Linq.Expressions;

public class IsMultipleOf : OperatorBase
{
    public IsMultipleOf() : base("IsMultipleOf", 1, TypeGroup.Number) { }

    public override Expression GetExpression(MemberExpression member, ConstantExpression constant1, ConstantExpression constant2) =>
        Expression.Equal(
            Expression.Modulo(member, constant1),
            Expression.Constant(Convert.ChangeType(0, member.Type)));
}

// Register it once, at startup
Operators.LoadOperators([new IsMultipleOf()]);

filter.By("Quantity", new IsMultipleOf(), 5);
```
## Query Providers

A filter converts to an expression tree, so it can be passed to the `Where` method of an `IQueryable`. The provider has
to be able to translate it. Entity Framework Core translates the number, date, boolean, null and list operations. It does
**not** translate `EqualTo`, `NotEqualTo`, `Contains`, `DoesNotContain`, `StartsWith` and `EndsWith` on **text**, because they
ignore case by means of `StringComparison`; such a query throws. Apply those to data already in memory, or write them in
the query itself.
## Performance Considerations

- A `Filter<T>` is compiled each time it is converted to a delegate. To reuse it, keep the result:
  `Func<Person, bool> predicate = filter;`
- Use `IQueryable` interfaces for database queries to ensure server-side execution
- Complex nested queries may benefit from database indexes on filtered properties

## Error Handling

The library provides detailed exceptions for common issues:

- `UnsupportedOperationException`: Operation not supported for the property type
- `PropertyValueTypeMismatchException`: Type mismatch between property and filter value
- `WrongNumberOfValuesException`: Incorrect number of values for an operation

## Thread Safety

`Filter<T>` instances are not thread-safe. Create separate instances for concurrent operations or use appropriate synchronization.

## Acknowledgments

This library builds upon the excellent foundation provided by [David Belmont's ExpressionBuilder](https://github.com/dbelmont/ExpressionBuilder). We've extended and modernized the codebase while maintaining the core philosophy of simple, powerful expression building.
