using System.Collections.Generic;
using System.IO;
using BoosterX.Modules.Common.Utils.GameFinder;

namespace BoosterX.Core;

internal interface ICoreItem34Provider
{
	CoreItem34 GetCoreItem34();

	AbsolutePath ResolveAbsolutePath(ProgramFilesX86DirectoryMode input);

	AbsolutePath CreateAbsolutePath(string value);

	bool IsValidAbsolutePath(AbsolutePath absolutePath);

	bool IsValidAbsolutePath2(AbsolutePath absolutePath);

	IEnumerable<AbsolutePath> CreateAbsolutePath2(AbsolutePath absolutePath, string text, bool flag2);

	IEnumerable<AbsolutePath> CreateAbsolutePath3(AbsolutePath absolutePath, string text, bool flag2);

	IEnumerable<AbsolutePath> GetAbsolutePath();

	Stream ResolveStream(AbsolutePath absolutePath);

	ICoreItem34Provider GetICoreItem34Provider(IEnumerable<(AbsolutePath, AbsolutePath)> items, IEnumerable<(ProgramFilesX86DirectoryMode, AbsolutePath)> items2, bool flag2);
}
