namespace BoosterX.Core;

internal sealed class ReasonModel19
{
	private bool _flag;

	private string _text = string.Empty;

	private string _text2 = string.Empty;

	private int? _nullable;

	private string _text3 = string.Empty;

	private string _text4 = string.Empty;

	private VendorModel _vendorModel = VendorModel.GetInstance();

	private ToolNameModel _toolNameModel = ToolNameModel.GetInstance();

	public string Reason { get; set; } = string.Empty;


	public bool GetFlag()
	{
		return _flag;
	}

	public void SetFlag(bool enabled)
	{
		_flag = enabled;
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

	public int? GetNullable()
	{
		return _nullable;
	}

	public void SetInt32(int? value)
	{
		_nullable = value;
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

	internal static ReasonModel19 Create(string value)
	{
		ReasonModel19 reasonModel = new ReasonModel19();
		reasonModel.SetFlag(enabled: false);
		reasonModel.Reason = value;
		return reasonModel;
	}
}
