using System;

namespace BoosterX.Internal.Json;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Enum | AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Interface | AttributeTargets.Parameter, AllowMultiple = false)]
internal sealed class JsonConverterAttribute : Attribute
{
	private readonly Type _type;

	public object[] Value { get; }

	public JsonConverterAttribute(Type type)
	{
		if (type == null)
		{
			throw new ArgumentNullException("type");
		}
		_type = type;
	}

	public JsonConverterAttribute(Type type, params object[] args)
		: this(type)
	{
		Value = args;
	}

	public new Type GetType()
	{
		return _type;
	}
}
