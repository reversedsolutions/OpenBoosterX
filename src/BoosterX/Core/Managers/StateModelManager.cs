using System;
using BoosterX.Modules.AppFeatures.Modules.Bios;

namespace BoosterX.Core;

internal sealed class StateModelManager
{
	private bool _flag;

	private Func<StateModel13, bool> _selector;

	private BoosterX.Modules.AppFeatures.Modules.Bios.CatalogIdModel _catalogIdModel;

	private VendorModel _vendorModel = VendorModel.GetInstance();

	private ToolNameModel _toolNameModel = ToolNameModel.GetInstance();

	private string _text = string.Empty;

	private string _text2 = string.Empty;

	public bool GetFlag()
	{
		return _flag;
	}

	public void SetFlag(bool enabled)
	{
		_flag = enabled;
	}

	public Func<StateModel13, bool> GetFunc()
	{
		return _selector;
	}

	public void SetStateModel13(Func<StateModel13, bool> selector)
	{
		_selector = selector;
	}

	public BoosterX.Modules.AppFeatures.Modules.Bios.CatalogIdModel GetCatalogIdModel()
	{
		return _catalogIdModel;
	}

	public void SetCatalogIdModel(BoosterX.Modules.AppFeatures.Modules.Bios.CatalogIdModel catalogIdModel)
	{
		_catalogIdModel = catalogIdModel;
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
}
