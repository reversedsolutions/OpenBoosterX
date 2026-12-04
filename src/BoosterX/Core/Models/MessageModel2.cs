namespace BoosterX.Core;

internal sealed class MessageModel2
{
	private AdapterIndexDto2 _adapterIndexDto2;

	private EngineMissingMode _engineMissingMode;

	private int _number;

	private string _text;

	private string _text2;

	private int _number2;

	private string _text3;

	private bool _flag;

	public string Message { get; set; }

	public string Details { get; set; }

	public AdapterIndexDto2 GetAdapterIndexDto2()
	{
		return _adapterIndexDto2;
	}

	public void SetAdapterIndexDto2(AdapterIndexDto2 adapterIndexDto2)
	{
		_adapterIndexDto2 = adapterIndexDto2;
	}

	public EngineMissingMode GetEngineMissingMode()
	{
		return _engineMissingMode;
	}

	public void SetEngineMissingMode(EngineMissingMode engineMissingMode)
	{
		_engineMissingMode = engineMissingMode;
	}

	public int GetNumber()
	{
		return _number;
	}

	public void SetNumber(int value)
	{
		_number = value;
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

	public int GetNumber2()
	{
		return _number2;
	}

	public void SetNumberInt32(int value)
	{
		_number2 = value;
	}

	public string GetText3()
	{
		return _text3;
	}

	public void SetText2(string value)
	{
		_text3 = value;
	}

	public bool GetFlag()
	{
		return _flag;
	}

	public void SetFlag(bool enabled)
	{
		_flag = enabled;
	}
}
