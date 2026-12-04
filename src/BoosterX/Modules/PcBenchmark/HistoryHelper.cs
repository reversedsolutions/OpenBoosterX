using System.IO;
using BoosterX.Modules.AppFeatures.Modules.StoreX;

namespace BoosterX.Modules.PcBenchmark;

internal static class HistoryHelper
{
	internal static string GetText()
	{
		return Path.Combine(DisabledDevicesService.Text9, "PCBenchmarkX");
	}

	internal static string GetText2()
	{
		return Path.Combine(GetText(), "0.8.1");
	}

	internal static string GetString()
	{
		return DisabledDevicesService.Text12;
	}

	internal static string GetText3()
	{
		return Path.Combine(GetString(), "Runs");
	}

	internal static string GetText4()
	{
		return Path.Combine(GetString(), "Diagnostics");
	}

	internal static string GetText5()
	{
		return Path.Combine(GetString(), "history.json");
	}

	internal static string GetText6()
	{
		return Path.Combine(GetString(), "Profiles", "profiles-v1.json");
	}

	internal static string GetText7()
	{
		return Path.Combine(GetString(), "submission-metadata.json");
	}
}
