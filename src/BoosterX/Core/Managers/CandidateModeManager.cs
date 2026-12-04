using BoosterX.UI;

namespace BoosterX.Core;

internal sealed class CandidateModeManager
{
	private CandidateMode2 _candidateMode2;

	private int _number;

	private int _number2;

	private int _number3;

	private int _number4;

	private int _number5;

	private int _number6;

	private NoRegressionDetectedMode _noRegressionDetectedMode = NoRegressionDetectedMode.EvidenceInsufficient;

	private string _text;

	private string _text2;

	private BoosterX.UI.UnavailableMode _unavailableMode;

	private string _text3;

	public CandidateMode2 GetCandidateMode2()
	{
		return _candidateMode2;
	}

	public void SetCandidateMode2(CandidateMode2 candidateMode2)
	{
		_candidateMode2 = candidateMode2;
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

	public int GetNumber3()
	{
		return _number3;
	}

	public void SetNumber2(int value)
	{
		_number3 = value;
	}

	public int GetNumber4()
	{
		return _number4;
	}

	public void SetNumber3(int value)
	{
		_number4 = value;
	}

	public int GetNumber5()
	{
		return _number5;
	}

	public void SetNumber4(int value)
	{
		_number5 = value;
	}

	public int GetNumber6()
	{
		return _number6;
	}

	public void SetNumber5(int value)
	{
		_number6 = value;
	}

	public NoRegressionDetectedMode GetNoRegressionDetectedMode()
	{
		return _noRegressionDetectedMode;
	}

	public void SetNoRegressionDetectedMode(NoRegressionDetectedMode noRegressionDetectedMode)
	{
		_noRegressionDetectedMode = noRegressionDetectedMode;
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

	public BoosterX.UI.UnavailableMode GetUnavailableMode()
	{
		return _unavailableMode;
	}

	public void SetUnavailableMode(BoosterX.UI.UnavailableMode unavailableMode)
	{
		_unavailableMode = unavailableMode;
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
