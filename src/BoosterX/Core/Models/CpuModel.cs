using System;

namespace BoosterX.Core;

public sealed class CpuModel
{
	private static readonly Lazy<string> _lazy = new Lazy<string>(() => FormatText("BoosterX.Resources.Data.Json.BottleneckCpu.json"));

	private static readonly Lazy<string> _lazy2 = new Lazy<string>(() => FormatText("BoosterX.Resources.Data.Json.BottleneckGpu.json"));

	public static string Cpu => _lazy.Value;

	public static string Gpu => _lazy2.Value;

	private static string FormatText(string value)
	{
		string text = CoreItem45.FormatText(value);
		if (string.IsNullOrWhiteSpace(text))
		{
			throw new InvalidOperationException("Embedded bottleneck resource '" + value + "' was not found or is empty.");
		}
		return text;
	}
}
