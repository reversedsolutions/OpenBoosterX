using System.Collections.Generic;
using System.Linq;
using BoosterX.Core;
using NvidiaX.NVIDIA.Native.NVAPI;

namespace BoosterX.Modules.Tweaking.Modules.Nvidia;

public sealed class DescriptionModel
{
	private NVDRS_SETTING_TYPE? _nVDRS_SETTING_TYPE;

	private string _text;

	private string _text2;

	private string _text3;

	private string _text4;

	private uint _uInt32;

	private ulong _uInt64;

	private byte[] __byte;

	private bool _flag;

	private bool _flag2;

	private List<BoosterX.Core.ValueModel2<string>> _items;

	private List<BoosterX.Core.ValueModel2<uint>> _list2;

	private List<BoosterX.Core.ValueModel2<ulong>> _list3;

	private List<BoosterX.Core.ValueModel2<byte[]>> _list4;

	public string Description { get; set; }

	public IEnumerable<IValueModel2> Values => GetNullable() switch
	{
		NVDRS_SETTING_TYPE.NVDRS_DWORD_TYPE => GetList2(), 
		NVDRS_SETTING_TYPE.NVDRS_BINARY_TYPE => GetList4(), 
		NVDRS_SETTING_TYPE.NVDRS_STRING_TYPE => GetList(), 
		NVDRS_SETTING_TYPE.NVDRS_WSTRING_TYPE => GetList(), 
		NVDRS_SETTING_TYPE.NVDRS_QWORD_TYPE => GetList3(), 
		_ => null, 
	};

	public IValueModel2 DefaultValue
	{
		get
		{
			object state = GetNullable() switch
			{
				NVDRS_SETTING_TYPE.NVDRS_DWORD_TYPE => GetUInt32(), 
				NVDRS_SETTING_TYPE.NVDRS_BINARY_TYPE => GetByte(), 
				NVDRS_SETTING_TYPE.NVDRS_STRING_TYPE => GetText4(), 
				NVDRS_SETTING_TYPE.NVDRS_WSTRING_TYPE => GetText4(), 
				NVDRS_SETTING_TYPE.NVDRS_QWORD_TYPE => GetUInt64(), 
				_ => null, 
			};
			return Values.FirstOrDefault((IValueModel2 valueModel22) => valueModel22.Compute().Equals(state));
		}
	}

	public NVDRS_SETTING_TYPE? GetNullable()
	{
		return _nVDRS_SETTING_TYPE;
	}

	public void SetNullable(NVDRS_SETTING_TYPE? nVDRS_SETTING_TYPE)
	{
		_nVDRS_SETTING_TYPE = nVDRS_SETTING_TYPE;
	}

	public string GetText()
	{
		return _text;
	}

	public void SetText(string value)
	{
		_text = value;
	}

	public string GetText2()
	{
		return _text2;
	}

	public void SetTextString(string value)
	{
		_text2 = value;
	}

	public string GetText3()
	{
		return _text3;
	}

	public void SetText2(string value)
	{
		_text3 = value;
	}

	public string GetText4()
	{
		return _text4;
	}

	public void SetText3(string value)
	{
		_text4 = value;
	}

	public uint GetUInt32()
	{
		return _uInt32;
	}

	public void SetUInt32(uint value)
	{
		_uInt32 = value;
	}

	public ulong GetUInt64()
	{
		return _uInt64;
	}

	public void SetUInt64(ulong value)
	{
		_uInt64 = value;
	}

	public byte[] GetByte()
	{
		return __byte;
	}

	public void SetByte(byte[] bytes)
	{
		__byte = bytes;
	}

	public bool GetFlag()
	{
		return _flag;
	}

	public void SetFlag(bool enabled)
	{
		_flag = enabled;
	}

	public bool GetFlag2()
	{
		return _flag2;
	}

	public void SetFlagBoolean(bool enabled)
	{
		_flag2 = enabled;
	}

	public List<BoosterX.Core.ValueModel2<string>> GetList()
	{
		return _items;
	}

	public void SetList(List<BoosterX.Core.ValueModel2<string>> items)
	{
		_items = items;
	}

	public List<BoosterX.Core.ValueModel2<uint>> GetList2()
	{
		return _list2;
	}

	public void SetListValueModel2(List<BoosterX.Core.ValueModel2<uint>> items)
	{
		_list2 = items;
	}

	public List<BoosterX.Core.ValueModel2<ulong>> GetList3()
	{
		return _list3;
	}

	public void SetList2(List<BoosterX.Core.ValueModel2<ulong>> items)
	{
		_list3 = items;
	}

	public List<BoosterX.Core.ValueModel2<byte[]>> GetList4()
	{
		return _list4;
	}

	public void SetList3(List<BoosterX.Core.ValueModel2<byte[]>> items)
	{
		_list4 = items;
	}
}
