using BoosterX.UI;

namespace BoosterX.Core;

internal sealed class BaselineModel
{
	private int _number;

	private int _number2;

	private int _number3;

	private string _text;

	public MonitorAvailableNoEventsMode Status { get; set; }

	public DateTimeEntry Baseline { get; set; }

	public int GetNumber()
	{
		return _number;
	}

	public void SetNumber(int value)
	{
		_number = value;
	}

	public int GetNumber2()
	{
		return _number2;
	}

	public void SetNumberInt32(int value)
	{
		_number2 = value;
	}

	public int GetNumber3()
	{
		return _number3;
	}

	public void SetNumber2(int value)
	{
		_number3 = value;
	}

	public string GetText()
	{
		return _text;
	}

	public void SetText(string value)
	{
		_text = value;
	}

	public bool Validate()
	{
		MonitorAvailableNoEventsMode status = Status;
		if ((uint)status <= 1u)
		{
			return true;
		}
		return false;
	}
}
