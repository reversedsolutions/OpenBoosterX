using System;
using BoosterX.UI;

namespace BoosterX.Core;

internal sealed class BoostingFPSService
{
	public static ProcessService3 ProcessService3;

	public static void CleanupResources()
	{
		ProcessService3 processService = new ProcessService3("1447755236121907331");
		processService.ApplyIDiscordRpcLogger(new DiscordRpcLoggerKindManager2());
		ProcessService3 = processService;
		if (!ProcessService3.Validate2())
		{
			ProcessService3.Dispose();
			return;
		}
		ProcessService3.ApplyButtonsModel(new ButtonsModel
		{
			State = LocalizationService.GetString("BoostingFPS"),
			Assets = new BoosterX.UI.CoreController
			{
				LargeImage = "logox"
			},
			Timestamps = new BoosterX.UI.StartModel(DateTime.UtcNow),
			Buttons = new LabelDto2[2]
			{
				new LabelDto2
				{
					Label = LocalizationService.GetString("download"),
					Url = "https://boosterx.org/"
				},
				new LabelDto2
				{
					Label = "Discord Server",
					Url = "https://discord.gg/boosterx"
				}
			}
		});
	}

	public static void CleanupResources2()
	{
		try
		{
			ProcessService3?.Dispose();
		}
		catch
		{
		}
	}
}
