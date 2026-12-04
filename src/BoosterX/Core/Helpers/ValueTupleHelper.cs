using System.Collections.Generic;
using BoosterX.Modules.Common.Utils.GameFinder;

namespace BoosterX.Core;

internal static class ValueTupleHelper
{
	public static (IEnumerable<(AbsolutePath, AbsolutePath)>, IEnumerable<(ProgramFilesX86DirectoryMode, AbsolutePath)>) ResolveValueTuple(ICoreItem34Provider coreItem34Provider, AbsolutePath absolutePath, AbsolutePath absolutePath2)
	{
		List<(AbsolutePath, AbsolutePath)> item = new List<(AbsolutePath, AbsolutePath)> { (coreItem34Provider.ResolveAbsolutePath(ProgramFilesX86DirectoryMode.HomeDirectory), absolutePath2) };
		List<(ProgramFilesX86DirectoryMode, AbsolutePath)> item2 = new List<(ProgramFilesX86DirectoryMode, AbsolutePath)> { (ProgramFilesX86DirectoryMode.HomeDirectory, absolutePath2) };
		return (item, item2);
	}
}
