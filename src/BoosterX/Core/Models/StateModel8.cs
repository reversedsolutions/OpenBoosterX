namespace BoosterX.Core;

internal sealed class StateModel8
{
	private string _text;

	private ExecutablePathModel3 _executablePathModel3;

	private RegisteredMode? _registeredMode;

	public AmdStartupOption State { get; set; }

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

	public RegisteredMode? GetNullable()
	{
		return _registeredMode;
	}

	public void SetRegisteredMode(RegisteredMode? registeredMode)
	{
		_registeredMode = registeredMode;
	}

	public bool Validate()
	{
		return false;
	}

	public bool Validate2()
	{
		return State == (AmdStartupOption)11;
	}
}
