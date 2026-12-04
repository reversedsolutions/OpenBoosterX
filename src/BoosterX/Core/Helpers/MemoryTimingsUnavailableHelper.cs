using BoosterX.Modules.Common.Utils.Hardware.MemoryMsrReader;

namespace BoosterX.Core;

internal static class MemoryTimingsUnavailableHelper
{
	internal static string FormatText(ActiveMemorySnapshot activeMemorySnapshot)
	{
		string text = activeMemorySnapshot?.Status;
		if (!(text == "available"))
		{
			if (!(text == "partial"))
			{
				string result;
				switch (activeMemorySnapshot?.Reason)
				{
				default:
					result = "MemoryTimingsUnavailable";
					break;
				case "busy":
					result = "MemoryTimingsBusy";
					break;
				case "driver-unavailable":
				case "module-unavailable":
					result = "MemoryTimingsDriverUnavailable";
					break;
				case "unsupported-memory":
					result = "MemoryTimingsUnsupportedMemory";
					break;
				case "unsupported-cpu":
					result = "MemoryTimingsUnsupportedCpu";
					break;
				}
				return result;
			}
			return "MemoryTimingsPartial";
		}
		return "MemoryTimingsAvailable";
	}
}
