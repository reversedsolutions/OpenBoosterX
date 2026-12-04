using System;
using System.Collections.Generic;

namespace BoosterX.Core;

internal sealed class MetricsModel
{
	private BeforeKind3 _beforeKind3;

	public IReadOnlyList<BeforeModel2> Metrics { get; set; } = Array.Empty<BeforeModel2>();


	public BeforeKind3 GetBeforeKind3()
	{
		return _beforeKind3;
	}

	public void SetBeforeKind3(BeforeKind3 beforeKind3)
	{
		_beforeKind3 = beforeKind3;
	}

	internal static MetricsModel Create(SummaryModel summaryModel, SummaryModel summaryModel2)
	{
		if (summaryModel == null)
		{
			throw new ArgumentNullException("before");
		}
		if (summaryModel2 == null)
		{
			throw new ArgumentNullException("after");
		}
		BeforeKind3 beforeKind = ResolveBeforeKind3(summaryModel, summaryModel2);
		if (beforeKind != 0)
		{
			MetricsModel metricsModel = new MetricsModel();
			metricsModel.SetBeforeKind3(beforeKind);
			return metricsModel;
		}
		MetricsModel metricsModel2 = new MetricsModel();
		metricsModel2.SetBeforeKind3(beforeKind);
		metricsModel2.Metrics = new BoosterX.Core.ArrayReadOnlyList<BeforeModel2>(new BeforeModel2[11]
		{
			ResolveBeforeModel2("pc_score", summaryModel.Score?.GetNullable2(), summaryModel2.Score?.GetNullable2(), flag3: true),
			ResolveBeforeModel2("performance_score", summaryModel.Score?.GetNullable3(), summaryModel2.Score?.GetNullable3(), flag3: true),
			ResolveBeforeModel2("core_latency_score", summaryModel.Score?.GetNullable4(), summaryModel2.Score?.GetNullable4(), flag3: true),
			ResolveBeforeModel2("consistency_score", summaryModel.Score?.GetNullable5(), summaryModel2.Score?.GetNullable5(), flag3: true),
			ResolveBeforeModel2("cpu_throughput_fps", summaryModel.Cpu?.GetNullable(), summaryModel2.Cpu?.GetNullable(), flag3: true),
			ResolveBeforeModel2("gpu_geometry_fps", summaryModel.Gpu?.GetCountModelManager3()?.GetNullable(), summaryModel2.Gpu?.GetCountModelManager3()?.GetNullable(), flag3: true),
			ResolveBeforeModel2("gpu_shader_fps", summaryModel.Gpu?.GetCountModelManager32()?.GetNullable(), summaryModel2.Gpu?.GetCountModelManager32()?.GetNullable(), flag3: true),
			ResolveBeforeModel2("gpu_compute_fps", summaryModel.Gpu?.GetCountModelManager33()?.GetNullable(), summaryModel2.Gpu?.GetCountModelManager33()?.GetNullable(), flag3: true),
			ResolveBeforeModel2("gaming_throughput_fps", summaryModel.GetCountModelManager3()?.GetNullable(), summaryModel2.GetCountModelManager3()?.GetNullable(), flag3: true),
			ResolveBeforeModel2("baseline_core_latency_ms", summaryModel.GetScoreModel()?.GetCountModel()?.GetNullable4(), summaryModel2.GetScoreModel()?.GetCountModel()?.GetNullable4(), flag3: false),
			ResolveBeforeModel2("loaded_core_latency_ms", summaryModel.GetScoreModel()?.GetCountModel2()?.GetNullable4(), summaryModel2.GetScoreModel()?.GetCountModel2()?.GetNullable4(), flag3: false)
		});
		return metricsModel2;
	}

	private static BeforeKind3 ResolveBeforeKind3(SummaryModel summaryModel, SummaryModel summaryModel2)
	{
		BeforeKind3 beforeKind = TransitionModelManagerHelper.ResolveBeforeKind3(summaryModel.GetTransitionModelManager(), summaryModel2.GetTransitionModelManager());
		if (beforeKind != 0)
		{
			return beforeKind;
		}
		OperatingSystemModel operatingSystemModel = summaryModel.GetOperatingSystemModel();
		OperatingSystemModel operatingSystemModel2 = summaryModel2.GetOperatingSystemModel();
		if (operatingSystemModel != null && operatingSystemModel2 != null)
		{
			SchemaVersionDto3 runtimeEnvironment = operatingSystemModel.RuntimeEnvironment;
			if (runtimeEnvironment == null || !runtimeEnvironment.IsEnabled)
			{
				SchemaVersionDto3 runtimeEnvironment2 = operatingSystemModel2.RuntimeEnvironment;
				if ((runtimeEnvironment2 == null || !runtimeEnvironment2.IsEnabled) && Matches(operatingSystemModel.CpuModel, operatingSystemModel2.CpuModel) && operatingSystemModel.LogicalProcessors == operatingSystemModel2.LogicalProcessors && operatingSystemModel.PhysicalCores == operatingSystemModel2.PhysicalCores && Matches(operatingSystemModel.GpuAdapterName, operatingSystemModel2.GpuAdapterName) && operatingSystemModel.GpuVendorId == operatingSystemModel2.GpuVendorId && operatingSystemModel.GpuDeviceId == operatingSystemModel2.GpuDeviceId && Matches2(operatingSystemModel.VramBytes, operatingSystemModel2.VramBytes) && Matches2(operatingSystemModel.RamBytes, operatingSystemModel2.RamBytes))
				{
					return (BeforeKind3)0;
				}
			}
		}
		return (BeforeKind3)4;
	}

	internal static BeforeModel2 ResolveBeforeModel2(string value, double? amount, double? amount2, bool flag3)
	{
		if (amount.HasValue && amount2.HasValue)
		{
			double num = amount2.Value - amount.Value;
			double? @double = ((amount.Value == 0.0) ? null : new double?(num / Math.Abs(amount.Value) * 100.0));
			BeforeKind beforeKind = ((num == 0.0) ? ((BeforeKind)3) : ((num > 0.0 == flag3) ? ((BeforeKind)1) : ((BeforeKind)2)));
			BeforeModel2 beforeModel = new BeforeModel2();
			beforeModel.SetText(value);
			beforeModel.Before = amount;
			beforeModel.After = amount2;
			beforeModel.SetDouble(num);
			beforeModel.SetDouble2(@double);
			beforeModel.SetBeforeKind(beforeKind);
			return beforeModel;
		}
		BeforeModel2 beforeModel2 = new BeforeModel2();
		beforeModel2.SetText(value);
		beforeModel2.Before = amount;
		beforeModel2.After = amount2;
		beforeModel2.SetBeforeKind((BeforeKind)0);
		return beforeModel2;
	}

	private static bool Matches(string value, string text)
	{
		return string.Equals(value, text, StringComparison.OrdinalIgnoreCase);
	}

	private static bool Matches2<T>(T? item, T? item2) where T : struct
	{
		if (item.HasValue && item2.HasValue)
		{
			return EqualityComparer<T>.Default.Equals(item.Value, item2.Value);
		}
		return true;
	}
}
