namespace Cirreum.ExpressionBuilder;

using Cirreum.ExpressionBuilder.Common;
using System.Linq.Expressions;

/// <summary>
/// Operation representing an "less than or equal" comparison.
/// </summary>
public class LessThanOrEqualTo : OperatorBase {

	/// <inheritdoc />
	public LessThanOrEqualTo()
		: base("LessThanOrEqualTo", 1, TypeGroup.Number | TypeGroup.Date) { }

	/// <inheritdoc />
	public override Expression GetExpression(MemberExpression member, ConstantExpression constant1, ConstantExpression constant2) {
		return constant1.Value is null ? MatchesNothing : Expression.LessThanOrEqual(member, constant1);
	}

	public override Expression GetExpression(Expression member, ConstantExpression constant1, ConstantExpression constant2) {
		return constant1.Value is null ? MatchesNothing : Expression.LessThanOrEqual(member, constant1);
	}

}