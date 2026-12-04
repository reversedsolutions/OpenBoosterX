using System.Linq.Expressions;

namespace BoosterX.Core;

internal sealed class CustomExpressionVisitor : ExpressionVisitor
{
	internal static readonly object _syncRoot = new object();

	protected override Expression VisitConditional(ConditionalExpression conditionalExpression)
	{
		if (conditionalExpression.IfFalse.NodeType == ExpressionType.Throw)
		{
			return Expression.Condition(conditionalExpression.Test, conditionalExpression.IfTrue, Expression.Constant(_syncRoot));
		}
		return base.VisitConditional(conditionalExpression);
	}
}
