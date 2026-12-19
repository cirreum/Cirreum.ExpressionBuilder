namespace Cirreum.ExpressionBuilder;

public sealed class Person {
	public required string Id { get; init; }
	public string? Name { get; init; }
	public int Quantity { get; init; }
	public int? Score { get; init; }
	public DateTime? Joined { get; init; }
	public DateOnly Born { get; init; }
	public TimeOnly Starts { get; init; }
	public TimeSpan? Took { get; init; }
	public Color? Color { get; init; }
	public Address? Home { get; init; }
	public Address? Work { get; init; }
	public Person? Manager { get; init; }
	public List<Tag>? Tags { get; init; }
	public Tag[]? TagArray { get; init; }
}
