namespace BoosterX.Core;

internal sealed class ExecutablePathModelManager
{
	private bool _flag;

	private string _text;

	private ExecutablePathModel3 _executablePathModel3;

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

	public ExecutablePathModel3 GetExecutablePathModel3()
	{
		return _executablePathModel3;
	}

	public void SetExecutablePathModel3(ExecutablePathModel3 executablePathModel3)
	{
		_executablePathModel3 = executablePathModel3;
	}
}
