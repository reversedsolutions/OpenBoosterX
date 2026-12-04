using System;
using BoosterX.Modules.Common.Utils.GameFinder;

namespace BoosterX.Core;

public static class ExecutablePathRecordHelper
{
	public static bool IsValidExecutablePathRecord(ExecutablePathRecord executablePathRecord, IDiscordRpcLogger discordRpcLogger)
	{
		switch (Environment.OSVersion.Platform)
		{
		case PlatformID.Win32S:
		case PlatformID.Win32Windows:
		case PlatformID.Win32NT:
		case PlatformID.WinCE:
			return new BoosterX.Modules.Common.Utils.GameFinder.RegistryService(discordRpcLogger).WriteFile(executablePathRecord);
		case PlatformID.Unix:
			return new ProcessService4(discordRpcLogger).WriteFile(executablePathRecord);
		default:
			discordRpcLogger?.RunAction4("Unknown Platform: {0}", Environment.OSVersion.Platform);
			throw new PlatformNotSupportedException("Platform does not support registration.");
		case PlatformID.MacOSX:
			return new DiscordProcessLocator(discordRpcLogger).WriteFile(executablePathRecord);
		}
	}
}
