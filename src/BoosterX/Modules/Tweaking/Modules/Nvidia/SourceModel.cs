using System.Collections.Generic;
using System.Linq;
using BoosterX.Core;
using BoosterX.UI;
using NvidiaX.NVIDIA.Native.NVAPI;

namespace BoosterX.Modules.Tweaking.Modules.Nvidia;

public sealed class SourceModel : SourceModel4
{
	private readonly List<UInt32Entry> _items;

	public CustomSettingsMode Source => CustomSettingsMode.ScannedSettings;

	public SourceModel(List<UInt32Entry> items)
	{
		_items = items;
	}

	public NVDRS_SETTING_TYPE? ResolveNVDRS_SETTING_TYPE(uint value)
	{
		return _items.FirstOrDefault((UInt32Entry uInt32Entry16) => uInt32Entry16.Count.Equals(value))?.NVDRS_SETTING_TYPE;
	}

	NVDRS_SETTING_TYPE? SourceModel4.ResolveNVDRS_SETTING_TYPE(uint value)
	{

		return this.ResolveNVDRS_SETTING_TYPE(value);
	}

	public string FormatText(uint value)
	{
		UInt32Entry uInt32Entry9 = _items.FirstOrDefault((UInt32Entry uInt32Entry8) => uInt32Entry8.Count.Equals(value));
		if (uInt32Entry9 != null)
		{
			return $"0x{value:X8} ({uInt32Entry9.Count2} Profiles)";
		}
		return null;
	}

	string SourceModel4.FormatText(uint value)
	{

		return this.FormatText(value);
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

	public uint? ResolveUInt32(uint value)
	{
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
		return _items.FirstOrDefault((UInt32Entry uInt32Entry18) => uInt32Entry18.Count.Equals(value))?.List.Select(delegate(UInt32Entry3 uInt32Entry319)
		{
			BoosterX.Core.ValueModel2<string> valueModel = new BoosterX.Core.ValueModel2<string>(Source);
			valueModel.Value = uInt32Entry319.Text;
			valueModel.SetText($"'{uInt32Entry319.Text.Trim()}' ({uInt32Entry319.Builder})");
			return valueModel;
		}).ToList();
	}

	List<BoosterX.Core.ValueModel2<string>> SourceModel4.ResolveValueModel2(uint value)
	{

		return this.ResolveValueModel2(value);
	}

	public List<BoosterX.Core.ValueModel2<uint>> ResolveValueModel22(uint value)
	{
		return _items.FirstOrDefault((UInt32Entry uInt32Entry13) => uInt32Entry13.Count.Equals(value))?.List.Select(delegate(UInt32Entry3 uInt32Entry314)
		{
			BoosterX.Core.ValueModel2<uint> valueModel = new BoosterX.Core.ValueModel2<uint>(Source);
			valueModel.Value = uInt32Entry314.Count;
			valueModel.SetText($"0x{uInt32Entry314.Count:X8} ({uInt32Entry314.Builder})");
			return valueModel;
		}).ToList();
	}

	List<BoosterX.Core.ValueModel2<uint>> SourceModel4.ResolveValueModel22(uint value)
	{

		return this.ResolveValueModel22(value);
	}

	public List<BoosterX.Core.ValueModel2<ulong>> ResolveValueModel23(uint value)
	{
		return _items.FirstOrDefault((UInt32Entry uInt32Entry2) => uInt32Entry2.Count.Equals(value))?.List.Select(delegate(UInt32Entry3 uInt32Entry33)
		{
			BoosterX.Core.ValueModel2<ulong> valueModel = new BoosterX.Core.ValueModel2<ulong>(Source);
			valueModel.Value = uInt32Entry33.Length;
			valueModel.SetText($"{UInt32Handler4.FormatTextUInt64(uInt32Entry33.Length)} ({uInt32Entry33.Builder})");
			return valueModel;
		}).ToList();
	}

	List<BoosterX.Core.ValueModel2<ulong>> SourceModel4.ResolveValueModel23(uint value)
	{

		return this.ResolveValueModel23(value);
	}

	public List<uint> GetUInt32()
	{
		return _items.Select((UInt32Entry uInt32Entry11) => uInt32Entry11.Count).ToList();
	}

	List<uint> SourceModel4.GetUInt32()
	{

		return this.GetUInt32();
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
		return _items.FirstOrDefault((UInt32Entry uInt32Entry5) => uInt32Entry5.Count.Equals(value))?.List.Select(delegate(UInt32Entry3 uInt32Entry36)
		{
			BoosterX.Core.ValueModel2<byte[]> valueModel = new BoosterX.Core.ValueModel2<byte[]>(Source);
			valueModel.Value = uInt32Entry36.Buffer;
			valueModel.SetText($"{UInt32Handler4.FormatTextByte(uInt32Entry36.Buffer)} ({uInt32Entry36.Builder})");
			return valueModel;
		}).ToList();
	}

	List<BoosterX.Core.ValueModel2<byte[]>> SourceModel4.ResolveValueModel24(uint value)
	{

		return this.ResolveValueModel24(value);
	}
}
