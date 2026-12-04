using System.Collections.Generic;
using System.Linq;
using BoosterX.Core;
using NvidiaX.NVIDIA.Native.NVAPI;

namespace BoosterX.Modules.Tweaking.Modules.Nvidia;

public sealed class UInt32Entry
{
	public uint Count;

	public List<UInt32Entry3> List = new List<UInt32Entry3>();

	public uint Count2;

	public NVDRS_SETTING_TYPE NVDRS_SETTING_TYPE;

	public UInt32Entry()
	{
	}

	public UInt32Entry(uint value, NVDRS_SETTING_TYPE nVDRS_SETTING_TYPE)
	{
		Count = value;
		NVDRS_SETTING_TYPE = nVDRS_SETTING_TYPE;
	}

	public void BuildText(uint value, string text)
	{
		UInt32Entry3 uInt32Entry37 = List.FirstOrDefault((UInt32Entry3 uInt32Entry36) => uInt32Entry36.Count == value);
		if (uInt32Entry37 == null)
		{
			List.Add(new UInt32Entry3(value, text));
		}
		else
		{
			uInt32Entry37.Builder.Append(", " + text);
			uInt32Entry37.Count2++;
		}
		Count2++;
	}

	public void BuildTextUInt64(ulong value, string text)
	{
		UInt32Entry3 uInt32Entry35 = List.FirstOrDefault((UInt32Entry3 uInt32Entry34) => uInt32Entry34.Length == value);
		if (uInt32Entry35 == null)
		{
			List.Add(new UInt32Entry3(value, text));
		}
		else
		{
			uInt32Entry35.Builder.Append(", " + text);
			uInt32Entry35.Count2++;
		}
		Count2++;
	}

	public void BuildTextString(string value, string text)
	{
		UInt32Entry3 uInt32Entry33 = List.FirstOrDefault((UInt32Entry3 uInt32Entry32) => uInt32Entry32.Text == value);
		if (uInt32Entry33 == null)
		{
			List.Add(new UInt32Entry3(value, text));
		}
		else
		{
			uInt32Entry33.Builder.Append(", " + text);
			uInt32Entry33.Count2++;
		}
		Count2++;
	}

	public void BuildTextByte(byte[] bytes, string text)
	{
		UInt32Entry3 uInt32Entry39 = List.FirstOrDefault((UInt32Entry3 uInt32Entry38) => ByteHelper.IsValidByte(uInt32Entry38.Buffer, bytes));
		if (uInt32Entry39 == null)
		{
			List.Add(new UInt32Entry3(bytes, text));
		}
		else
		{
			uInt32Entry39.Builder.Append(", " + text);
			uInt32Entry39.Count2++;
		}
		Count2++;
	}
}
