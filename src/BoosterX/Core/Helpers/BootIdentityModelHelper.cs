using System.Collections.Generic;
using System.Linq;

namespace BoosterX.Core;

internal static class BootIdentityModelHelper
{
	internal static bool IsValidBootIdentityModel2(BootIdentityModel2 bootIdentityModel2, IReadOnlyDictionary<string, int> map)
	{
		BootIdentityModel2 bootIdentityModel3 = bootIdentityModel2;
		if (bootIdentityModel3 != null && bootIdentityModel3.Validate() && !bootIdentityModel2.PendingTransaction && (map == null || map.Count != 0) && map != null)
		{
			Dictionary<string, int> dictionary = ((map == null) ? new Dictionary<string, int>() : map.ToDictionary((KeyValuePair<string, int> keyValuePair3) => keyValuePair3.Key, (KeyValuePair<string, int> keyValuePair4) => keyValuePair4.Value));
			if (dictionary.All((KeyValuePair<string, int> keyValuePair6) => bootIdentityModel2.ValidateString(keyValuePair6.Key, keyValuePair6.Value)))
			{
				return !bootIdentityModel2.ResolveString(dictionary).Any();
			}
			return false;
		}
		return false;
	}

	internal static bool IsValidBootIdentityModel22(BootIdentityModel2 bootIdentityModel2, NormalizedCoreIndexModel normalizedCoreIndexModel, int count2)
	{
		return bootIdentityModel2?.ValidateString(BootIdentityModel2.FormatTextInt32(normalizedCoreIndexModel?.CcdIndex, normalizedCoreIndexModel?.CoreIndexWithinCcd), count2) ?? false;
	}
}
