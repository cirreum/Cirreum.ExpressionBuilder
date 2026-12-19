namespace Cirreum.ExpressionBuilder;

using Cirreum.ExpressionBuilder.Common;
using Cirreum.ExpressionBuilder.Interfaces;

public sealed class FilterTests {

	private static readonly Person[] People = [
		new() { Id = "a", Name = "Bob", Quantity = 5, Score = 5, Color = Color.Red, Born = new(2000, 6, 1), Starts = new(10, 0), Took = TimeSpan.FromMinutes(5) },
		new() { Id = "b", Joined = new DateTime(2026, 1, 1) },
		new() { Id = "c", Name = "", Quantity = 1, Score = 0, Color = Color.Blue, Home = new() },
		new() {
			Id = "d", Name = " \t", Quantity = 9, Score = 9,
			Home = new() { City = "Rome", Region = new() { Code = "x" }, Tags = [new() { Name = "t" }] },
			Work = new() { City = "Oslo" },
			Tags = [new() { Name = "t" }],
			TagArray = [new() { Name = "t" }]
		},
		new() { Id = "e", Name = "bobby", Quantity = 7, Score = 7, Home = new() { Region = new() }, Tags = [], TagArray = [] }
	];

	private static string Matches(Filter<Person> filter) =>
		string.Concat(People.Where(filter).Select(p => p.Id));

	private static string Matches<T>(string property, IOperator operation, T? value = default, T? value2 = default) {
		var filter = new Filter<Person>();
		filter.By(new FilterStatement<T>(property, operation, value, value2, Connector.And));
		return Matches(filter);
	}

	[Theory]
	[InlineData("EqualTo", "bob", "a")]
	[InlineData("NotEqualTo", "bob", "bcde")]
	[InlineData("Contains", "BOB", "ae")]
	[InlineData("DoesNotContain", "bob", "bcd")]
	[InlineData("StartsWith", "bob", "ae")]
	[InlineData("EndsWith", "by", "e")]
	[InlineData("EqualTo", null, "b")]
	[InlineData("NotEqualTo", null, "acde")]
	[InlineData("IsNull", null, "b")]
	[InlineData("IsNotNull", null, "acde")]
	[InlineData("IsEmpty", null, "c")]
	[InlineData("IsNotEmpty", null, "ade")]
	[InlineData("IsNullOrWhiteSpace", null, "bcd")]
	[InlineData("IsNotNullNorWhiteSpace", null, "ae")]
	public void Text(string operation, string? value, string expected) {
		Matches("Name", Operators.FromName(operation), value).Should().Be(expected);
	}

	[Theory]
	[InlineData("EqualTo", 5, "a")]
	[InlineData("NotEqualTo", 5, "bcde")]
	[InlineData("GreaterThan", 5, "de")]
	[InlineData("GreaterThanOrEqualTo", 5, "ade")]
	[InlineData("LessThan", 5, "c")]
	[InlineData("LessThanOrEqualTo", 5, "ac")]
	[InlineData("EqualTo", null, "b")]
	[InlineData("NotEqualTo", null, "acde")]
	[InlineData("IsNull", null, "b")]
	[InlineData("IsNotNull", null, "acde")]
	public void Nullable_numbers(string operation, int? value, string expected) {
		Matches("Score", Operators.FromName(operation), value).Should().Be(expected);
	}

	[Theory]
	[InlineData("GreaterThan")]
	[InlineData("GreaterThanOrEqualTo")]
	[InlineData("LessThan")]
	[InlineData("LessThanOrEqualTo")]
	[InlineData("Between")]
	public void A_comparison_with_a_blank_value_matches_nothing(string operation) {
		Matches<int?>("Score", Operators.FromName(operation)).Should().BeEmpty();
		Matches<DateTime?>("Joined", Operators.FromName(operation)).Should().BeEmpty();
	}

	[Fact]
	public void Between_needs_both_values() {
		Matches<int?>("Score", Operators.Between, 5, 7).Should().Be("ae");
		Matches<int?>("Score", Operators.Between, 5, null).Should().BeEmpty();
		Matches<int?>("Score", Operators.Between, null, 7).Should().BeEmpty();
	}

	[Fact]
	public void A_nullable_enum_can_be_compared_to_null() {
		Matches<Enum>("Color", Operators.IsNull).Should().Be("bde");
		Matches<Enum>("Color", Operators.IsNotNull).Should().Be("ac");
		Matches<Enum>("Color", Operators.EqualTo, Color.Red).Should().Be("a");
	}

	[Fact]
	public void Lists_match_whether_or_not_the_types_are_nullable() {
		Matches("Quantity", Operators.In, new[] { 5, 9 }).Should().Be("ad");
		Matches("Quantity", Operators.In, new int?[] { 5, 9, null }).Should().Be("ad");
		Matches("Score", Operators.In, new[] { 5, 9 }).Should().Be("ad");
		Matches("Score", Operators.In, new int?[] { 5, 9 }).Should().Be("ad");
		Matches("Quantity", Operators.NotIn, new int?[] { 5, 9 }).Should().Be("bce");
		Matches("Score", Operators.NotIn, new[] { 5, 9 }).Should().Be("bce");
		Matches("Score", Operators.NotIn, new int?[] { 5, 9 }).Should().Be("bce");
	}

	[Fact]
	public void A_list_can_contain_null() {
		Matches("Score", Operators.In, new int?[] { 5, null }).Should().Be("ab");
		Matches("Score", Operators.NotIn, new int?[] { 5, null }).Should().Be("cde");
		Matches("Name", Operators.In, new[] { "Bob", null }).Should().Be("ab");
		Matches("Name", Operators.NotIn, new[] { "Bob", null }).Should().Be("cde");
		Matches("Name", Operators.NotIn, new[] { "Bob" }).Should().Be("bcde");
	}

	[Fact]
	public void A_negative_operator_matches_a_nested_value_that_is_missing() {
		Matches("Home.City", Operators.NotEqualTo, "rome").Should().Be("abce");
		Matches("Home.City", Operators.DoesNotContain, "rom").Should().Be("abce");
		Matches("Home.City", Operators.NotIn, new[] { "Rome" }).Should().Be("abce");
		Matches("Home.Region.Code", Operators.NotEqualTo, "x").Should().Be("abce");
		Matches<string>("Home.City", Operators.NotEqualTo, null).Should().Be("d");
		Matches<Enum>("Color", Operators.NotEqualTo, Color.Red).Should().Be("bcde");
	}

	[Fact]
	public void Dates_times_and_durations_can_be_compared() {
		Matches("Born", Operators.Between, new DateOnly(2000, 1, 1), new DateOnly(2000, 12, 31)).Should().Be("a");
		Matches("Starts", Operators.GreaterThan, new TimeOnly(9, 0)).Should().Be("a");
		Matches<TimeSpan?>("Took", Operators.LessThan, TimeSpan.FromHours(1)).Should().Be("a");
	}

	[Fact]
	public void The_text_shows_how_groups_are_combined() {
		var filter = new Filter<Person>();
		_ = filter.By("Id", Operators.EqualTo, "a").Or.By("Id", Operators.EqualTo, "d").Or.Group.By("Quantity", Operators.EqualTo, 9).And.Group;

		filter.ToString().Should().Be("(Id EqualTo a Or Id EqualTo d) Or (Quantity EqualTo 9)");
	}

	[Fact]
	public void A_nested_value_is_null_when_anything_above_it_is() {
		Matches<string>("Home.Region.Code", Operators.IsNull).Should().Be("abce");
		Matches<string>("Home.Region.Code", Operators.IsNullOrWhiteSpace).Should().Be("abce");
		Matches<string>("Home.Region.Code", Operators.IsNotNull).Should().Be("d");
		Matches("Home.City", Operators.EqualTo, "rome").Should().Be("d");
	}

	[Theory]
	[InlineData("Tags[Name]")]
	[InlineData("TagArray[Name]")]
	[InlineData("Home.Tags[Name]")]
	public void A_null_collection_matches_nothing(string property) {
		Matches(property, Operators.EqualTo, "t").Should().Be("d");
		Matches<string>(property, Operators.IsNull).Should().BeEmpty();
	}

	[Fact]
	public void Groups_are_combined() {
		var filter = new Filter<Person>();
		filter.By("Id", Operators.EqualTo, "a").Or.By("Id", Operators.EqualTo, "d").And.Group.By("Quantity", Operators.EqualTo, 9);

		Matches(filter).Should().Be("d");
	}

	[Fact]
	public void An_empty_group_is_ignored() {
		var filter = new Filter<Person>();
		_ = filter.By("Quantity", Operators.EqualTo, 5).And.Group;

		Matches(filter).Should().Be("a");
		Matches(new Filter<Person>()).Should().Be("abcde");
	}

}
