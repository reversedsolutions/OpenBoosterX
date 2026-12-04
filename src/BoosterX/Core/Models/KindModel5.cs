using System;
using System.Collections.Generic;
using System.Globalization;
using BoosterX.Modules.PcBenchmark.Domain;

namespace BoosterX.Core;

internal sealed class KindModel5
{
	private string _text;

	private string _text2;

	private string _text3 = "all";

	private TransitionModel _transitionModel = new TransitionModel();

	public PcBenchmarkExecutionProfileKind Kind { get; set; }

	public string GetText()
	{
		return _text;
	}

	public void SetText(string value)
	{
		_text = value;
	}

	public string GetText2()
	{
		return _text2;
	}

	public void SetTextString(string value)
	{
		_text2 = value;
	}

	public string GetText3()
	{
		return _text3;
	}

	public void SetText2(string value)
	{
		_text3 = value;
	}

	public TransitionModel GetTransitionModel()
	{
		return _transitionModel;
	}

	public void SetTransitionModel(TransitionModel transitionModel)
	{
		_transitionModel = transitionModel;
	}

	public bool Validate()
	{
		return Kind == PcBenchmarkExecutionProfileKind.Candidate;
	}

	internal IReadOnlyList<string> GetString()
	{
		string item = Kind.ToString().ToLowerInvariant();
		List<string> list = new List<string> { "--profile", item };
		if (Kind != PcBenchmarkExecutionProfileKind.Custom)
		{
			return list;
		}
		RunAction();
		list.AddRange(new BoosterX.Core.ArrayReadOnlyList<string>(new string[20]
		{
			"--only",
			GetText3(),
			"--transition-ms",
			GetTransitionModel().Transition.ToString(CultureInfo.InvariantCulture),
			"--warmup-ms",
			GetTransitionModel().Warmup.ToString(CultureInfo.InvariantCulture),
			"--cpu-ms",
			GetTransitionModel().Cpu.ToString(CultureInfo.InvariantCulture),
			"--gpu-ms",
			GetTransitionModel().Gpu.ToString(CultureInfo.InvariantCulture),
			"--combined-ms",
			GetTransitionModel().Combined.ToString(CultureInfo.InvariantCulture),
			"--calibration-ms",
			GetTransitionModel().Calibration.ToString(CultureInfo.InvariantCulture),
			"--latency-warmup-ms",
			GetTransitionModel().LatencyWarmup.ToString(CultureInfo.InvariantCulture),
			"--latency-baseline-ms",
			GetTransitionModel().LatencyBaseline.ToString(CultureInfo.InvariantCulture),
			"--latency-loaded-ms",
			GetTransitionModel().LatencyLoaded.ToString(CultureInfo.InvariantCulture)
		}));
		return list;
	}

	internal void RunAction()
	{
		if (Kind == PcBenchmarkExecutionProfileKind.Custom)
		{
			bool flag;
			switch (GetText3())
			{
			default:
				flag = false;
				break;
			case "cpu":
			case "gpu":
			case "combined":
			case "all":
				flag = true;
				break;
			}
			if (!flag)
			{
				throw new ArgumentException("Custom profile test selection must be cpu, gpu, combined, or all.");
			}
			RunActionInt32(GetTransitionModel()?.Transition ?? 0, 100, "Transition");
			RunActionInt32(GetTransitionModel().Warmup, 1000, "Warmup");
			RunActionInt32(GetTransitionModel().Cpu, 1000, "Cpu");
			RunActionInt32(GetTransitionModel().Gpu, 1000, "Gpu");
			RunActionInt32(GetTransitionModel().Combined, 1000, "Combined");
			RunActionInt32(GetTransitionModel().Calibration, 1000, "Calibration");
			RunActionInt32(GetTransitionModel().LatencyWarmup, 500, "LatencyWarmup");
			RunActionInt32(GetTransitionModel().LatencyBaseline, 1000, "LatencyBaseline");
			RunActionInt32(GetTransitionModel().LatencyLoaded, 1000, "LatencyLoaded");
		}
	}

	private static void RunActionInt32(int value, int count, string text2)
	{
		if (value < count || value > 180000)
		{
			throw new ArgumentOutOfRangeException(text2, value, $"Value must be between {count} and 180000 ms.");
		}
	}
}
