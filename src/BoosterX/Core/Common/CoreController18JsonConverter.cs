using System;
using System.Globalization;
using BoosterX.Internal.Json;
using Newtonsoft.Json;

namespace BoosterX.Core;

internal sealed class CoreController18JsonConverter : JsonConverter3
{
	private bool _flag = true;

	public CoreController18 CoreController18 { get; set; }

	public CoreController18JsonConverter()
	{
	}

	[Obsolete("StringEnumConverter(bool) is obsolete. Create a converter with StringEnumConverter(NamingStrategy, bool) instead.")]
	public CoreController18JsonConverter(bool enabled)
	{
		if (enabled)
		{
			CoreController18 = new CustomCoreController18();
		}
	}

	public CoreController18JsonConverter(CoreController18 coreController18, bool flag = true)
	{
		CoreController18 = coreController18;
		SetFlag(flag);
	}

	public CoreController18JsonConverter(Type type)
	{
		ValidationUtils.ArgumentNotNull(type, "namingStrategyType");
		CoreController18 = JsonTypeReflector.ResolveCoreController18(type, null);
	}

	public CoreController18JsonConverter(Type type, object[] args)
	{
		ValidationUtils.ArgumentNotNull(type, "namingStrategyType");
		CoreController18 = JsonTypeReflector.ResolveCoreController18(type, args);
	}

	public CoreController18JsonConverter(Type type, object[] args, bool flag2)
	{
		ValidationUtils.ArgumentNotNull(type, "namingStrategyType");
		CoreController18 = JsonTypeReflector.ResolveCoreController18(type, args);
		SetFlag(flag2);
	}

	public bool Validate()
	{
		return CoreController18 is CustomCoreController18;
	}

	public void RunAction(bool enabled)
	{
		if (enabled)
		{
			if (!(CoreController18 is CustomCoreController18))
			{
				CoreController18 = new CustomCoreController18();
			}
		}
		else if (CoreController18 is CustomCoreController18)
		{
			CoreController18 = null;
		}
	}

	public bool GetFlag()
	{
		return _flag;
	}

	public void SetFlag(bool enabled)
	{
		_flag = enabled;
	}

	public override void WriteJson(TopModel topModel, object target, JsonSerializer jsonSerializer)
	{
		if (target == null)
		{
			topModel.RunAction2();
			return;
		}
		Enum @enum = (Enum)target;
		if (!EnumUtils.TryGetValueType(@enum.GetType(), target, CoreController18, out var text))
		{
			if (!GetFlag())
			{
				throw PathModel3.CreateIPathModel(null, topModel.GetText(), "Integer value {0} is not allowed.".FormatText(CultureInfo.InvariantCulture, @enum.ToString("D")), null);
			}
			topModel.ApplyDateTime(target);
		}
		else
		{
			topModel.ApplyDateTime(text);
		}
	}

	public override object ReadJson(JsonTextReader jsonTextReader, Type type, object obj2, JsonSerializer jsonSerializer)
	{
		if (jsonTextReader.GetJsonToken() == JsonToken.Null)
		{
			if (!ReflectionUtils.IsValidType3(type))
			{
				throw PathModel3.Create(jsonTextReader, "Cannot convert null value to {0}.".FormatText(CultureInfo.InvariantCulture, type));
			}
			return null;
		}
		bool flag;
		Type type2 = ((flag = ReflectionUtils.IsValidType3(type)) ? Nullable.GetUnderlyingType(type) : type);
		try
		{
			if (jsonTextReader.GetJsonToken() == JsonToken.String)
			{
				string text = jsonTextReader.Value?.ToString();
				if (StringUtils.Validate(text) && flag)
				{
					return null;
				}
				return EnumUtils.IsDigitsOnly(type2, CoreController18, text, !GetFlag());
			}
			if (jsonTextReader.GetJsonToken() == JsonToken.Integer)
			{
				if (!GetFlag())
				{
					throw PathModel3.Create(jsonTextReader, "Integer value {0} is not allowed.".FormatText(CultureInfo.InvariantCulture, jsonTextReader.Value));
				}
				return JToken.Compute3(jsonTextReader.Value, CultureInfo.InvariantCulture, type2);
			}
		}
		catch (Exception exception)
		{
			throw PathModel3.CreateJsonTextReader(jsonTextReader, "Error converting value {0} to type '{1}'.".FormatTextString(CultureInfo.InvariantCulture, ArgumentOutOfRangeExceptionHelper.FormatText(jsonTextReader.Value), type), exception);
		}
		throw PathModel3.Create(jsonTextReader, "Unexpected token {0} when parsing enum.".FormatText(CultureInfo.InvariantCulture, jsonTextReader.GetJsonToken()));
	}

	public override bool CanConvert(Type type)
	{
		return (ReflectionUtils.IsValidType3(type) ? Nullable.GetUnderlyingType(type) : type).IsValidType5();
	}
}
