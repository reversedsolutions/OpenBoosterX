using System;
using System.Collections.Generic;

namespace BoosterX.Core;

internal sealed class ScalarModel2
{
	private string _schema = "2";

	private VendorModel _vendorModel = VendorModel.GetInstance();

	private ToolNameModel _toolNameModel = ToolNameModel.GetInstance();

	private string _text = string.Empty;

	private string _text2 = string.Empty;

	private string _catalog = string.Empty;

	private string _catalogFp = string.Empty;

	private string _provider = string.Empty;

	private bool _flag;

	private GuidModel3 _guidModel3;

	private GuidModel3 _guidModel32;

	private GuidModel3 _guidModel33;

	private GuidModel3 _guidModel34;

	private GuidModel3 _guidModel35;

	private GuidModel3 _guidModel36;

	private GuidModel3 _guidModel37;

	private GuidModel3 _guidModel38;

	private GuidModel3 _guidModel39;

	private GuidModel3 _guidModel310;

	private GuidModel3 _guidModel311;

	private StateModel11 _stateModel11;

	private IReadOnlyDictionary<string, GuidModel3> _readOnlyDictionary;

	private IReadOnlyDictionary<string, GuidModel3> _readOnlyDictionary2;

	private IReadOnlyDictionary<string, StateModel11> _readOnlyDictionary3;

	private IReadOnlyList<DetailModel> _items;

	private string _text3;

	private IReadOnlyDictionary<PboModeMode, GuidModel3> _readOnlyDictionary4;

	public GuidModel3 Scalar { get; set; }

	public ScalarModel2()
	{
		GuidModel3 guidModel = new GuidModel3();
		guidModel.SetPboModeMode(PboModeMode.PboMode);
		_guidModel3 = guidModel;
		GuidModel3 guidModel2 = new GuidModel3();
		guidModel2.SetPboModeMode(PboModeMode.PboLimitsMode);
		_guidModel32 = guidModel2;
		GuidModel3 guidModel3 = new GuidModel3();
		guidModel3.SetPboModeMode(PboModeMode.PptLimitWatts);
		_guidModel33 = guidModel3;
		GuidModel3 guidModel4 = new GuidModel3();
		guidModel4.SetPboModeMode(PboModeMode.TdcLimitAmps);
		_guidModel34 = guidModel4;
		GuidModel3 guidModel5 = new GuidModel3();
		guidModel5.SetPboModeMode(PboModeMode.EdcLimitAmps);
		_guidModel35 = guidModel5;
		GuidModel3 guidModel6 = new GuidModel3();
		guidModel6.SetPboModeMode(PboModeMode.ThermalLimitCelsius);
		_guidModel36 = guidModel6;
		GuidModel3 guidModel7 = new GuidModel3();
		guidModel7.SetPboModeMode(PboModeMode.Scalar);
		Scalar = guidModel7;
		GuidModel3 guidModel8 = new GuidModel3();
		guidModel8.SetPboModeMode(PboModeMode.BoostOverrideMhz);
		_guidModel37 = guidModel8;
		GuidModel3 guidModel9 = new GuidModel3();
		guidModel9.SetPboModeMode(PboModeMode.CoMode);
		_guidModel38 = guidModel9;
		GuidModel3 guidModel10 = new GuidModel3();
		guidModel10.SetPboModeMode(PboModeMode.CoUnit);
		_guidModel39 = guidModel10;
		GuidModel3 guidModel11 = new GuidModel3();
		guidModel11.SetPboModeMode(PboModeMode.CoAllCoreSign);
		_guidModel310 = guidModel11;
		GuidModel3 guidModel12 = new GuidModel3();
		guidModel12.SetPboModeMode(PboModeMode.CoAllCoreMagnitude);
		_guidModel311 = guidModel12;
		_stateModel11 = new StateModel11();
		_readOnlyDictionary = new Dictionary<string, GuidModel3>(StringComparer.Ordinal);
		_readOnlyDictionary2 = new Dictionary<string, GuidModel3>(StringComparer.Ordinal);
		_readOnlyDictionary3 = new Dictionary<string, StateModel11>(StringComparer.Ordinal);
		_items = Array.Empty<DetailModel>();
		_text3 = string.Empty;
		_readOnlyDictionary4 = new Dictionary<PboModeMode, GuidModel3>();
	}

	public string GetSchema()
	{
		return _schema;
	}

	public void SetText(string value)
	{
		_schema = value;
	}

	public VendorModel GetVendorModel()
	{
		return _vendorModel;
	}

	public void SetVendorModel(VendorModel vendorModel)
	{
		_vendorModel = vendorModel;
	}

	public ToolNameModel GetToolNameModel()
	{
		return _toolNameModel;
	}

	public void SetToolNameModel(ToolNameModel toolNameModel)
	{
		_toolNameModel = toolNameModel;
	}

	public string GetText()
	{
		return _text;
	}

	public void SetTextString(string value)
	{
		_text = value;
	}

	public string GetText2()
	{
		return _text2;
	}

	public void SetText2(string value)
	{
		_text2 = value;
	}

	public string GetCatalog()
	{
		return _catalog;
	}

	public void SetText3(string value)
	{
		_catalog = value;
	}

	public string GetCatalogFp()
	{
		return _catalogFp;
	}

	public void SetText4(string value)
	{
		_catalogFp = value;
	}

	public string GetProvider()
	{
		return _provider;
	}

	public void SetText5(string value)
	{
		_provider = value;
	}

	public bool GetFlag()
	{
		return _flag;
	}

	public void SetFlag(bool enabled)
	{
		_flag = enabled;
	}

	public GuidModel3 GetGuidModel3()
	{
		return _guidModel3;
	}

	public void SetGuidModel3(GuidModel3 guidModel3)
	{
		_guidModel3 = guidModel3;
	}

	public GuidModel3 GetGuidModel32()
	{
		return _guidModel32;
	}

	public void SetGuidModel32(GuidModel3 guidModel3)
	{
		_guidModel32 = guidModel3;
	}

	public GuidModel3 GetGuidModel33()
	{
		return _guidModel33;
	}

	public void SetGuidModel33(GuidModel3 guidModel3)
	{
		_guidModel33 = guidModel3;
	}

	public GuidModel3 GetGuidModel34()
	{
		return _guidModel34;
	}

	public void SetGuidModel34(GuidModel3 guidModel3)
	{
		_guidModel34 = guidModel3;
	}

	public GuidModel3 GetGuidModel35()
	{
		return _guidModel35;
	}

	public void SetGuidModel35(GuidModel3 guidModel3)
	{
		_guidModel35 = guidModel3;
	}

	public GuidModel3 GetGuidModel36()
	{
		return _guidModel36;
	}

	public void SetGuidModel36(GuidModel3 guidModel3)
	{
		_guidModel36 = guidModel3;
	}

	public GuidModel3 GetGuidModel37()
	{
		return _guidModel37;
	}

	public void SetGuidModel37(GuidModel3 guidModel3)
	{
		_guidModel37 = guidModel3;
	}

	public GuidModel3 GetGuidModel38()
	{
		return _guidModel38;
	}

	public void SetGuidModel38(GuidModel3 guidModel3)
	{
		_guidModel38 = guidModel3;
	}

	public GuidModel3 GetGuidModel39()
	{
		return _guidModel39;
	}

	public void SetGuidModel39(GuidModel3 guidModel3)
	{
		_guidModel39 = guidModel3;
	}

	public GuidModel3 GetGuidModel310()
	{
		return _guidModel310;
	}

	public void SetGuidModel310(GuidModel3 guidModel3)
	{
		_guidModel310 = guidModel3;
	}

	public GuidModel3 GetGuidModel311()
	{
		return _guidModel311;
	}

	public void SetGuidModel311(GuidModel3 guidModel3)
	{
		_guidModel311 = guidModel3;
	}

	public StateModel11 GetStateModel11()
	{
		return _stateModel11;
	}

	public void SetStateModel11(StateModel11 stateModel11)
	{
		_stateModel11 = stateModel11;
	}

	public IReadOnlyDictionary<string, GuidModel3> GetReadOnlyDictionary()
	{
		return _readOnlyDictionary;
	}

	public void SetReadOnlyDictionary(IReadOnlyDictionary<string, GuidModel3> map)
	{
		_readOnlyDictionary = map;
	}

	public IReadOnlyDictionary<string, GuidModel3> GetReadOnlyDictionary2()
	{
		return _readOnlyDictionary2;
	}

	public void SetReadOnlyDictionary2(IReadOnlyDictionary<string, GuidModel3> map)
	{
		_readOnlyDictionary2 = map;
	}

	public IReadOnlyDictionary<string, StateModel11> GetReadOnlyDictionary3()
	{
		return _readOnlyDictionary3;
	}

	public void SetReadOnlyDictionary3(IReadOnlyDictionary<string, StateModel11> map)
	{
		_readOnlyDictionary3 = map;
	}

	public IReadOnlyList<DetailModel> GetReadOnlyList()
	{
		return _items;
	}

	public void SetDetailModel(IReadOnlyList<DetailModel> items)
	{
		_items = items;
	}

	public string GetText3()
	{
		return _text3;
	}

	public void SetText6(string value)
	{
		_text3 = value;
	}

	public IReadOnlyDictionary<PboModeMode, GuidModel3> GetReadOnlyDictionary4()
	{
		return _readOnlyDictionary4;
	}

	public void SetReadOnlyDictionary4(IReadOnlyDictionary<PboModeMode, GuidModel3> map)
	{
		_readOnlyDictionary4 = map;
	}

	internal IEnumerable<GuidModel3> CreateGuidModel3()
	{
		yield return GetGuidModel3();
		yield return GetGuidModel32();
		yield return GetGuidModel33();
		yield return GetGuidModel34();
		yield return GetGuidModel35();
		yield return GetGuidModel36();
		yield return Scalar;
		yield return GetGuidModel37();
		yield return GetGuidModel38();
		yield return GetGuidModel39();
		yield return GetGuidModel310();
		yield return GetGuidModel311();
		foreach (GuidModel3 value in GetReadOnlyDictionary4().Values)
		{
			yield return value;
		}
	}

	internal GuidModel3 ResolveGuidModel3(PboModeMode pboModeMode)
	{
		switch (pboModeMode)
		{
		case PboModeMode.PboMode:
			return GetGuidModel3();
		case PboModeMode.PptLimitWatts:
			return GetGuidModel33();
		case PboModeMode.TdcLimitAmps:
			return GetGuidModel34();
		case PboModeMode.EdcLimitAmps:
			return GetGuidModel35();
		case PboModeMode.CoMode:
			return GetGuidModel38();
		case PboModeMode.CoUnit:
			return GetGuidModel39();
		case PboModeMode.PboLimitsMode:
			return GetGuidModel32();
		case PboModeMode.CoAllCoreSign:
			return GetGuidModel310();
		case PboModeMode.CoAllCoreMagnitude:
			return GetGuidModel311();
		default:
		{
			GuidModel3 guidModel;
			if (!GetReadOnlyDictionary4().TryGetValue(pboModeMode, out var value))
			{
				guidModel = new GuidModel3();
				guidModel.SetPboModeMode(pboModeMode);
			}
			else
			{
				guidModel = value;
			}
			return guidModel;
		}
		case PboModeMode.ThermalLimitCelsius:
			return GetGuidModel36();
		case PboModeMode.Scalar:
			return Scalar;
		case PboModeMode.BoostOverrideMhz:
			return GetGuidModel37();
		}
	}
}
