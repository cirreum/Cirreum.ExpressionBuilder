namespace Cirreum.ExpressionBuilder;

using Cirreum.ExpressionBuilder.Helpers;
using Cirreum.ExpressionBuilder.Resources;

public sealed class OperationHelperTests {

	[Fact]
	public void Every_operator_has_a_display_name() {
		OperationHelper.Operators.Where(o => OperationStrings.ResourceManager.GetString(o.Name) is null)
			.Should().BeEmpty();
		Operators.DoesNotContain.GetDescription(OperationStrings.ResourceManager).Should().Be("Does not contain");
	}

	[Fact]
	public void A_character_is_offered_only_the_operators_that_work_for_it() {
		OperationHelper.SupportedOperators(typeof(char)).Should().BeEquivalentTo([Operators.EqualTo, Operators.NotEqualTo]);
	}

	[Fact]
	public void Null_checks_are_offered_where_a_value_can_be_null() {
		OperationHelper.SupportedOperators(typeof(Color?)).Should().Contain(Operators.IsNull);
		OperationHelper.SupportedOperators(typeof(Enum)).Should().Contain(Operators.IsNull);
		OperationHelper.SupportedOperators(typeof(Color)).Should().NotContain(Operators.IsNull);
	}

}
