using System;

namespace BoosterX.Core;

internal sealed class TypeManager4
{
	private Type _type;

	public Func<object, object> Value { get; set; }

	public Action<object, object> Value2 { get; set; }

	public new Type GetType()
	{
		return _type;
	}

	public void SetType(Type type)
	{
		_type = type;
	}
}
