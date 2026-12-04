namespace BoosterX.Core;

internal sealed class CommandModel5
{
	private CommandDto2 _command;

	public string Command => _command.Command;

	public string DefaultValue => _command.DefaultValue;

	public bool IsCheat => _command.IsCheat;

	public bool IsClient => _command.IsClient;

	public bool IsServer => _command.IsServer;

	public string Description
	{
		get
		{
			if (!(_command.Description[LocalizationService.GetString("CurrentLocalization")] == string.Empty))
			{
				return _command.Description[LocalizationService.GetString("CurrentLocalization")];
			}
			return LocalizationService.GetString("NoDescription");
		}
	}

	public CommandModel5(CommandDto2 commandDto2)
	{
		_command = commandDto2;
	}
}
