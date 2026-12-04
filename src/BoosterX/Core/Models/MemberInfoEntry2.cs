using System;
using System.Globalization;
using System.Reflection;
using BoosterX.Internal.Json;

namespace BoosterX.Core;

internal sealed class MemberInfoEntry2 : IBoosterXService5
{
	private readonly MemberInfo _memberInfo;

	public MemberInfoEntry2(MemberInfo memberInfo)
	{
		ValidationUtils.ArgumentNotNull(memberInfo, "memberInfo");
		_memberInfo = memberInfo;
	}

	public void RunAction(object value, object target)
	{
		try
		{
			ReflectionUtils.ApplyMemberInfo(_memberInfo, value, target);
		}
		catch (Exception exception)
		{
			throw new PathModel3("Error setting value to '{0}' on '{1}'.".FormatTextString(CultureInfo.InvariantCulture, _memberInfo.Name, value.GetType()), exception);
		}
	}

	void IBoosterXService5.RunAction(object value, object target)
	{

		this.RunAction(value, target);
	}

	public object Compute(object value)
	{
		try
		{
			if (_memberInfo is PropertyInfo propertyInfo && propertyInfo.PropertyType.IsByRef)
			{
				throw new InvalidOperationException("Could not create getter for {0}. ByRef return values are not supported.".FormatText(CultureInfo.InvariantCulture, propertyInfo));
			}
			return ReflectionUtils.Compute(_memberInfo, value);
		}
		catch (Exception exception)
		{
			throw new PathModel3("Error getting value from '{0}' on '{1}'.".FormatTextString(CultureInfo.InvariantCulture, _memberInfo.Name, value.GetType()), exception);
		}
	}

	object IBoosterXService5.Compute(object value)
	{

		return this.Compute(value);
	}
}
