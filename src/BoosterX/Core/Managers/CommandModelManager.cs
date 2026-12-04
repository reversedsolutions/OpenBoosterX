namespace BoosterX.Core;

internal sealed class CommandModelManager
{
	private int _number;

	private int _number2;

	private int _number3;

	private string _text;

	private CommandModel4 _commandModel4;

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

	public CommandModel4 GetCommandModel4()
	{
		return _commandModel4;
	}

	public void SetCommandModel4(CommandModel4 commandModel4)
	{
		_commandModel4 = commandModel4;
	}
}
