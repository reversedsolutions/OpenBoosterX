using BoosterX.UI;

namespace BoosterX.Core;

internal sealed class SourceModel2
{
	private string _text;

	private string _text2;

	private string _text3;

	private string _text4;

	private string _text5;

	private string _text6;

	private string _text7;

	private uint? _nullable;

	private bool? _nullable2;

	private bool? _nullable3;

	private bool? _nullable4;

	public PnpDeviceMode Source { get; set; }

	public string Name { get; set; }

	public string Manufacturer { get; set; }

	public string InstanceId { get; set; }

	public string ServiceName { get; set; }

	public string SearchText => string.Join(" ", Name, Manufacturer, InstanceId, GetText(), GetText2(), ServiceName, GetText3(), GetText4(), GetText5(), GetText6(), GetText7());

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

	public string GetText5()
	{
		return _text5;
	}

	public void SetText4(string value)
	{
		_text5 = value;
	}

	public string GetText6()
	{
		return _text6;
	}

	public void SetText5(string value)
	{
		_text6 = value;
	}

	public string GetText7()
	{
		return _text7;
	}

	public void SetText6(string value)
	{
		_text7 = value;
	}

	public uint? GetNullable()
	{
		return _nullable;
	}

	public void SetUInt32(uint? value)
	{
		_nullable = value;
	}

	public bool? GetNullable2()
	{
		return _nullable2;
	}

	public void SetBoolean(bool? enabled)
	{
		_nullable2 = enabled;
	}

	public bool? GetNullable3()
	{
		return _nullable3;
	}

	public void SetBoolean2(bool? enabled)
	{
		_nullable3 = enabled;
	}

	public bool? GetNullable4()
	{
		return _nullable4;
	}

	public void SetBoolean3(bool? enabled)
	{
		_nullable4 = enabled;
	}
}
