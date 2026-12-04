using System;
using System.Collections.Generic;
using System.Linq;
using BoosterX.Modules.Common.Utils.GameFinder;

namespace BoosterX.Core;

internal sealed class AbsolutePathHandler2 : BoosterX.Core.IBoosterXService7<CustomAbsolutePathManager2>
{
	private readonly ICoreItem34Provider _coreItem34Provider;

	public AbsolutePathHandler2(ICoreItem34Provider coreItem34Provider)
	{
		_coreItem34Provider = coreItem34Provider;
	}

	public IEnumerable<BoosterX.Modules.Common.Utils.GameFinder.OneOf<CustomAbsolutePathManager2, ErrorMessage>> CreateOneOf()
	{
		AbsolutePath absolutePath2 = CreateAbsolutePath(_coreItem34Provider).FirstOrDefault(IsValidAbsolutePath);
		if (string.IsNullOrEmpty(absolutePath2.GetText()))
		{
			yield return new ErrorMessage("Unable to find any bottles installation.");
			yield break;
		}
		AbsolutePath absolutePath3 = absolutePath2.CreateAbsolutePathString("bottles");
		if (!absolutePath3.Validate())
		{
			yield return new ErrorMessage("Bottles directory " + absolutePath3.GetText3() + " does not exist");
			yield break;
		}
		foreach (AbsolutePath absolutePath in _coreItem34Provider.CreateAbsolutePath3(absolutePath3, "*", flag2: false))
		{
			yield return ResolveOneOf(_coreItem34Provider, absolutePath).ResolveTResult((Func<bool, BoosterX.Modules.Common.Utils.GameFinder.OneOf<CustomAbsolutePathManager2, ErrorMessage>>)delegate
			{
				CustomAbsolutePathManager2 customAbsolutePathManager = new CustomAbsolutePathManager2();
				customAbsolutePathManager.SetAbsolutePath(absolutePath);
				return customAbsolutePathManager;
			}, (Func<ErrorMessage, BoosterX.Modules.Common.Utils.GameFinder.OneOf<CustomAbsolutePathManager2, ErrorMessage>>)((ErrorMessage errorMessage14) => errorMessage14));
		}
	}

	IEnumerable<BoosterX.Modules.Common.Utils.GameFinder.OneOf<CustomAbsolutePathManager2, ErrorMessage>> BoosterX.Core.IBoosterXService7<CustomAbsolutePathManager2>.CreateOneOf()
	{

		return this.CreateOneOf();
	}

	internal static BoosterX.Modules.Common.Utils.GameFinder.OneOf<bool, ErrorMessage> ResolveOneOf(ICoreItem34Provider coreItem34Provider, AbsolutePath absolutePath)
	{
		BoosterX.Modules.Common.Utils.GameFinder.OneOf<bool, ErrorMessage> oneOf = AbsolutePathHandler.ResolveOneOf(coreItem34Provider, absolutePath);
		if (oneOf.IsValidOneOf2())
		{
			return oneOf.ResolveErrorMessage();
		}
		AbsolutePath absolutePath2 = absolutePath.CreateAbsolutePathString("bottle.yml");
		if (!coreItem34Provider.IsValidAbsolutePath2(absolutePath2))
		{
			return new ErrorMessage($"Bottles configuration file is missing at {absolutePath2}");
		}
		return true;
	}

	internal static IEnumerable<AbsolutePath> CreateAbsolutePath(ICoreItem34Provider coreItem34Provider)
	{
		yield return coreItem34Provider.ResolveAbsolutePath(ProgramFilesX86DirectoryMode.LocalApplicationDataDirectory).CreateAbsolutePathString("bottles");
		yield return coreItem34Provider.ResolveAbsolutePath(ProgramFilesX86DirectoryMode.HomeDirectory).CreateAbsolutePathString(".var/app/com.usebottles.bottles/data/bottles");
	}

	private bool IsValidAbsolutePath(AbsolutePath absolutePath)
	{
		return _coreItem34Provider.IsValidAbsolutePath(absolutePath);
	}
}
