using System.Collections.Generic;

namespace BoosterX.Core;

public sealed class GetTypeService : NameModel6
{
	public static readonly string Name2 = "IMPORTPOWER";

	public static readonly string Name3 = "ADDORDELETEPOWERSCHEME";

	public GetTypeService()
	{
		base.Name = "GetType";
	}

	protected override void RunAction3(string value)
	{
		if (value == Name3)
		{
			RunAction4(BackEndService.Text2, BackEndService.List3);
		}
	}

	private void RunAction4(string value, List<string> items)
	{
		if (value != string.Empty)
		{
			RunAction2(LocalizationService.GetString("SetActivePowerScheme"));
			ProcessUtilsHelper.LaunchProcess4("powercfg -setactive " + value);
		}
		if (items.Count > 0)
		{
			items.ForEach(RunAction5);
		}
	}

	private void RunAction5(string value)
	{
		RunAction2(LocalizationService.GetString("DeletingPowerScheme"));
		ProcessUtilsHelper.LaunchProcess4("powercfg -delete " + value);
	}
}
