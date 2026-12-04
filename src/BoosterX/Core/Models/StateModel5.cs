namespace BoosterX.Core;

internal sealed class StateModel5
{
	private int _number;

	private string _text;

	private StateKind _stateKind;

	private string _text2;

	public State4 State { get; set; }

	public int GetNumber()
	{
		return _number;
	}

	public void SetNumber(int value)
	{
		_number = value;
	}

	public uint CalculateValue()
	{
		return (uint)(1 << GetNumber());
	}

	public string GetText()
	{
		return _text;
	}

	public void SetText(string value)
	{
		_text = value;
	}

	public StateKind GetStateKind()
	{
		return _stateKind;
	}

	public void SetStateKind(StateKind stateKind)
	{
		_stateKind = stateKind;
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
