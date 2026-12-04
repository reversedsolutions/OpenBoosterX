using System.Dynamic;

namespace BoosterX.Core;

internal sealed class CustomSetMemberBinder : SetMemberBinder
{
	private readonly SetMemberBinder _setMemberBinder;

	public CustomSetMemberBinder(SetMemberBinder setMemberBinder)
		: base(setMemberBinder.Name, setMemberBinder.IgnoreCase)
	{
		_setMemberBinder = setMemberBinder;
	}

	public override DynamicMetaObject FallbackSetMember(DynamicMetaObject dynamicMetaObject, DynamicMetaObject dynamicMetaObject2, DynamicMetaObject dynamicMetaObject3)
	{
		DynamicMetaObject dynamicMetaObject4 = _setMemberBinder.Bind(dynamicMetaObject, new DynamicMetaObject[1] { dynamicMetaObject2 });
		return new DynamicMetaObject(new CustomExpressionVisitor().Visit(dynamicMetaObject4.Expression), dynamicMetaObject4.Restrictions);
	}
}
