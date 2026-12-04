using System.Collections.Generic;

namespace BoosterX.Core;

internal sealed class CoreItem17
{
	public static Dictionary<string, int> Cache = new Dictionary<string, int>
	{
		{ "wsearch", 5 },
		{ "sysmain", 5 },
		{ "DPS", 5 },
		{ "cbdhsvc", 5 },
		{ "storsvc", 5 },
		{ "winhttpautoproxy", 3 },
		{ "BFE", 1 },
		{ "mpssvc", 1 },
		{ "fontcache", 1 }
	};

	public static Dictionary<string, int> Cache2 = new Dictionary<string, int>
	{
		{ "wsearch", 5 },
		{ "sysmain", 5 },
		{ "DPS", 5 },
		{ "cbdhsvc", 3 },
		{ "storsvc", 2 },
		{ "winhttpautoproxy", 1 },
		{ "fontcache", 1 }
	};
}
