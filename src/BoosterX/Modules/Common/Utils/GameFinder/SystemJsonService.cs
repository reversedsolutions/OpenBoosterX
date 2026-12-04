using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.Json;
using BoosterX.Core;
using GFinder.RegistryUtils;

namespace BoosterX.Modules.Common.Utils.GameFinder;

internal sealed class SystemJsonService : BoosterX.Core.EqualityComparerHandler<DisplayNameModel14, ValueRecord5>
{
	private readonly IBoosterXService _boosterXService;

	private readonly ICoreItem34Provider _coreItem34Provider;

	public override IEqualityComparer<ValueRecord5> Items => StringComparisonEntry4.StringComparisonEntry42;

	public SystemJsonService(IBoosterXService boosterXService, ICoreItem34Provider coreItem34Provider)
	{
		_boosterXService = boosterXService;
		_coreItem34Provider = coreItem34Provider;
	}

	[SpecialName]
	public override Func<DisplayNameModel14, ValueRecord5> CreateDisplayNameModel14()
	{
		return (DisplayNameModel14 displayNameMod13) => displayNameMod13.GetValueRecord5();
	}

	public override IEnumerable<BoosterX.Modules.Common.Utils.GameFinder.OneOf<DisplayNameModel14, ErrorMessage>> GetOneOf()
	{
		AbsolutePath absolutePath = GetAbsolutePath();
		if (!_coreItem34Provider.IsValidAbsolutePath(absolutePath))
		{
			yield return new ErrorMessage("The manifest directory " + absolutePath.GetText3() + " does not exist!");
			yield break;
		}
		AbsolutePath[] array = _coreItem34Provider.CreateAbsolutePath2(absolutePath, "*.item", flag2: false).ToArray();
		if (array.Length == 0)
		{
			yield return new ErrorMessage("The manifest directory " + absolutePath.GetText3() + " does not contain any .item files");
			yield break;
		}
		List<BoosterX.Modules.Common.Utils.GameFinder.OneOf<CatalogItemIdModel, ErrorMessage>> source = array.Select(ResolveOneOf).ToList();
		IEnumerable<DisplayNameModel14> enumerable = source.Where((BoosterX.Modules.Common.Utils.GameFinder.OneOf<CatalogItemIdModel, ErrorMessage> oneOf14) => oneOf14.ResolveTResult((CatalogItemIdModel catalogItemIdM15) => true, (ErrorMessage errorMessage16) => false)).Select((BoosterX.Modules.Common.Utils.GameFinder.OneOf<CatalogItemIdModel, ErrorMessage> oneOf17) => oneOf17.Compute()).GroupBy((CatalogItemIdModel catalogItemIdM18) => catalogItemIdM18.MainGameCatalogItemId, StringComparer.OrdinalIgnoreCase)
			.Select(ResolveDisplayNameModel14);
		foreach (DisplayNameModel14 item in enumerable)
		{
			yield return item;
		}
		foreach (BoosterX.Modules.Common.Utils.GameFinder.OneOf<CatalogItemIdModel, ErrorMessage> item2 in source.Where((BoosterX.Modules.Common.Utils.GameFinder.OneOf<CatalogItemIdModel, ErrorMessage> oneOf20) => oneOf20.ResolveTResult((CatalogItemIdModel catalogItemIdM21) => false, (ErrorMessage errorMessage22) => true)))
		{
			yield return item2.Compute2();
		}
	}

	private BoosterX.Modules.Common.Utils.GameFinder.OneOf<CatalogItemIdModel, ErrorMessage> ResolveOneOf(AbsolutePath absolutePath)
	{
		using Stream utf8Json = _coreItem34Provider.ResolveStream(absolutePath);
		try
		{
			CatalogItemIdModel catalogItemIdModel = JsonSerializer.Deserialize<CatalogItemIdModel>(utf8Json, new JsonSerializerOptions
			{
				PropertyNameCaseInsensitive = true,
				AllowTrailingCommas = true
			});
			if ((object)catalogItemIdModel == null)
			{
				return new ErrorMessage("Unable to deserialize file " + absolutePath.GetText3());
			}
			if (catalogItemIdModel.CatalogItemId == null)
			{
				return new ErrorMessage("Manifest " + absolutePath.GetText3() + " does not have a value \"CatalogItemId\"");
			}
			if (catalogItemIdModel.DisplayName == null)
			{
				return new ErrorMessage("Manifest " + absolutePath.GetText3() + " does not have a value \"DisplayName\"");
			}
			if (string.IsNullOrEmpty(catalogItemIdModel.InstallLocation))
			{
				return new ErrorMessage("Manifest " + absolutePath.GetText3() + " does not have a value \"InstallLocation\"");
			}
			return catalogItemIdModel;
		}
		catch (Exception exception)
		{
			return new ErrorMessage(exception, "Unable to deserialize file " + absolutePath.GetText3());
		}
	}

	private AbsolutePath GetAbsolutePath()
	{
		if (!TryGetValue(out var absolutePath))
		{
			return ResolveAbsolutePath(_coreItem34Provider);
		}
		return absolutePath;
	}

	internal static AbsolutePath ResolveAbsolutePath(ICoreItem34Provider coreItem34Provider)
	{
		return coreItem34Provider.ResolveAbsolutePath(ProgramFilesX86DirectoryMode.CommonApplicationDataDirectory).CreateAbsolutePathString("Epic/EpicGamesLauncher/Data/Manifests");
	}

	private bool TryGetValue(out AbsolutePath absolutePath)
	{
		absolutePath = default(AbsolutePath);
		try
		{
			using IRegistry3 registry = _boosterXService.ResolveIRegistry3(RegistryHive.CurrentUser, Registry64Mode.Default).ResolveIRegistry3("Software\\Epic Games\\EOS");
			if (registry != null && registry.TryGetValue2("ModSdkMetadataDir", out var text))
			{
				absolutePath = _coreItem34Provider.CreateAbsolutePath(text);
				return true;
			}
			return false;
		}
		catch (Exception)
		{
			return false;
		}
	}

	private DisplayNameModel14 ResolveDisplayNameModel14(IGrouping<string, CatalogItemIdModel> grouping)
	{
		return new DisplayNameModel14(ValueRecord5.Create(grouping.Key), grouping.First().DisplayName, _coreItem34Provider.CreateAbsolutePath(grouping.First().InstallLocation), grouping.Select((CatalogItemIdModel catalogItemIdM19) => catalogItemIdM19.ManifestHash).ToArray());
	}
}
