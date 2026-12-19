namespace Cirreum.ExpressionBuilder;

public sealed class Address {
	public string? City { get; init; }
	public Region? Region { get; init; }
	public List<Tag>? Tags { get; init; }
}
