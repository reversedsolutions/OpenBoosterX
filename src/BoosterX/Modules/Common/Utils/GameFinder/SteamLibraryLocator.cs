using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using BoosterX.Core;
using GFinder.RegistryUtils;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;

namespace BoosterX.Modules.Common.Utils.GameFinder;

internal static class SteamLibraryLocator
{
	public static readonly ValueRecord4 ValueRecord4 = "config";

	public static readonly ValueRecord4 ValueRecord42 = "libraryfolders.vdf";

	public static readonly ValueRecord4 ValueRecord43 = "userdata";

	public static BoosterX.Core.ValueModel<AbsolutePath> ResolveValueModel(ICoreItem34Provider coreItem34Provider, IBoosterXService boosterXService, ILogger logger)
	{
		if (TryGetValue(coreItem34Provider, boosterXService, logger ?? NullLogger.Instance, out var absolutePath))
		{
			return absolutePath;
		}
		return ErrorsModel.CreateValueModelString<AbsolutePath>("Failed to find Steam");
	}

	public static bool TryGetValue(ICoreItem34Provider coreItem34Provider, IBoosterXService boosterXService, ILogger logger, out AbsolutePath absolutePath)
	{
		absolutePath = default(AbsolutePath);
		AbsolutePath absolutePath11 = CreateAbsolutePath(coreItem34Provider).FirstOrDefault((AbsolutePath absolutePath10) => IsValidAbsolutePath(absolutePath10, logger));
		if (absolutePath11 != default(AbsolutePath))
		{
			logger.LogInformation("Found Steam at the default installation path `{Path}`", absolutePath11);
			absolutePath = absolutePath11;
			return true;
		}
		if (boosterXService == null)
		{
			logger.LogWarning("Unable to find Steam at the default installation paths");
			return false;
		}
		if (!TryGetValueICoreItem34Provider(coreItem34Provider, boosterXService, logger, out var absolutePath12))
		{
			logger.LogWarning("Unable to find Steam at the default installation paths and the registry");
			return false;
		}
		if (!IsValidAbsolutePath(absolutePath12, logger))
		{
			return false;
		}
		absolutePath = absolutePath12;
		return true;
	}

	public static bool IsValidAbsolutePath(AbsolutePath absolutePath, ILogger logger)
	{
		if (!absolutePath.Validate())
		{
			logger.LogDebug("Directory at `{Path}` isn't a valid steam installation because the directory doesn't exist", absolutePath);
			return false;
		}
		AbsolutePath absolutePath2 = ResolveAbsolutePath(absolutePath);
		if (absolutePath2.Validate2())
		{
			return true;
		}
		logger.LogDebug("Directory at `{DirectoryPath}` isn't a valid steam installation because the library folders file at `{FilePath}` doesn't exist", absolutePath, absolutePath2);
		return false;
	}

	public static AbsolutePath ResolveAbsolutePath(AbsolutePath absolutePath)
	{
		return absolutePath.CreateAbsolutePath(ValueRecord4).CreateAbsolutePath(ValueRecord42);
	}

	public static AbsolutePath ResolveAbsolutePath2(AbsolutePath absolutePath, SteamId steamId)
	{
		return absolutePath.CreateAbsolutePath(ValueRecord43).CreateAbsolutePathString(steamId.CalculateValue().ToString(CultureInfo.InvariantCulture));
	}

	public static BoosterX.Core.ValueModel<AbsolutePath> ResolveValueModelICoreItem34Provider(ICoreItem34Provider coreItem34Provider, IBoosterXService boosterXService, ILogger logger)
	{
		if (TryGetValueICoreItem34Provider(coreItem34Provider, boosterXService, logger ?? NullLogger.Instance, out var absolutePath))
		{
			return absolutePath;
		}
		return ErrorsModel.CreateValueModelString<AbsolutePath>("Unable to get Steam path from registry");
	}

	public static bool TryGetValueICoreItem34Provider(ICoreItem34Provider coreItem34Provider, IBoosterXService boosterXService, ILogger logger, out AbsolutePath absolutePath)
	{
		absolutePath = default(AbsolutePath);
		try
		{
			using IRegistry3 registry = boosterXService.ResolveIRegistry3(RegistryHive.CurrentUser, Registry64Mode.Default).ResolveIRegistry3("Software\\Valve\\Steam");
			if (registry == null)
			{
				logger.LogWarning("Unable to open the Steam registry key `{RegistryKey}`", "Software\\Valve\\Steam");
				return false;
			}
			if (!registry.TryGetValue2("SteamPath", out var text))
			{
				logger.LogWarning("Unable to get string value `{RegistryValueName}` from Steam registry key `{RegistryKey}`", "SteamPath", "Software\\Valve\\Steam");
				return false;
			}
			absolutePath = coreItem34Provider.CreateAbsolutePath(text);
			return true;
		}
		catch (Exception exception)
		{
			logger.LogError(exception, "Exception thrown while getting the Steam installation path from the registry");
			return false;
		}
	}

	public static IEnumerable<AbsolutePath> CreateAbsolutePath(ICoreItem34Provider coreItem34Provider)
	{
		if (coreItem34Provider.GetCoreItem34().Validate())
		{
			yield return coreItem34Provider.ResolveAbsolutePath(ProgramFilesX86DirectoryMode.ProgramFilesX86Directory).CreateAbsolutePathString("Steam");
		}
		else if (coreItem34Provider.GetCoreItem34().Validate2())
		{
			yield return coreItem34Provider.ResolveAbsolutePath(ProgramFilesX86DirectoryMode.LocalApplicationDataDirectory).CreateAbsolutePathString("Steam");
			yield return coreItem34Provider.ResolveAbsolutePath(ProgramFilesX86DirectoryMode.HomeDirectory).CreateAbsolutePathString(".steam").CreateAbsolutePathString("debian-installation");
			yield return coreItem34Provider.ResolveAbsolutePath(ProgramFilesX86DirectoryMode.HomeDirectory).CreateAbsolutePathString(".var/app/com.valvesoftware.Steam/data/Steam");
			yield return coreItem34Provider.ResolveAbsolutePath(ProgramFilesX86DirectoryMode.HomeDirectory).CreateAbsolutePathString(".var/app/com.valvesoftware.Steam/.local/share/Steam");
			yield return coreItem34Provider.ResolveAbsolutePath(ProgramFilesX86DirectoryMode.HomeDirectory).CreateAbsolutePathString("snap/steam/common/.local/share/Steam");
			yield return coreItem34Provider.ResolveAbsolutePath(ProgramFilesX86DirectoryMode.HomeDirectory).CreateAbsolutePathString(".steam").CreateAbsolutePathString("steam");
			yield return coreItem34Provider.ResolveAbsolutePath(ProgramFilesX86DirectoryMode.HomeDirectory).CreateAbsolutePathString(".steam");
			yield return coreItem34Provider.ResolveAbsolutePath(ProgramFilesX86DirectoryMode.HomeDirectory).CreateAbsolutePathString(".local").CreateAbsolutePathString(".steam");
		}
		else
		{
			if (!coreItem34Provider.GetCoreItem34().Validate3())
			{
				throw new PlatformNotSupportedException("GameFinder doesn't support the current platform!");
			}
			yield return coreItem34Provider.ResolveAbsolutePath(ProgramFilesX86DirectoryMode.LocalApplicationDataDirectory).CreateAbsolutePathString("Steam");
		}
	}
}
