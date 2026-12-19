namespace Cirreum.ExpressionBuilder;

using Cirreum.ExpressionBuilder.Resources;

public sealed class PropertyCollectionTests {

	private readonly PropertyCollection _properties = new(typeof(Person));

	[Theory]
	[InlineData("Name", typeof(string))]
	[InlineData("Score", typeof(int?))]
	[InlineData("Home.City", typeof(string))]
	[InlineData("Home.Region.Code", typeof(string))]
	[InlineData("Work.City", typeof(string))]
	[InlineData("Work.Region.Code", typeof(string))]
	[InlineData("Manager.Score", typeof(int?))]
	[InlineData("Manager.Manager.Home.City", typeof(string))]
	public void A_property_is_found_by_its_path(string id, Type type) {
		var property = this._properties[id];

		property!.Id.Should().Be(id);
		property.Name.Should().Be(id.Split('.')[^1]);
		property.MemberType.Should().Be(type);
	}

	[Theory]
	[InlineData("Missing")]
	[InlineData("Work")]
	[InlineData("Work.Missing")]
	[InlineData("Missing.City")]
	[InlineData("Name.Length")]
	[InlineData("Work.")]
	public void Anything_else_is_not(string id) {
		this._properties[id].Should().BeNull();
	}

	[Fact]
	public void A_type_that_contains_itself_is_listed_once() {
		this._properties.ToList().Select(p => p.Id).Should().OnlyHaveUniqueItems().And.NotContain(id => id.StartsWith("Manager"));
	}

}
