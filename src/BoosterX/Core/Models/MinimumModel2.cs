using System.Collections.Generic;
using System.Linq;

namespace BoosterX.Core;

internal sealed class MinimumModel2
{
	public long Minimum { get; set; }

	public long Maximum { get; set; }

	public long Step { get; set; }

	public IReadOnlyList<long> AllowedValues { get; set; }

	public bool IsDelta { get; set; }

	public uint? BaselineMhz { get; set; }

	internal bool ContainsItem(long value)
	{
		if (Step > 0L && value >= Minimum && value <= Maximum && (value - Minimum) % Step == 0L)
		{
			if (AllowedValues != null)
			{
				return AllowedValues.Contains(value);
			}
			return true;
		}
		return false;
	}

	internal string GetText()
	{
		string text = $"[{Minimum}..{Maximum}] step {Step}";
		string text2;
		if (!IsDelta)
		{
			text2 = string.Empty;
			goto IL_0078;
		}
		uint? baselineMhz = BaselineMhz;
		object obj;
		if (baselineMhz.HasValue)
		{
			obj = baselineMhz.GetValueOrDefault().ToString();
			if (obj != null)
			{
				goto IL_006d;
			}
		}
		obj = "-";
		goto IL_006d;
		IL_0078:
		return text + text2;
		IL_006d:
		text2 = " delta over " + (string)obj + " MHz";
		goto IL_0078;
	}
}
