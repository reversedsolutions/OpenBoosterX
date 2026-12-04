namespace BoosterX.Core;

internal sealed class ExeNameModel
{
	private readonly string _text;

	private readonly ExeNameKind _exeNameKind;

	public string ExeName { get; }

	public int Score { get; }

	public ExeNameModel(string value, string text, ExeNameKind exeNameKind, int count3)
	{
		_text = value ?? string.Empty;
		ExeName = text ?? string.Empty;
		_exeNameKind = exeNameKind;
		Score = count3;
	}

	public string GetText()
	{
		return _text;
	}

	public ExeNameKind GetExeNameKind()
	{
		return _exeNameKind;
	}
}
