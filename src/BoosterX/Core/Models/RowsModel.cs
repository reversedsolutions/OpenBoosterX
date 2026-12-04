using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using BoosterX.Modules.AppFeatures.Modules.AmdPboTuner;

namespace BoosterX.Core;

internal sealed class RowsModel
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	internal struct LocalClosure
	{
		public CountModelManager2 CountModelManager2;

		public Func<string, string> Factory;
	}

	private readonly bool _flag;

	private readonly string _text;

	private readonly double? _nullable;

	private readonly string _text2;

	public IReadOnlyList<NumberModel3> Rows { get; }

	public IReadOnlyList<NumberModel3> Details { get; }

	public string Core { get; }

	public string Total { get; }

	internal RowsModel(CountModelManager2 countModelManager2, CountModel countModel, CountModel countModel2, Func<string, string> selector)
	{
		LocalClosure localClosure = default(LocalClosure);
		localClosure.CountModelManager2 = countModelManager2;
		localClosure.Factory = selector;
		_flag = localClosure.CountModelManager2 != null;
		Rows = new BoosterX.Core.ArrayReadOnlyList<NumberModel3>(new NumberModel3[6]
		{
			ResolveNumberModel3("1", "PcBenchmarkLatencyWake", "signal_to_consumer_wake", "consumer_wake", flag4: true, ref localClosure),
			ResolveNumberModel3("2", "PcBenchmarkLatencyCpu", "cpu_processing", "cpu_end", flag4: true, ref localClosure),
			ResolveNumberModel3("3", "PcBenchmarkLatencyBeforeSubmit", "cpu_end_to_submit_start", "workload_submit_start", flag4: true, ref localClosure),
			ResolveNumberModel3("4", "PcBenchmarkLatencyToGpu", "submit_start_to_gpu_begin", "gpu_begin", flag4: true, ref localClosure),
			ResolveNumberModel3("5", "PcBenchmarkLatencyGpu", "gpu_execution", "gpu_complete", flag4: true, ref localClosure),
			ResolveNumberModel3("6", "PcBenchmarkLatencyToDisplay", "gpu_complete_to_screen_time", "screen_time", flag4: true, ref localClosure)
		});
		Details = new BoosterX.Core.ArrayReadOnlyList<NumberModel3>(new NumberModel3[5]
		{
			new NumberModel3(string.Empty, localClosure.Factory("PcBenchmarkLatencyTimer"), localClosure.Factory("PcBenchmarkLatencyTimerTooltip"), localClosure.CountModelManager2?.GetCountModel(), null, flag5: false, localClosure.Factory)
			{
				Key = "PcBenchmarkLatencyTimer"
			},
			ResolveNumberModel3(string.Empty, "PcBenchmarkLatencySubmit", "workload_submit_cpu_span", "workload_submit_end", flag4: false, ref localClosure),
			ResolveNumberModel3(string.Empty, "PcBenchmarkLatencyPresentStart", null, "presentation_start", flag4: false, ref localClosure),
			ResolveNumberModel3(string.Empty, "PcBenchmarkLatencyPresent", "presentation_cpu_span", "presentation_end", flag4: false, ref localClosure),
			ResolveNumberModel3(string.Empty, "PcBenchmarkLatencyPresentToDisplay", "presentation_start_to_screen_time", "screen_time", flag4: false, ref localClosure)
		});
		Core = PcBenchmarkWarningBatterySaverHelper.FormatText2(NumberModel3.ResolveDouble(countModel ?? ResolveCountModel("gpu_complete", ref localClosure)), localClosure.Factory);
		_text = "P95: " + PcBenchmarkWarningBatterySaverHelper.FormatText2(countModel?.GetNullable6(), localClosure.Factory) + "   P99: " + PcBenchmarkWarningBatterySaverHelper.FormatText2(countModel?.GetNullable7(), localClosure.Factory);
		_nullable = NumberModel3.ResolveDouble((localClosure.CountModelManager2 == null) ? countModel2 : ResolveCountModel("screen_time", ref localClosure));
		Total = PcBenchmarkWarningBatterySaverHelper.FormatText2(GetNullable(), localClosure.Factory);
		string text;
		if (!(localClosure.CountModelManager2?.GetText5() == "no_confirmed_screentime"))
		{
			CountModelManager2 countModelManager3 = localClosure.CountModelManager2;
			if (countModelManager3 != null)
			{
				text = countModelManager3.GetText5();
				if (text != null)
				{
					goto IL_02cd;
				}
			}
			text = string.Empty;
		}
		else
		{
			text = localClosure.Factory("PcBenchmarkLatencyNoScreenTime");
		}
		goto IL_02cd;
		IL_02cd:
		_text2 = text;
	}

	public bool GetFlag()
	{
		return _flag;
	}

	public bool Validate()
	{
		return !GetFlag();
	}

	public string GetText()
	{
		return _text;
	}

	internal double? GetNullable()
	{
		return _nullable;
	}

	public string GetText2()
	{
		return _text2;
	}

	internal static CountModel ResolveCountModel(string value, ref LocalClosure localClosure)
	{
		return localClosure.CountModelManager2?.GetReadOnlyList()?.FirstOrDefault((IdModel6 idModel64) => idModel64.Id == value)?.GetCountModel();
	}

	internal static CountModel ResolveCountModelString(string value, ref LocalClosure localClosure)
	{
		return localClosure.CountModelManager2?.GetReadOnlyList2()?.FirstOrDefault((IdModel7 idModel72) => idModel72.Id == value)?.GetCountModel();
	}

	internal static NumberModel3 ResolveNumberModel3(string value, string text, string text2, string text3, bool flag4, ref LocalClosure localClosure)
	{
		return new NumberModel3(value, localClosure.Factory(text), localClosure.Factory(text + "Tooltip"), ResolveCountModelString(text2, ref localClosure), ResolveCountModel(text3, ref localClosure), flag4, localClosure.Factory)
		{
			Key = text
		};
	}
}
