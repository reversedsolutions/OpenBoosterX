using System;
using System.Collections.Generic;
using System.Linq;
using BoosterX.Core;
using BoosterX.UI;
using NvidiaX.NVIDIA.Native.NVAPI;

namespace BoosterX.Modules.Tweaking.Modules.Nvidia;

public sealed class SourceModel3 : SourceModel4
{
	private readonly Dictionary<ESetting, Type> _cache;

	private string[] _entries = new string[4] { "TOTAL_DWORD_SETTING_NUM", "TOTAL_WSTRING_SETTING_NUM", "TOTAL_SETTING_NUM", "INVALID_SETTING_ID" };

	private HashSet<uint> __set;

	public CustomSettingsMode Source => CustomSettingsMode.ConstantSettings;

	public SourceModel3()
	{
		_cache = GetDictionary();
		GetUInt32();
	}

	private Dictionary<ESetting, Type> GetDictionary()
	{
		Dictionary<ESetting, Type> dictionary = new Dictionary<ESetting, Type>();
		List<Type> source = typeof(ESetting).Assembly.GetTypes().Where((Type type5) => type5.Namespace == "NvidiaX.NVIDIA.Native.NVAPI" && type5.IsEnum && type5.Name.StartsWith("EValues_")).ToList();
		foreach (string text in Enum.GetNames(typeof(ESetting)).Distinct().ToList())
		{
			if (!_entries.Contains(text))
			{
				Type type6 = source.FirstOrDefault((Type type2) => text.Substring(0, text.Length - 3).Equals(type2.Name.Substring(8)));
				if (type6 != null)
				{
					ESetting key = (ESetting)Enum.Parse(typeof(ESetting), text);
					dictionary.Add(key, type6);
				}
			}
		}
		return dictionary;
	}

	public Type ResolveType(uint value)
	{
		if (_cache.ContainsKey((ESetting)value))
		{
			return _cache[(ESetting)value];
		}
		return null;
	}

	public NVDRS_SETTING_TYPE? ResolveNVDRS_SETTING_TYPE(uint value)
	{
		return null;
	}

	NVDRS_SETTING_TYPE? SourceModel4.ResolveNVDRS_SETTING_TYPE(uint value)
	{

		return this.ResolveNVDRS_SETTING_TYPE(value);
	}

	public string FormatText(uint value)
	{
		if (__set.Contains(value))
		{
			ESetting eSetting = (ESetting)value;
			return eSetting.ToString();
		}
		return null;
	}

	string SourceModel4.FormatText(uint value)
	{

		return this.FormatText(value);
	}

	public uint? ResolveUInt32(uint value)
	{
		if (_cache.ContainsKey((ESetting)value))
		{
			Type enumType = _cache[(ESetting)value];
			string text = Enum.GetNames(enumType).FirstOrDefault((string value6) => value6.EndsWith("_DEFAULT"));
			if (text != null)
			{
				return (uint)Enum.Parse(enumType, text);
			}
		}
		return null;
	}

	uint? SourceModel4.ResolveUInt32(uint value)
	{

		return this.ResolveUInt32(value);
	}

	public ulong? ResolveUInt64(uint value)
	{
		return null;
	}

	ulong? SourceModel4.ResolveUInt64(uint value)
	{

		return this.ResolveUInt64(value);
	}

	public string FormatText4(uint value)
	{
		return null;
	}

	string SourceModel4.FormatText4(uint value)
	{

		return this.FormatText4(value);
	}

	public List<BoosterX.Core.ValueModel2<string>> ResolveValueModel2(uint value)
	{
		return null;
	}

	List<BoosterX.Core.ValueModel2<string>> SourceModel4.ResolveValueModel2(uint value)
	{

		return this.ResolveValueModel2(value);
	}

	private uint CalculateValue(Type type, string text)
	{
		try
		{
			return (uint)Enum.Parse(type, text);
		}
		catch (InvalidCastException)
		{
			return BitConverter.ToUInt32(BitConverter.GetBytes((int)Enum.Parse(type, text)), 0);
		}
	}

	public List<BoosterX.Core.ValueModel2<uint>> ResolveValueModel22(uint value)
	{
		if (_cache.ContainsKey((ESetting)value))
		{
			Type targetType = _cache[(ESetting)value];
			return Enum.GetNames(targetType).Where((string value7) => !value7.EndsWith("_DEFAULT") && !value7.EndsWith("_NUM_VALUES")).ToList()
				.Select(delegate(string value9)
				{
					BoosterX.Core.ValueModel2<uint> valueModel = new BoosterX.Core.ValueModel2<uint>(Source);
					valueModel.Value = CalculateValue(targetType, value9);
					valueModel.SetText(UInt32Handler4.FormatText(CalculateValue(targetType, value9)) + " " + value9);
					return valueModel;
				})
				.ToList();
		}
		return null;
	}

	List<BoosterX.Core.ValueModel2<uint>> SourceModel4.ResolveValueModel22(uint value)
	{

		return this.ResolveValueModel22(value);
	}

	public List<BoosterX.Core.ValueModel2<ulong>> ResolveValueModel23(uint value)
	{
		return null;
	}

	List<BoosterX.Core.ValueModel2<ulong>> SourceModel4.ResolveValueModel23(uint value)
	{

		return this.ResolveValueModel23(value);
	}

	public List<uint> GetUInt32()
	{
		if (__set == null)
		{
			__set = new HashSet<uint>(Enum.GetValues(typeof(ESetting)).Cast<ESetting>().Where(ContainsItem)
				.Cast<uint>()
				.Distinct()
				.ToList());
		}
		return __set.ToList();
	}

	List<uint> SourceModel4.GetUInt32()
	{

		return this.GetUInt32();
	}

	public string FormatText2(uint value)
	{
		return null;
	}

	string SourceModel4.FormatText2(uint value)
	{

		return this.FormatText2(value);
	}

	public string FormatText3(uint value)
	{
		return null;
	}

	string SourceModel4.FormatText3(uint value)
	{

		return this.FormatText3(value);
	}

	public byte[] ResolveByte(uint value)
	{
		return null;
	}

	byte[] SourceModel4.ResolveByte(uint value)
	{

		return this.ResolveByte(value);
	}

	public List<BoosterX.Core.ValueModel2<byte[]>> ResolveValueModel24(uint value)
	{
		return null;
	}

	List<BoosterX.Core.ValueModel2<byte[]>> SourceModel4.ResolveValueModel24(uint value)
	{

		return this.ResolveValueModel24(value);
	}

	private bool ContainsItem(ESetting eSetting)
	{
		return !_entries.Contains(eSetting.ToString());
	}
}
