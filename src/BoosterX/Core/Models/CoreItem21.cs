using System.Text.RegularExpressions;
using BoosterX.Modules.AppFeatures.Modules.Cs2;

namespace BoosterX.Core;

public sealed class CoreItem21
{
	private static Regex _regex = new Regex("^CSGO(-?[\\w]{5}){5}$");

	public static SingleManager4 MatchPattern(string value)
	{
		if (!_regex.IsMatch(value))
		{
			throw new Cs2Exception();
		}
		int[] int32Array = CoreItem24.ResolveInt32(value.Substring(4).Replace("-", string.Empty));
		return new SingleManager4(value, int32Array);
	}
}
