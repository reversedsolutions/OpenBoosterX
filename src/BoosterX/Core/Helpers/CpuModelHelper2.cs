using System;
using System.Linq;
using PcBenchmark.Policy;

namespace BoosterX.Core;

public static class CpuModelHelper2
{
	public static CpuModel2 ResolveCpuModel2(BenchmarkScorePolicy benchmarkScorePolicy, double[] doubleArray, double[] doubleArray2, double[] doubleArray3, string text4)
	{
		if (benchmarkScorePolicy != null && benchmarkScorePolicy.Validate() == null && IsValidDouble(doubleArray, 5) && IsValidDouble(doubleArray2, 6) && IsValidDouble(doubleArray3, 6))
		{
			if ((text4 != "weighted-geometric-v1" && text4 != "cpu-gpu-latency-v1") || text4 == "cpu-gpu-latency-v1" != (benchmarkScorePolicy.CpuGpu != null))
			{
				throw new ArgumentException("Unsupported scoring algorithm or parameters.");
			}
			int num = 0;
			CpuModel2 cpuModel2;
			while (true)
			{
				if (num < 6)
				{
					if (!(doubleArray2[num] > doubleArray2[num + 1]) && doubleArray2[num + 1] <= doubleArray2[num + 2])
					{
						num += 3;
						continue;
					}
					throw new ArgumentException("Invalid percentile order.");
				}
				int num2 = 0;
				while (true)
				{
					if (num2 < 6)
					{
						if (doubleArray3[num2] <= doubleArray3[num2 + 1])
						{
							num2 += 2;
							continue;
						}
						throw new ArgumentException("Invalid percentile order.");
					}
					double[] doubleArray4 = new double[5]
					{
						doubleArray3[1] / doubleArray3[0],
						doubleArray3[3] / doubleArray3[2],
						doubleArray3[5] / doubleArray3[4],
						doubleArray2[2] / doubleArray2[0],
						doubleArray2[5] / doubleArray2[3]
					};
					double num3 = CalculateValue(doubleArray, benchmarkScorePolicy.PerformanceReferences, benchmarkScorePolicy.PerformanceWeights, flag3: false);
					double num4 = CalculateValue(doubleArray2, benchmarkScorePolicy.LatencyReferences, benchmarkScorePolicy.LatencyWeights, flag3: true);
					double num5 = CalculateValue(doubleArray4, benchmarkScorePolicy.ConsistencyReferences, benchmarkScorePolicy.ConsistencyWeights, flag3: true);
					double num6 = CalculateValue(new double[3] { num3, num4, num5 }, new double[3] { 1.0, 1.0, 1.0 }, benchmarkScorePolicy.GroupWeights, flag3: false);
					CpuModel2 cpuModel = new CpuModel2();
					cpuModel.SetAmount(benchmarkScorePolicy.Scale * num3);
					cpuModel.SetAmountDouble(benchmarkScorePolicy.Scale * num4);
					cpuModel.SetAmount2(benchmarkScorePolicy.Scale * num5);
					cpuModel.SetAmount3(benchmarkScorePolicy.Scale * num6);
					cpuModel2 = cpuModel;
					if (benchmarkScorePolicy.CpuGpu != null)
					{
						double num7 = CalculateValue(new double[2]
						{
							doubleArray[0] / benchmarkScorePolicy.PerformanceReferences[0],
							benchmarkScorePolicy.CpuGpu.CpuP99ReferenceMs / doubleArray3[1]
						}, new double[2] { 1.0, 1.0 }, benchmarkScorePolicy.CpuGpu.CpuWeights, flag3: false);
						double num8 = CalculateValue(new double[3]
						{
							doubleArray[1],
							doubleArray[2],
							doubleArray[3]
						}, new double[3]
						{
							benchmarkScorePolicy.PerformanceReferences[1],
							benchmarkScorePolicy.PerformanceReferences[2],
							benchmarkScorePolicy.PerformanceReferences[3]
						}, benchmarkScorePolicy.CpuGpu.GpuWeights, flag3: false);
						cpuModel2.Cpu = benchmarkScorePolicy.Scale * num7;
						cpuModel2.Gpu = benchmarkScorePolicy.Scale * num8;
						cpuModel2.SetAmount3(benchmarkScorePolicy.Scale * CalculateValue(new double[3] { num7, num8, num4 }, new double[3] { 1.0, 1.0, 1.0 }, benchmarkScorePolicy.GroupWeights, flag3: false));
						if (!IsValidDouble(new double[2]
						{
							cpuModel2.Cpu.Value,
							cpuModel2.Gpu.Value
						}, 2))
						{
							throw new ArgumentException("Score overflow.");
						}
					}
					if (IsValidDouble(new double[4]
					{
						cpuModel2.GetAmount(),
						cpuModel2.GetAmount2(),
						cpuModel2.GetAmount3(),
						cpuModel2.GetAmount4()
					}, 4))
					{
						break;
					}
					throw new ArgumentException("Score overflow.");
				}
				break;
			}
			return cpuModel2;
		}
		throw new ArgumentException("Invalid score policy or measurements.");
	}

	private static bool IsValidDouble(double[] doubleArray, int count)
	{
		if (doubleArray != null && doubleArray.Length == count)
		{
			return doubleArray.All((double value3) => BenchmarkScorePolicy.Finite(value3) && value3 > 0.0);
		}
		return false;
	}

	private static double CalculateValue(double[] doubleArray, double[] doubleArray2, double[] doubleArray3, bool flag3)
	{
		double num = 0.0;
		for (int i = 0; i < doubleArray3.Length; i++)
		{
			if (doubleArray3[i] > 0.0)
			{
				num += doubleArray3[i] * (flag3 ? (Math.Log(doubleArray2[i]) - Math.Log(doubleArray[i])) : (Math.Log(doubleArray[i]) - Math.Log(doubleArray2[i])));
			}
		}
		return Math.Exp(num / doubleArray3.Sum());
	}
}
