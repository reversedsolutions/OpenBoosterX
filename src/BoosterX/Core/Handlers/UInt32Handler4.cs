using System;
using System.Globalization;
using System.Linq;
using BoosterX.Modules.Tweaking.Modules.Nvidia;

namespace BoosterX.Core;

public sealed class UInt32Handler4
{
	public static string Text = "Text";

	public static string FormatText(uint value)
	{
		return $"0x{value:X8}";
	}

	public static string FormatTextUInt64(ulong value)
	{
		return $"0x{value:X16}";
	}

	internal static ulong CalculateValue(BoosterX.Modules.Tweaking.Modules.Nvidia.DescriptionModel descriptionModel, string text)
	{
		BoosterX.Core.ValueModel2<ulong> valueModel23 = descriptionModel.GetList3()?.FirstOrDefault((BoosterX.Core.ValueModel2<ulong> valueModel22) => valueModel22.GetText() != null && valueModel22.GetText().Equals(text));
		if (valueModel23 != null)
		{
			return valueModel23.Value;
		}
		if (string.IsNullOrWhiteSpace(text))
		{
			return 0uL;
		}
		if (text.StartsWith("0x", StringComparison.OrdinalIgnoreCase))
		{
			int num = text.IndexOf(' ');
			int length = ((num > 2) ? (num - 2) : (text.Length - 2));
			if (!ulong.TryParse(text.Substring(2, length), NumberStyles.AllowHexSpecifier, CultureInfo.InvariantCulture, out var result))
			{
				return 0uL;
			}
			return result;
		}
		if (!ulong.TryParse(text, out var result2))
		{
			return 0uL;
		}
		return result2;
	}

	internal static string FormatTextDescriptionModel(BoosterX.Modules.Tweaking.Modules.Nvidia.DescriptionModel descriptionModel, ulong count)
	{
		BoosterX.Core.ValueModel2<ulong> valueModel218 = descriptionModel.GetList3()?.FirstOrDefault((BoosterX.Core.ValueModel2<ulong> valueModel217) => valueModel217.Value.Equals(count));
		if (valueModel218 != null)
		{
			return valueModel218.GetText();
		}
		return FormatTextUInt64(count);
	}

	public static uint ParseDwordByInputSafe(string value)
	{
		uint result = 0u;
		if (value.ToLowerInvariant().StartsWith("0x"))
		{
			try
			{
				int num = value.IndexOf(' ');
				int length = ((num > 2) ? (num - 2) : (value.Length - 2));
				result = uint.Parse(value.Substring(2, length), NumberStyles.AllowHexSpecifier);
			}
			catch (Exception exception)
			{
				AppLogger.WarnString("ParseDwordByInputSafe failed for hex input", exception);
			}
		}
		else
		{
			try
			{
				result = uint.Parse(value);
			}
			catch (Exception exception2)
			{
				AppLogger.WarnString("ParseDwordByInputSafe failed for decimal input", exception2);
			}
		}
		return result;
	}

	internal static uint CalculateValueDescriptionModel(BoosterX.Modules.Tweaking.Modules.Nvidia.DescriptionModel descriptionModel, string text)
	{
		return descriptionModel.GetList2().FirstOrDefault((BoosterX.Core.ValueModel2<uint> valueModel211) => valueModel211.GetText() != null && valueModel211.GetText().Equals(text))?.Value ?? ParseDwordByInputSafe(text);
	}

	internal static string FormatText2(BoosterX.Modules.Tweaking.Modules.Nvidia.DescriptionModel descriptionModel, uint count)
	{
		BoosterX.Core.ValueModel2<uint> valueModel30 = descriptionModel.GetList2().FirstOrDefault((BoosterX.Core.ValueModel2<uint> valueModel29) => valueModel29.Value.Equals(count));
		if (valueModel30 != null)
		{
			return valueModel30.GetText();
		}
		return FormatText(count);
	}

	internal static string FormatText3(BoosterX.Modules.Tweaking.Modules.Nvidia.DescriptionModel descriptionModel, string text)
	{
		BoosterX.Core.ValueModel2<string> valueModel25 = descriptionModel.GetList()?.FirstOrDefault((BoosterX.Core.ValueModel2<string> valueModel24) => valueModel24.GetText() != null && valueModel24.GetText().Equals(text));
		if (valueModel25 != null)
		{
			return valueModel25.Value;
		}
		return text;
	}

	internal static string FormatText4(BoosterX.Modules.Tweaking.Modules.Nvidia.DescriptionModel descriptionModel, string text)
	{
		BoosterX.Core.ValueModel2<string> valueModel214 = descriptionModel.GetList().FirstOrDefault((BoosterX.Core.ValueModel2<string> valueModel213) => valueModel213.Value.Equals(text));
		if (valueModel214 != null)
		{
			return valueModel214.GetText();
		}
		return text;
	}

	public static string FormatTextByte(byte[] bytes)
	{
		if (bytes == null)
		{
			return string.Empty;
		}
		if (bytes.Length == 8)
		{
			return $"0x{BitConverter.ToUInt64(bytes, 0):X16}";
		}
		return BitConverter.ToString(bytes);
	}

	internal static string FormatText5(BoosterX.Modules.Tweaking.Modules.Nvidia.DescriptionModel descriptionModel, byte[] bytes)
	{
		BoosterX.Core.ValueModel2<byte[]> valueModel220 = descriptionModel.GetList4()?.FirstOrDefault((BoosterX.Core.ValueModel2<byte[]> valueModel219) => valueModel219.Value.Equals(bytes));
		if (valueModel220 != null)
		{
			return valueModel220.GetText();
		}
		return FormatTextByte(bytes);
	}

	internal static byte[] ResolveByte(BoosterX.Modules.Tweaking.Modules.Nvidia.DescriptionModel descriptionModel, string text)
	{
		BoosterX.Core.ValueModel2<byte[]> valueModel216 = descriptionModel.GetList4().FirstOrDefault((BoosterX.Core.ValueModel2<byte[]> valueModel215) => valueModel215.GetText() != null && valueModel215.GetText().Equals(text));
		if (valueModel216 != null)
		{
			return valueModel216.Value;
		}
		return ResolveByteString(text);
	}

	public static byte[] ResolveByteString(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return null;
		}
		if (value.StartsWith("0x"))
		{
			int num = value.IndexOf(' ');
			int length = ((num > 2) ? (num - 2) : (value.Length - 2));
			return BitConverter.GetBytes(ulong.Parse(value.Substring(2, length), NumberStyles.AllowHexSpecifier));
		}
		if (value.Contains("-"))
		{
			return Array.ConvertAll(value.Split('-'), (string value7) => Convert.ToByte(value7, 16));
		}
		return null;
	}
}
