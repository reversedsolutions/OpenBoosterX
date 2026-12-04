using System.IO;
using BoosterX.Modules.Common.Utils.GameFinder;

namespace BoosterX.Core;

internal static class AbsolutePathExtensions
{
	public static AbsolutePath CreateAbsolutePath(this AbsolutePath absolutePath, string text)
	{
		return new AbsolutePath(Path.Combine(absolutePath.GetText(), text), absolutePath.GetCoreItem34Provider());
	}
}
