using System;
using System.ComponentModel;
using BoosterX.Internal.Json;

namespace BoosterX.Core;

internal sealed class ComponentTypeModel : PropertyDescriptor
{
	public override Type ComponentType => typeof(JObject);

	public override bool IsReadOnly => false;

	public override Type PropertyType => typeof(object);

	protected override int NameHashCode => base.NameHashCode;

	public ComponentTypeModel(string value)
		: base(value, null)
	{
	}

	private static JObject ResolveJObject(object value)
	{
		return (JObject)value;
	}

	public override bool CanResetValue(object value)
	{
		return false;
	}

	public override object GetValue(object value)
	{
		return (value as JObject)?[Name];
	}

	public override void ResetValue(object value)
	{
	}

	public override void SetValue(object value, object target)
	{
		if (value is JObject jObject)
		{
			ParentModel value2 = (target as ParentModel) ?? new HasValuesModel(target);
			jObject[Name] = value2;
		}
	}

	public override bool ShouldSerializeValue(object value)
	{
		return false;
	}
}
