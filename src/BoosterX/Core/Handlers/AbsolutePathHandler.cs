using System;
using System.Collections.Generic;
using System.Globalization;
using BoosterX.Modules.Common.Utils.GameFinder;

namespace BoosterX.Core;

internal sealed class AbsolutePathHandler : BoosterX.Core.IBoosterXService7<CustomAbsolutePathManager22>
{
	private readonly ICoreItem34Provider _coreItem34Provider;

	public AbsolutePathHandler(ICoreItem34Provider coreItem34Provider)
	{
		_coreItem34Provider = coreItem34Provider;
	}

	public IEnumerable<BoosterX.Modules.Common.Utils.GameFinder.OneOf<CustomAbsolutePathManager22, ErrorMessage>> CreateOneOf()
	{
		foreach (AbsolutePath absolutePath in CreateAbsolutePath(_coreItem34Provider))
		{
			if (_coreItem34Provider.IsValidAbsolutePath(absolutePath))
			{
				yield return ResolveOneOf(_coreItem34Provider, absolutePath).ResolveTResult((Func<bool, BoosterX.Modules.Common.Utils.GameFinder.OneOf<CustomAbsolutePathManager22, ErrorMessage>>)delegate
				{
					CustomAbsolutePathManager22 customAbsolutePathManager = new CustomAbsolutePathManager22();
					customAbsolutePathManager.SetAbsolutePath(absolutePath);
					return customAbsolutePathManager;
				}, (Func<ErrorMessage, BoosterX.Modules.Common.Utils.GameFinder.OneOf<CustomAbsolutePathManager22, ErrorMessage>>)((ErrorMessage errorMessage22) => errorMessage22));
			}
		}
	}

	IEnumerable<BoosterX.Modules.Common.Utils.GameFinder.OneOf<CustomAbsolutePathManager22, ErrorMessage>> BoosterX.Core.IBoosterXService7<CustomAbsolutePathManager22>.CreateOneOf()
	{

		return this.CreateOneOf();
	}

	internal static BoosterX.Modules.Common.Utils.GameFinder.OneOf<bool, ErrorMessage> ResolveOneOf(ICoreItem34Provider coreItem34Provider, AbsolutePath absolutePath)
	{
		AbsolutePath absolutePath2 = absolutePath.CreateAbsolutePathString("drive_c");
		if (!coreItem34Provider.IsValidAbsolutePath(absolutePath2))
		{
			return new ErrorMessage($"Virtual C: drive does not exist at {absolutePath2}");
		}
		AbsolutePath absolutePath3 = absolutePath.CreateAbsolutePathString("system.reg");
		if (!coreItem34Provider.IsValidAbsolutePath2(absolutePath3))
		{
			return new ErrorMessage($"System registry file does not exist at {absolutePath3}");
		}
		AbsolutePath absolutePath4 = absolutePath.CreateAbsolutePathString("user.reg");
		if (!coreItem34Provider.IsValidAbsolutePath2(absolutePath4))
		{
			return new ErrorMessage($"User registry file does not exist at {absolutePath4}");
		}
		return true;
	}

	internal static IEnumerable<AbsolutePath> CreateAbsolutePath(ICoreItem34Provider coreItem34Provider)
	{
		yield return coreItem34Provider.ResolveAbsolutePath(ProgramFilesX86DirectoryMode.HomeDirectory).CreateAbsolutePathString(".wine");
		string environmentVariable = Environment.GetEnvironmentVariable("WINEPREFIX");
		if (environmentVariable != null)
		{
			yield return coreItem34Provider.CreateAbsolutePath(environmentVariable);
		}
		foreach (string item in GetString())
		{
			yield return coreItem34Provider.CreateAbsolutePath(item);
		}
	}

	internal static IEnumerable<string> GetString()
	{
		for (int i = 0; i < 10; i++)
		{
			string environmentVariable = Environment.GetEnvironmentVariable("WINEPREFIX" + i.ToString(CultureInfo.InvariantCulture));
			if (environmentVariable == null)
			{
				break;
			}
			yield return environmentVariable;
		}
	}
}
