using System;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using BoosterX.Internal.Json;
using Newtonsoft.Json;

namespace BoosterX.Core;

internal sealed class CustomJsonConverter6 : JsonConverter3
{
	public override void WriteJson(TopModel topModel, object target, JsonSerializer jsonSerializer)
	{
		if (target == null)
		{
			topModel.RunAction2();
			return;
		}
		Regex regex = (Regex)target;
		if (topModel is BinaryWriterManagerTopModel input)
		{
			ApplyBinaryWriterManagerTopModel(input, regex);
		}
		else
		{
			ApplyTopModel(topModel, regex, jsonSerializer);
		}
	}

	private bool IsValidRegexOptions(RegexOptions regexOptions, RegexOptions regexOptions2)
	{
		return (regexOptions & regexOptions2) == regexOptions2;
	}

	private void ApplyBinaryWriterManagerTopModel(BinaryWriterManagerTopModel input, Regex regex)
	{
		string text = null;
		if (IsValidRegexOptions(regex.Options, RegexOptions.IgnoreCase))
		{
			text += "i";
		}
		if (IsValidRegexOptions(regex.Options, RegexOptions.Multiline))
		{
			text += "m";
		}
		if (IsValidRegexOptions(regex.Options, RegexOptions.Singleline))
		{
			text += "s";
		}
		text += "u";
		if (IsValidRegexOptions(regex.Options, RegexOptions.ExplicitCapture))
		{
			text += "x";
		}
		input.RunAction30(regex.ToString(), text);
	}

	private void ApplyTopModel(TopModel topModel, Regex regex, JsonSerializer jsonSerializer)
	{
		ShouldSerializeService shouldSerializeService = jsonSerializer.GetIJsonContractProvider() as ShouldSerializeService;
		topModel.RunAction10();
		topModel.RemoveEntry((shouldSerializeService != null) ? shouldSerializeService.FormatTextString("Pattern") : "Pattern");
		topModel.ApplyDateTime(regex.ToString());
		topModel.RemoveEntry((shouldSerializeService != null) ? shouldSerializeService.FormatTextString("Options") : "Options");
		jsonSerializer.ApplyTopModel3(topModel, regex.Options);
		topModel.RunAction11();
	}

	public override object ReadJson(JsonTextReader jsonTextReader, Type type, object obj2, JsonSerializer jsonSerializer)
	{
		return jsonTextReader.GetJsonToken() switch
		{
			JsonToken.Null => null, 
			JsonToken.String => Compute(jsonTextReader), 
			JsonToken.StartObject => ResolveRegex(jsonTextReader, jsonSerializer), 
			_ => throw PathModel3.Create(jsonTextReader, "Unexpected token when reading Regex."), 
		};
	}

	private object Compute(JsonTextReader jsonTextReader)
	{
		string text = (string)jsonTextReader.Value;
		if (text.Length > 0 && text[0] == '/')
		{
			int num = text.LastIndexOf('/');
			if (num > 0)
			{
				string pattern = text.Substring(1, num - 1);
				RegexOptions options = ArgumentOutOfRangeExceptionHelper.ResolveRegexOptions(text.Substring(num + 1));
				return new Regex(pattern, options);
			}
		}
		throw PathModel3.Create(jsonTextReader, "Regex pattern must be enclosed by slashes.");
	}

	private Regex ResolveRegex(JsonTextReader jsonTextReader, JsonSerializer jsonSerializer)
	{
		string text = null;
		RegexOptions? regexOptions = null;
		while (jsonTextReader.Validate())
		{
			switch (jsonTextReader.GetJsonToken())
			{
			case JsonToken.PropertyName:
			{
				string a = jsonTextReader.Value.ToString();
				if (jsonTextReader.Validate())
				{
					if (string.Equals(a, "Pattern", StringComparison.OrdinalIgnoreCase))
					{
						text = (string)jsonTextReader.Value;
					}
					else if (string.Equals(a, "Options", StringComparison.OrdinalIgnoreCase))
					{
						regexOptions = jsonSerializer.Compute2<RegexOptions>(jsonTextReader);
					}
					else
					{
						jsonTextReader.RunAction5();
					}
					break;
				}
				throw PathModel3.Create(jsonTextReader, "Unexpected end when reading Regex.");
			}
			case JsonToken.EndObject:
				if (text == null)
				{
					throw PathModel3.Create(jsonTextReader, "Error deserializing Regex. No pattern found.");
				}
				return new Regex(text, regexOptions.GetValueOrDefault());
			}
		}
		throw PathModel3.Create(jsonTextReader, "Unexpected end when reading Regex.");
	}

	public override bool CanConvert(Type type)
	{
		if (type.Name == "Regex")
		{
			return IsValidType(type);
		}
		return false;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private bool IsValidType(Type type)
	{
		return type == typeof(Regex);
	}
}
