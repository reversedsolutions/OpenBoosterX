using System;
using System.Collections.Generic;

namespace BoosterX.Core;

internal sealed class StateModel13
{
	private string _text = "AmdFirmwarePlanNotCreated";

	private string _text2 = string.Empty;

	private string _text3 = string.Empty;

	private string _provider = string.Empty;

	private VendorModel _vendorModel = VendorModel.GetInstance();

	private ToolNameModel _toolNameModel = ToolNameModel.GetInstance();

	private string _snapshot = string.Empty;

	private IReadOnlyList<FieldModel> _items = Array.Empty<FieldModel>();

	private IReadOnlyList<string> _readOnlyList2 = Array.Empty<string>();

	private CatalogIdModelManager _catalogIdModelManager;

	public State9 State { get; set; }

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

	public string GetProvider()
	{
		return _provider;
	}

	public void SetText3(string value)
	{
		_provider = value;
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

	public string GetSnapshot()
	{
		return _snapshot;
	}

	public void SetText4(string value)
	{
		_snapshot = value;
	}

	public IReadOnlyList<FieldModel> GetReadOnlyList()
	{
		return _items;
	}

	public void SetFieldModel(IReadOnlyList<FieldModel> items)
	{
		_items = items;
	}

	public IReadOnlyList<string> GetReadOnlyList2()
	{
		return _readOnlyList2;
	}

	public void SetString(IReadOnlyList<string> items)
	{
		_readOnlyList2 = items;
	}

	public CatalogIdModelManager GetCatalogIdModelManager()
	{
		return _catalogIdModelManager;
	}

	public void SetCatalogIdModelManager(CatalogIdModelManager catalogIdModelManager)
	{
		_catalogIdModelManager = catalogIdModelManager;
	}

	public bool Validate()
	{
		return true;
	}

	public string GetText4()
	{
		return "AmdFirmwareBackupExportOnlyNotFullFirmware";
	}

	internal static StateModel13 Create(string value, ScalarModel2 scalarModel2)
	{
		StateModel13 stateModel = new StateModel13();
		stateModel.State = (State9)0;
		stateModel.SetText(value);
		string text;
		if (scalarModel2 != null)
		{
			text = scalarModel2.GetText3();
			if (text != null)
			{
				goto IL_0029;
			}
		}
		text = string.Empty;
		goto IL_0029;
		IL_007a:
		string text2;
		stateModel.SetTextString((string)text2);
		string text3;
		if (scalarModel2 != null)
		{
			text3 = scalarModel2.GetCatalogFp();
			if (text3 != null)
			{
				goto IL_0095;
			}
		}
		text3 = string.Empty;
		goto IL_0095;
		IL_0044:
		VendorModel vendorModel;
		stateModel.SetVendorModel((VendorModel)vendorModel);
		ToolNameModel toolNameModel;
		if (scalarModel2 != null)
		{
			toolNameModel = scalarModel2.GetToolNameModel();
			if (toolNameModel != null)
			{
				goto IL_005f;
			}
		}
		toolNameModel = ToolNameModel.GetInstance();
		goto IL_005f;
		IL_0029:
		stateModel.SetText4(text);
		if (scalarModel2 != null)
		{
			vendorModel = scalarModel2.GetVendorModel();
			if (vendorModel != null)
			{
				goto IL_0044;
			}
		}
		vendorModel = VendorModel.GetInstance();
		goto IL_0044;
		IL_005f:
		stateModel.SetToolNameModel(toolNameModel);
		if (scalarModel2 != null)
		{
			text2 = scalarModel2.GetCatalog();
			if (text2 != null)
			{
				goto IL_007a;
			}
		}
		text2 = string.Empty;
		goto IL_007a;
		IL_0095:
		stateModel.SetText2(text3);
		return stateModel;
	}
}
