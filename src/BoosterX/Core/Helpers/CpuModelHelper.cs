using System;
using System.IO;
using System.Linq;
using BoosterX.Modules.PcBenchmark;
using PcBenchmark.Policy;

namespace BoosterX.Core;

internal static class CpuModelHelper
{
	internal readonly struct Entry
	{
		private readonly double _amount;

		private readonly double _amount2;

		internal Entry(double value, double amount)
		{
			_amount = value;
			_amount2 = amount;
		}

		internal double GetAmount()
		{
			return _amount;
		}

		internal double GetAmount2()
		{
			return _amount2;
		}
	}

	internal static CpuModel4 ResolveCpuModel4(CpuThroughputFpsDto cpuThroughputFpsDto, BenchmarkScorePolicy benchmarkScorePolicy, string text2)
	{
		if (cpuThroughputFpsDto != null && benchmarkScorePolicy != null)
		{
			try
			{
				CpuModel2 cpuModel = CpuModelHelper2.ResolveCpuModel2(benchmarkScorePolicy, new double[5]
				{
					CalculateValueDouble(cpuThroughputFpsDto.CpuThroughputFps),
					CalculateValueDouble(cpuThroughputFpsDto.GpuGeometryThroughputFps),
					CalculateValueDouble(cpuThroughputFpsDto.GpuShaderThroughputFps),
					CalculateValueDouble(cpuThroughputFpsDto.GpuComputeThroughputFps),
					CalculateValueDouble(cpuThroughputFpsDto.CombinedThroughputFps)
				}, new double[6]
				{
					CalculateValueDouble(cpuThroughputFpsDto.CoreBaselineP50Ms),
					CalculateValueDouble(cpuThroughputFpsDto.CoreBaselineP95Ms),
					CalculateValueDouble(cpuThroughputFpsDto.CoreBaselineP99Ms),
					CalculateValueDouble(cpuThroughputFpsDto.CoreLoadedP50Ms),
					CalculateValueDouble(cpuThroughputFpsDto.CoreLoadedP95Ms),
					CalculateValueDouble(cpuThroughputFpsDto.CoreLoadedP99Ms)
				}, new double[6]
				{
					CalculateValueDouble(cpuThroughputFpsDto.CpuFrameP50Ms),
					CalculateValueDouble(cpuThroughputFpsDto.CpuFrameP99Ms),
					CalculateValueDouble(cpuThroughputFpsDto.GpuShaderFrameP50Ms),
					CalculateValueDouble(cpuThroughputFpsDto.GpuShaderFrameP99Ms),
					CalculateValueDouble(cpuThroughputFpsDto.CombinedFrameP50Ms),
					CalculateValueDouble(cpuThroughputFpsDto.CombinedFrameP99Ms)
				}, text2);
				CpuModel4 cpuModel2 = new CpuModel4();
				cpuModel2.SetFlag(enabled: true);
				cpuModel2.Cpu = cpuModel.Cpu;
				cpuModel2.Gpu = cpuModel.Gpu;
				cpuModel2.SetAmount(cpuModel.GetAmount());
				cpuModel2.SetAmountDouble(cpuModel.GetAmount2());
				cpuModel2.SetAmount2(cpuModel.GetAmount3());
				cpuModel2.SetAmount3(cpuModel.GetAmount4());
				return cpuModel2;
			}
			catch (ArgumentException ex)
			{
				return CreateCpuModel4(ex.Message);
			}
		}
		return CreateCpuModel4("Signed policy or canonical inputs missing.");
	}

	internal static CpuModel4 ResolveCpuModel4CpuThroughputFpsDto(CpuThroughputFpsDto cpuThroughputFpsDto, CpuFpsModel cpuFpsModel, string text2)
	{
		bool flag;
		if (!(flag = cpuThroughputFpsDto == null || cpuFpsModel == null))
		{
			bool flag2 = ((text2 == "score-model-1.2-candidate-1" || text2 == "score-model-2.0-candidate-1") ? true : false);
			flag = !flag2;
		}
		if (flag)
		{
			return CreateCpuModel4("canonical inputs or reference profile are missing");
		}
		if (!string.Equals(cpuFpsModel.GetText(), "3F420C2AD6831B441690340EF3BC90C9133AA2B31BE2E015FAB6A05F81661184", StringComparison.OrdinalIgnoreCase))
		{
			return CreateCpuModel4("reference profile fingerprint mismatch");
		}
		try
		{
			ApplyDouble(cpuThroughputFpsDto.CoreBaselineP50Ms, cpuThroughputFpsDto.CoreBaselineP95Ms, cpuThroughputFpsDto.CoreBaselineP99Ms);
			ApplyDouble(cpuThroughputFpsDto.CoreLoadedP50Ms, cpuThroughputFpsDto.CoreLoadedP95Ms, cpuThroughputFpsDto.CoreLoadedP99Ms);
			ApplyDouble(cpuThroughputFpsDto.CpuFrameP50Ms, cpuThroughputFpsDto.CpuFrameP99Ms, cpuThroughputFpsDto.CpuFrameP99Ms);
			ApplyDouble(cpuThroughputFpsDto.GpuShaderFrameP50Ms, cpuThroughputFpsDto.GpuShaderFrameP99Ms, cpuThroughputFpsDto.GpuShaderFrameP99Ms);
			ApplyDouble(cpuThroughputFpsDto.CombinedFrameP50Ms, cpuThroughputFpsDto.CombinedFrameP99Ms, cpuThroughputFpsDto.CombinedFrameP99Ms);
			double num = CreateDouble4(new double[3]
			{
				CreateDouble2(CreateDouble(cpuThroughputFpsDto.GpuGeometryThroughputFps, "gpu_geometry_throughput_fps"), cpuFpsModel.GetAmount2()),
				CreateDouble2(CreateDouble(cpuThroughputFpsDto.GpuShaderThroughputFps, "gpu_shader_throughput_fps"), cpuFpsModel.GetAmount3()),
				CreateDouble2(CreateDouble(cpuThroughputFpsDto.GpuComputeThroughputFps, "gpu_compute_throughput_fps"), cpuFpsModel.GetAmount4())
			});
			double num2 = 10000.0 * CreateDouble4(new double[3]
			{
				CreateDouble2(CreateDouble(cpuThroughputFpsDto.CpuThroughputFps, "cpu_throughput_fps"), cpuFpsModel.CpuFps),
				num,
				CreateDouble2(CreateDouble(cpuThroughputFpsDto.CombinedThroughputFps, "combined_throughput_fps"), cpuFpsModel.GetAmount5())
			});
			double value = CalculateValueEntry(new Entry[3]
			{
				new Entry(CreateDouble3(CreateDouble(cpuThroughputFpsDto.CoreBaselineP50Ms, "core_baseline_p50_ms"), cpuFpsModel.GetAmount6()), 0.5),
				new Entry(CreateDouble3(CreateDouble(cpuThroughputFpsDto.CoreBaselineP95Ms, "core_baseline_p95_ms"), cpuFpsModel.GetAmount7()), 0.3),
				new Entry(CreateDouble3(CreateDouble(cpuThroughputFpsDto.CoreBaselineP99Ms, "core_baseline_p99_ms"), cpuFpsModel.GetAmount8()), 0.2)
			});
			double value2 = CalculateValueEntry(new Entry[3]
			{
				new Entry(CreateDouble3(CreateDouble(cpuThroughputFpsDto.CoreLoadedP50Ms, "core_loaded_p50_ms"), cpuFpsModel.GetAmount9()), 0.5),
				new Entry(CreateDouble3(CreateDouble(cpuThroughputFpsDto.CoreLoadedP95Ms, "core_loaded_p95_ms"), cpuFpsModel.GetAmount10()), 0.3),
				new Entry(CreateDouble3(CreateDouble(cpuThroughputFpsDto.CoreLoadedP99Ms, "core_loaded_p99_ms"), cpuFpsModel.GetAmount11()), 0.2)
			});
			double num3 = 10000.0 * CalculateValueEntry(new Entry[2]
			{
				new Entry(value, 0.4),
				new Entry(value2, 0.6)
			});
			double num4 = CreateDouble4(new double[3]
			{
				CreateDouble3(CalculateValue(cpuThroughputFpsDto.CpuFrameP50Ms, cpuThroughputFpsDto.CpuFrameP99Ms, "cpu_frame"), cpuFpsModel.GetAmount12()),
				CreateDouble3(CalculateValue(cpuThroughputFpsDto.GpuShaderFrameP50Ms, cpuThroughputFpsDto.GpuShaderFrameP99Ms, "gpu_shader_frame"), cpuFpsModel.GetAmount13()),
				CreateDouble3(CalculateValue(cpuThroughputFpsDto.CombinedFrameP50Ms, cpuThroughputFpsDto.CombinedFrameP99Ms, "combined_frame"), cpuFpsModel.GetAmount14())
			});
			bool flag3 = text2 == "score-model-2.0-candidate-1";
			double num5 = 10000.0 * (flag3 ? num4 : CalculateValueEntry(new Entry[3]
			{
				new Entry(num4, 3.0),
				new Entry(CreateDouble3(CalculateValue(cpuThroughputFpsDto.CoreBaselineP50Ms, cpuThroughputFpsDto.CoreBaselineP99Ms, "core_baseline"), cpuFpsModel.GetAmount15()), 1.0),
				new Entry(CreateDouble3(CalculateValue(cpuThroughputFpsDto.CoreLoadedP50Ms, cpuThroughputFpsDto.CoreLoadedP99Ms, "core_loaded"), cpuFpsModel.GetAmount16()), 1.0)
			}));
			double amount = 10000.0 * CalculateValueEntry(new Entry[3]
			{
				new Entry(num2 / 10000.0, flag3 ? 0.7 : 0.5),
				new Entry(num3 / 10000.0, flag3 ? 0.2 : 0.3),
				new Entry(num5 / 10000.0, flag3 ? 0.1 : 0.2)
			});
			CpuModel4 cpuModel = new CpuModel4();
			cpuModel.SetFlag(enabled: true);
			cpuModel.SetAmount(num2);
			cpuModel.SetAmountDouble(num3);
			cpuModel.SetAmount2(num5);
			cpuModel.SetAmount3(amount);
			return cpuModel;
		}
		catch (InvalidDataException ex)
		{
			return CreateCpuModel4(ex.Message);
		}
	}

	internal static bool IsValidDouble(double value, double amount)
	{
		if (IsValidDouble2(value) && IsValidDouble2(amount))
		{
			double num = Math.Max(1E-06, Math.Abs(amount) * 1E-09);
			return Math.Abs(value - amount) <= num;
		}
		return false;
	}

	private static CpuModel4 CreateCpuModel4(string value)
	{
		CpuModel4 cpuModel = new CpuModel4();
		cpuModel.SetText(value);
		return cpuModel;
	}

	private static void ApplyDouble(double? value, double? amount, double? amount2)
	{
		if (CreateDouble(value, "p50") > CreateDouble(amount, "p95") || CreateDouble(amount, "p95") > CreateDouble(amount2, "p99"))
		{
			throw new InvalidDataException("Invalid percentile order.");
		}
	}

	internal static CpuModel3 ResolveCpuModel3(PolicyRevisionDto2 policyRevisionDto2, CpuModel3 cpuModel3)
	{
		Int64Handler3 int64Handler = BoosterX.Modules.PcBenchmark.PcBenchmarkService.GetInstance().GetInt64Handler3();
		if (cpuModel3 != null && cpuModel3.GetFlag() && (int64Handler != null || !(cpuModel3.GetText() != "score-model-1.2-candidate-1")))
		{
			CpuModel4 cpuModel4 = ((int64Handler == null) ? ResolveCpuModel4CpuThroughputFpsDto(CpuThroughputFpsDtoHelper.ResolveCpuThroughputFpsDto(policyRevisionDto2), CpuFpsModelHelper.ResolveCpuFpsModel(cpuModel3.GetText2()), "score-model-2.0-candidate-1") : ResolveCpuModel4(CpuThroughputFpsDtoHelper.ResolveCpuThroughputFpsDto(policyRevisionDto2), int64Handler.GetBenchmarkPolicyDocument().Score, int64Handler.GetBenchmarkPolicyDocument().Algorithm));
			CpuModel3 cpuModel5 = new CpuModel3();
			cpuModel5.SetText((int64Handler == null) ? "score-model-2.0-candidate-1" : "score-model-configurable-v1");
			cpuModel5.SetNumber(int64Handler?.GetNumber() ?? 0L);
			cpuModel5.SetTextString(cpuModel3.GetText2());
			cpuModel5.Kind = cpuModel3.Kind;
			cpuModel5.SetFlag(cpuModel4.GetFlag());
			cpuModel5.SetBoolean(cpuModel3.GetNullable());
			cpuModel5.SetText2(cpuModel4.GetText());
			cpuModel5.SetPcBenchmarkResult(cpuModel3.GetReadOnlyList());
			cpuModel5.Cpu = (cpuModel4.GetFlag() ? cpuModel4.Cpu : null);
			cpuModel5.Gpu = (cpuModel4.GetFlag() ? cpuModel4.Gpu : null);
			cpuModel5.SetDouble(cpuModel4.GetFlag() ? new double?(cpuModel4.GetAmount4()) : null);
			cpuModel5.SetDouble2(cpuModel4.GetFlag() ? new double?(cpuModel4.GetAmount()) : null);
			cpuModel5.SetDouble3(cpuModel4.GetFlag() ? new double?(cpuModel4.GetAmount2()) : null);
			cpuModel5.SetDouble4(cpuModel4.GetFlag() ? new double?(cpuModel4.GetAmount3()) : null);
			return cpuModel5;
		}
		return cpuModel3;
	}

	private static double CalculateValue(double? value, double? amount, string text2)
	{
		return CreateDouble(amount, text2 + "_p99_ms") / CreateDouble(value, text2 + "_p50_ms");
	}

	private static double CreateDouble(double? value, string text)
	{
		if (!value.HasValue || !IsValidDouble2(value.Value))
		{
			throw new InvalidDataException(text + " is missing, non-positive, NaN, or infinite.");
		}
		return value.Value;
	}

	private static double CreateDouble2(double value, double amount)
	{
		return value / CreateDouble(amount, "reference");
	}

	private static double CreateDouble3(double value, double amount)
	{
		return CreateDouble(amount, "reference") / value;
	}

	private static double CreateDouble4(double[] doubleArray)
	{
		return CalculateValueEntry(doubleArray.Select((double value3) => new Entry(value3, 1.0)).ToArray());
	}

	private static double CalculateValueEntry(Entry[] entryArray)
	{
		double num = 0.0;
		double num2 = 0.0;
		for (int i = 0; i < entryArray.Length; i++)
		{
			Entry entry = entryArray[i];
			if (IsValidDouble2(entry.GetAmount()) && IsValidDouble2(entry.GetAmount2()))
			{
				num += entry.GetAmount2() * Math.Log(entry.GetAmount());
				num2 += entry.GetAmount2();
				continue;
			}
			throw new InvalidDataException("score input is missing or non-positive");
		}
		return Math.Exp(num / num2);
	}

	private static bool IsValidDouble2(double value)
	{
		if (value > 0.0 && !double.IsNaN(value))
		{
			return !double.IsInfinity(value);
		}
		return false;
	}

	internal static double CalculateValueDouble(double? value)
	{
		return value.GetValueOrDefault(double.NaN);
	}
}
