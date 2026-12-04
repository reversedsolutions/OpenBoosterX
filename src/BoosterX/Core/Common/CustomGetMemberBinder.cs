using System.Dynamic;

namespace BoosterX.Core;

internal sealed class CustomGetMemberBinder : GetMemberBinder
{
	private readonly GetMemberBinder _getMemberBinder;

	public CustomGetMemberBinder(GetMemberBinder getMemberBinder)
		: base(getMemberBinder.Name, getMemberBinder.IgnoreCase)
	{
		_getMemberBinder = getMemberBinder;
	}

	public override DynamicMetaObject FallbackGetMember(DynamicMetaObject dynamicMetaObject, DynamicMetaObject dynamicMetaObject2)
	{
		DynamicMetaObject dynamicMetaObject3 = _getMemberBinder.Bind(dynamicMetaObject, CollectionHelper.GetValue<DynamicMetaObject>());
		return new DynamicMetaObject(new CustomExpressionVisitor().Visit(dynamicMetaObject3.Expression), dynamicMetaObject3.Restrictions);
	}
}
