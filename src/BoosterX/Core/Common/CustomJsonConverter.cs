using System;
using System.Linq;
using System.Reflection;
using BoosterX.Internal.DiscordRPC;
using BoosterX.Internal.Json;

namespace BoosterX.Core;

internal sealed class CustomJsonConverter : JsonConverter3
{
	public override bool CanConvert(Type type)
	{
		return type.IsEnum;
	}

	public override object ReadJson(JsonTextReader jsonTextReader, Type type, object obj2, JsonSerializer jsonSerializer)
	{
		if (jsonTextReader.Value == null)
		{
			return null;
		}
		object obj3 = null;
		if (TryGetValue(type, (string)jsonTextReader.Value, out obj3))
		{
			return obj3;
		}
		return obj2;
	}

	public override void WriteJson(TopModel topModel, object target, JsonSerializer jsonSerializer)
	{
		Type type = target.GetType();
		string value = Enum.GetName(type, target);
		MemberInfo[] members = type.GetMembers(BindingFlags.Static | BindingFlags.Public);
		foreach (MemberInfo memberInfo in members)
		{
			if (memberInfo.Name.Equals(value))
			{
				object[] customAttributes = memberInfo.GetCustomAttributes(typeof(EnumValueAttribute), inherit: true);
				if (customAttributes.Length != 0)
				{
					value = ((EnumValueAttribute)customAttributes[0]).Value;
				}
			}
		}
		topModel.ApplyDateTime(value);
	}

	public bool TryGetValue(Type type, string text, out object obj2)
	{
		if (text == null)
		{
			obj2 = null;
			return false;
		}
		Type type2 = type;
		if (type2.IsGenericType && type2.GetGenericTypeDefinition() == typeof(Nullable<>))
		{
			type2 = type2.GetGenericArguments().First();
		}
		if (!type2.IsEnum)
		{
			obj2 = null;
			return false;
		}
		MemberInfo[] members = type2.GetMembers(BindingFlags.Static | BindingFlags.Public);
		foreach (MemberInfo memberInfo in members)
		{
			object[] customAttributes = memberInfo.GetCustomAttributes(typeof(EnumValueAttribute), inherit: true);
			for (int j = 0; j < customAttributes.Length; j++)
			{
				EnumValueAttribute enumValueAttribute = (EnumValueAttribute)customAttributes[j];
				if (text.Equals(enumValueAttribute.Value))
				{
					obj2 = Enum.Parse(type2, memberInfo.Name, ignoreCase: true);
					return true;
				}
			}
		}
		obj2 = null;
		return false;
	}
}
