using BoosterX.UI;

namespace BoosterX.Core;

internal sealed class ScopeModel2
{
	private string _text;

	private string _text2 = "Current";

	private CandidateMode _candidateMode;

	private int _number = 1;

	private int _number2 = 25;

	public GlobalMode Scope { get; set; }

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

	public CandidateMode GetCandidateMode()
	{
		return _candidateMode;
	}

	public void SetCandidateMode(CandidateMode candidateMode)
	{
		_candidateMode = candidateMode;
	}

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
}
