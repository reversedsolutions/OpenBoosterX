using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text.Json;
using System.Text.Json.Serialization;
using BoosterX.Modules.Common.Utils.GameFinder;
using BoosterX.Modules.Tweaking.Modules.Nvidia;
using GFinder.Launcher.Heroic.DTOs;
using Microsoft.Extensions.Logging;

namespace BoosterX.Core;

internal sealed class SystemJsonService : BoosterX.Core.EqualityComparerHandler<BoosterX.Modules.Common.Utils.GameFinder.PathModel, ValueRecord6>
{
	private readonly ICoreItem34Provider _coreItem34Provider;

	private readonly ILogger _logger;

	private static readonly JsonSerializerOptions _jsonSerializerOptions = new JsonSerializerOptions
	{
		AllowTrailingCommas = true,
		ReadCommentHandling = JsonCommentHandling.Skip,
		NumberHandling = JsonNumberHandling.AllowReadingFromString
	};

	private readonly Func<BoosterX.Modules.Common.Utils.GameFinder.PathModel, ValueRecord6> _factory = (BoosterX.Modules.Common.Utils.GameFinder.PathModel pathModel20) => pathModel20.Id;

	public override IEqualityComparer<ValueRecord6> Items => null;

	public SystemJsonService(ICoreItem34Provider coreItem34Provider, ILogger logger)
	{
		_coreItem34Provider = coreItem34Provider;
		_logger = logger;
	}

	[SpecialName]
	[CompilerGenerated]
	public override Func<BoosterX.Modules.Common.Utils.GameFinder.PathModel, ValueRecord6> CreateDisplayNameModel14()
	{
		return _factory;
	}

	public override IEnumerable<BoosterX.Modules.Common.Utils.GameFinder.OneOf<BoosterX.Modules.Common.Utils.GameFinder.PathModel, ErrorMessage>> GetOneOf()
	{
		AbsolutePath absolutePath22 = CreateAbsolutePath(_coreItem34Provider).FirstOrDefault((AbsolutePath absolutePath21) => absolutePath21.Validate());
		if (absolutePath22 == default(AbsolutePath))
		{
			yield return new ErrorMessage("Didn't find any heroic files, this can be ignored if heroic isn't installed");
			yield break;
		}
		AbsolutePath absolutePath23 = ResolveAbsolutePath2(absolutePath22);
		if (!absolutePath23.Validate2())
		{
			yield return new ErrorMessage($"Didn't find the installed.json file in `{absolutePath22}`. This can be ignored if you haven't signed into GOG on Heroic yet.");
			yield break;
		}
		IEnumerable<BoosterX.Modules.Common.Utils.GameFinder.OneOf<BoosterX.Modules.Common.Utils.GameFinder.PathModel, ErrorMessage>> enumerable = CreateOneOfAbsolutePath(absolutePath23, absolutePath22);
		foreach (BoosterX.Modules.Common.Utils.GameFinder.OneOf<BoosterX.Modules.Common.Utils.GameFinder.PathModel, ErrorMessage> item in enumerable)
		{
			yield return item;
		}
	}

	internal IEnumerable<BoosterX.Modules.Common.Utils.GameFinder.OneOf<BoosterX.Modules.Common.Utils.GameFinder.PathModel, ErrorMessage>> CreateOneOfAbsolutePath(AbsolutePath absolutePath, AbsolutePath absolutePath2)
	{
		using Stream utf8Json = absolutePath.GetCoreItem34Provider().ResolveStream(absolutePath);
		Root root = JsonSerializer.Deserialize<Root>(utf8Json, _jsonSerializerOptions);
		if ((object)root == null)
		{
			yield return new ErrorMessage($"Unable to deserialize `{absolutePath}`");
			yield break;
		}
		foreach (PlatformModel item in root.Installed)
		{
			BoosterX.Modules.Common.Utils.GameFinder.OneOf<BoosterX.Modules.Common.Utils.GameFinder.PathModel, ErrorMessage> oneOf;
			try
			{
				oneOf = ResolveOneOf(item, absolutePath2, absolutePath.GetCoreItem34Provider());
			}
			catch (Exception exception)
			{
				oneOf = new ErrorMessage(exception, $"Unable to parse in {absolutePath}: `{item}`");
			}
			yield return oneOf;
		}
	}

	internal BoosterX.Modules.Common.Utils.GameFinder.OneOf<BoosterX.Modules.Common.Utils.GameFinder.PathModel, ErrorMessage> ResolveOneOf(PlatformModel platformModel, AbsolutePath absolutePath, ICoreItem34Provider coreItem34Provider)
	{
		if (!long.TryParse(platformModel.AppName, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result))
		{
			return new ErrorMessage("The value \"appName\" is not a number: \"" + platformModel.AppName + "\"");
		}
		ulong result2;
		if (string.IsNullOrWhiteSpace(platformModel.BuildId))
		{
			result2 = 0uL;
		}
		else if (!ulong.TryParse(platformModel.BuildId, NumberStyles.Integer, CultureInfo.InvariantCulture, out result2))
		{
			return new ErrorMessage("The value \"buildID\" is not a number: \"" + platformModel.BuildId + "\"");
		}
		string platform = platformModel.Platform;
		OSPlatform oSPlatform = ((platform == "windows") ? OSPlatform.Windows : ((platform == "linux") ? OSPlatform.Linux : OSPlatform.Create(platformModel.Platform)));
		OSPlatform oSPlatform2 = oSPlatform;
		WineDataService item = null;
		bool flag = Environment.OSVersion.Platform == PlatformID.Unix || Environment.OSVersion.Platform == PlatformID.MacOSX;
		if (oSPlatform2 == OSPlatform.Windows && flag && ResolveOneOfPlatformModel(platformModel, absolutePath, result).TryGetValue(out var item2, out item))
		{
			_logger.LogWarning("Unable to extract WineData for `{Id}`: {Message}", result, item2.Name);
		}
		List<ValueRecord6> list = new List<ValueRecord6>();
		foreach (string installedDLC in platformModel.InstalledDLCs)
		{
			if (long.TryParse(installedDLC, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result3))
			{
				list.Add(ValueRecord6.Create(result3));
			}
		}
		AbsolutePath absolutePath2 = coreItem34Provider.CreateAbsolutePath(platformModel.InstallPath);
		return new BoosterX.Modules.Common.Utils.GameFinder.PathModel(ValueRecord6.Create(result), platformModel.AppName, absolutePath2, result2, item, oSPlatform2, list);
	}

	internal BoosterX.Modules.Common.Utils.GameFinder.OneOf<WineDataService, ErrorMessage> ResolveOneOfPlatformModel(PlatformModel platformModel, AbsolutePath absolutePath, long count2)
	{
		AbsolutePath absolutePath2 = ResolveAbsolutePath(absolutePath, count2.ToString(CultureInfo.InvariantCulture));
		if (!absolutePath2.Validate2())
		{
			return new ErrorMessage($"File `{absolutePath2}` doesn't exist!");
		}
		using Stream utf8Json = absolutePath2.GetCoreItem34Provider().ResolveStream(absolutePath2);
		using JsonDocument jsonDocument = JsonDocument.Parse(utf8Json, new JsonDocumentOptions
		{
			AllowTrailingCommas = true,
			CommentHandling = JsonCommentHandling.Skip
		});
		AutoInstallDxvkModel autoInstallDxvkModel = jsonDocument.RootElement.GetProperty(count2.ToString(CultureInfo.InvariantCulture)).Deserialize<AutoInstallDxvkModel>();
		if ((object)autoInstallDxvkModel == null)
		{
			return new ErrorMessage($"Unable to deserialize `{absolutePath2}`");
		}
		AbsolutePath absolutePath3 = _coreItem34Provider.CreateAbsolutePath(autoInstallDxvkModel.WinePrefix);
		Dictionary<string, string> dictionary = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
		if (autoInstallDxvkModel.EnvironmentOptions != null && autoInstallDxvkModel.EnvironmentOptions.Count > 0)
		{
			foreach (KeyModel2 environmentOption in autoInstallDxvkModel.EnvironmentOptions)
			{
				dictionary[environmentOption.Key] = environmentOption.Value;
			}
		}
		return new WineDataService(absolutePath3, dictionary, autoInstallDxvkModel.WineVersion);
	}

	internal static AbsolutePath ResolveAbsolutePath(AbsolutePath absolutePath, string text)
	{
		return absolutePath.CreateAbsolutePathString("GamesConfig").CreateAbsolutePathString(text + ".json");
	}

	internal static AbsolutePath ResolveAbsolutePath2(AbsolutePath absolutePath)
	{
		return absolutePath.CreateAbsolutePathString("gog_store").CreateAbsolutePathString("installed.json");
	}

	internal static IEnumerable<AbsolutePath> CreateAbsolutePath(ICoreItem34Provider coreItem34Provider)
	{
		yield return coreItem34Provider.ResolveAbsolutePath(ProgramFilesX86DirectoryMode.XDG_CONFIG_HOME).CreateAbsolutePathString("heroic");
		yield return coreItem34Provider.ResolveAbsolutePath(ProgramFilesX86DirectoryMode.HomeDirectory).CreateAbsolutePathString(".var").CreateAbsolutePathString("app")
			.CreateAbsolutePathString("com.heroicgameslauncher.hgl")
			.CreateAbsolutePathString("config")
			.CreateAbsolutePathString("heroic");
	}
}
