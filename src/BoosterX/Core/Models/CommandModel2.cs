namespace BoosterX.Core;

internal sealed class CommandModel2 : ObservableViewModelBase
{
	private CommandDto _commandDto;

	public string Command => _commandDto.Command;

	public string Description
	{
		get
		{
			if (!(_commandDto.Description[LocalizationService.GetString("CurrentLocalization")] == string.Empty))
			{
				return LocalizationService.GetString("Description") + ": " + _commandDto.Description[LocalizationService.GetString("CurrentLocalization")];
			}
			return LocalizationService.GetString("NoDescription");
		}
	}

	public CommandModel2(CommandDto commandDto)
	{
		_commandDto = commandDto;
	}
}
