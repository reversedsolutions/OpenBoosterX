using BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.Protocol;

namespace BoosterX.Core;

internal sealed class UnknownNoReliableReaderService
{
	private AmdPboControl _amdPboControl;

	private int? _nullable;

	private int? _nullable2;

	private double? _nullable3;

	private string _text = "UnknownNoReliableReader";

	private string _text2 = "BoosterXCurrentBootJournal";

	private string _text3;

	public AmdPboControl GetAmdPboControl()
	{
		return _amdPboControl;
	}

	public void SetAmdPboControl(AmdPboControl amdPboControl)
	{
		_amdPboControl = amdPboControl;
	}

	public int? GetNullable()
	{
		return _nullable;
	}

	public void SetInt32(int? value)
	{
		_nullable = value;
	}

	public int? GetNullable2()
	{
		return _nullable2;
	}

	public void SetInt322(int? value)
	{
		_nullable2 = value;
	}

	public double? GetNullable3()
	{
		return _nullable3;
	}

	public void SetDouble(double? value)
	{
		_nullable3 = value;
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
}
