using System;
using System.Globalization;
using BoosterX.UI;

namespace BoosterX.Core;

internal sealed class ScopeModel3
{
	private readonly string _text;

	public string Scope { get; }

	public string Position { get; }

	public string Total { get; }

	public string Percentile { get; }

	internal ScopeModel3(ScopeDto scopeDto, Func<string, string> selector)
	{
		Scope = scopeDto.Scope switch
		{
			GlobalMode.SameCpu => selector("PcBenchmarkSameCpu"), 
			GlobalMode.SameGpu => selector("PcBenchmarkSameGpu"), 
			GlobalMode.SameCpuAndGpu => selector("PcBenchmarkSameCpuGpu"), 
			GlobalMode.Similar => selector("PcBenchmarkSimilarPc"), 
			GlobalMode.GlobalCpu => selector("PcBenchmarkGlobalCpu"), 
			GlobalMode.GlobalGpu => selector("PcBenchmarkGlobalGpu"), 
			_ => selector("PcBenchmarkGlobal"), 
		};
		_text = scopeDto.Rank.ToString(CultureInfo.CurrentCulture);
		Total = scopeDto.TotalEligible.ToString(CultureInfo.CurrentCulture);
		Position = string.Format(CultureInfo.CurrentCulture, selector("PcBenchmarkRankPositionFormat"), GetText(), Total);
		Percentile = scopeDto.Percentile.ToString("0.0", CultureInfo.CurrentCulture) + "%";
	}

	public string GetText()
	{
		return _text;
	}
}
