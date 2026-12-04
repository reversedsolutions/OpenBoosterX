namespace BoosterX.Core;

internal sealed class ControlModelManager
{
	private ControlModel _controlModel;

	private CommandModel4 _commandModel4;

	private bool _flag;

	private bool _flag2;

	private string _text;

	public ControlModel GetControlModel()
	{
		return _controlModel;
	}

	public void SetControlModel(ControlModel controlModel)
	{
		_controlModel = controlModel;
	}

	public CommandModel4 GetCommandModel4()
	{
		return _commandModel4;
	}

	public void SetCommandModel4(CommandModel4 commandModel4)
	{
		_commandModel4 = commandModel4;
	}

	public bool GetFlag()
	{
		return _flag;
	}

	public void SetFlag(bool enabled)
	{
		_flag = enabled;
	}

	public bool GetFlag2()
	{
		return _flag2;
	}

	public void SetFlagBoolean(bool enabled)
	{
		_flag2 = enabled;
	}

	public string GetText()
	{
		return _text;
	}

	public void SetText(string value)
	{
		_text = value;
	}
}
