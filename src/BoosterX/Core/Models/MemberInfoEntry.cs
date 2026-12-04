using System;
using System.Globalization;
using System.Reflection;
using BoosterX.Internal.Json;

namespace BoosterX.Core;

internal sealed class MemberInfoEntry : IBoosterXService5
{
	private readonly MemberInfo _memberInfo;

	private Func<object, object> _factory;

	private Action<object, object> _callback;

	public MemberInfoEntry(MemberInfo memberInfo)
	{
		ValidationUtils.ArgumentNotNull(memberInfo, "memberInfo");
		_memberInfo = memberInfo;
	}

	public void RunAction(object value, object target)
	{
		try
		{
			if (_callback == null)
			{
				_callback = DynamicMethodHandler.GetInstance().Compute4<object>(_memberInfo);
			}
			_callback(value, target);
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
			if (_factory == null)
			{
				_factory = DynamicMethodHandler.GetInstance().ComputeMemberInfo<object>(_memberInfo);
			}
			return _factory(value);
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
