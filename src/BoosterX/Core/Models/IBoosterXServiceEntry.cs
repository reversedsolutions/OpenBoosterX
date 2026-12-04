using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using BoosterX.Modules.Common.Utils.GameFinder;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;

namespace BoosterX.Core;

internal sealed class IBoosterXServiceEntry : BoosterX.Core.EqualityComparerHandler<PathModel5, DefaultValueRecord4>
{
	private readonly IBoosterXService _boosterXService;

	private readonly ICoreItem34Provider _coreItem34Provider;

	private readonly ILogger _logger;

	private static readonly CoreController12 _coreController12;

	public override IEqualityComparer<DefaultValueRecord4> Items => null;

	public IBoosterXServiceEntry(ICoreItem34Provider coreItem34Provider, IBoosterXService boosterXService, ILogger<IBoosterXServiceEntry> logger = null)
	{
		_coreItem34Provider = coreItem34Provider;
		_boosterXService = boosterXService;
		_logger = logger ?? NullLogger<IBoosterXServiceEntry>.Instance;
	}

	static IBoosterXServiceEntry()
	{
		CoreController12 coreController = new CoreController12();
		coreController.SetFlag(enabled: true);
		coreController.SetFlagBoolean(enabled: true);
		_coreController12 = coreController;
	}

	[SpecialName]
	public override Func<PathModel5, DefaultValueRecord4> CreateDisplayNameModel14()
	{
		return (PathModel5 pathModel512) => pathModel512.GetDefaultValueRecord4();
	}

	public override IEnumerable<BoosterX.Modules.Common.Utils.GameFinder.OneOf<PathModel5, ErrorMessage>> GetOneOf()
	{
		if (!SteamLibraryLocator.TryGetValue(_coreItem34Provider, _boosterXService, _logger, out var absolutePath))
		{
			yield break;
		}
		AbsolutePath absolutePath2 = SteamLibraryLocator.ResolveAbsolutePath(absolutePath);
		BoosterX.Core.ValueModel<CountModel2> valueModel = ExpectedNameHelper.ResolveValueModel(absolutePath2);
		if (valueModel.Validate())
		{
			_logger.LogWarning("Failed to parse library folders file `{FilePath}`: `{Errors}`", absolutePath2, valueModel.Errors);
			yield break;
		}
		CountModel2 value = valueModel.Value;
		_logger.LogInformation("Found `{Count}` library folders in the library folders file `{FilePath}`", value.Count, absolutePath2);
		foreach (PathModel12 item in value)
		{
			AbsolutePath path = item.Path;
			_logger.LogDebug("Testing library folder `{Path}`", path);
			if (!_coreItem34Provider.IsValidAbsolutePath(path))
			{
				_logger.LogWarning("Steam library folder at `{Path}` doesn't exist", path);
				continue;
			}
			AbsolutePath[] array = item.GetAbsolutePath().ToArray();
			_logger.LogInformation("Found `{Count}` app manifest files in library folder `{LibraryFolder}`", array.Length, path);
			AbsolutePath[] array2 = array;
			foreach (AbsolutePath absolutePath3 in array2)
			{
				_logger.LogDebug("Testing app manifest file `{Path}`", absolutePath3);
				BoosterX.Core.ValueModel<NameModel21> valueModel2 = AppStateHelper.ResolveValueModel(absolutePath3);
				if (valueModel2.Validate())
				{
					_logger.LogWarning("Failed to parse app manifest file `{Path}`: `{Errors}`", absolutePath3, valueModel2.Errors);
					continue;
				}
				PathModel5 pathModel = new PathModel5();
				pathModel.SetAbsolutePath(absolutePath);
				pathModel.SetNameModel21(valueModel2.Value);
				pathModel.SetPathModel12(item);
				PathModel5 pathModel2 = pathModel;
				yield return pathModel2;
			}
		}
	}
}
