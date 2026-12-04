using System.Linq;
using BoosterX.Internal.Json;

namespace PcBenchmark.Policy;

public sealed class BenchmarkScorePolicy
{
	[JsonProperty(NullValueHandling = (NullValueHandling)1)]
	public BenchmarkCpuGpuPolicy CpuGpu { get; set; }

	public double Scale { get; set; } = 10000.0;


	public double[] GroupWeights { get; set; } = new double[3] { 0.7, 0.2, 0.1 };


	public double[] PerformanceWeights { get; set; } = new double[5] { 3.0, 1.0, 1.0, 1.0, 3.0 };


	public double[] LatencyWeights { get; set; } = new double[6] { 0.2, 0.12, 0.08, 0.3, 0.18, 0.12 };


	public double[] ConsistencyWeights { get; set; } = new double[5] { 1.0, 1.0, 1.0, 0.0, 0.0 };


	public double[] PerformanceReferences { get; set; } = new double[5] { 4000.0, 740.0, 360.0, 7600.0, 665.0 };


	public double[] LatencyReferences { get; set; } = new double[6] { 2.5, 4.0, 6.0, 9.0, 12.0, 16.0 };


	public double[] ConsistencyReferences { get; set; } = new double[5] { 1.2, 1.15, 1.2, 2.4, 1.7777777777777777 };


	public string Validate()
	{
		if (CpuGpu != null && CpuGpu.Validate() != null)
		{
			return CpuGpu.Validate();
		}
		if (Finite(Scale) && !(Scale < 1.0) && Scale <= 1000000.0)
		{
			if (Weights(GroupWeights, 3) && Weights(PerformanceWeights, 5) && Weights(LatencyWeights, 6) && Weights(ConsistencyWeights, 5))
			{
				if (References(PerformanceReferences, 5) && References(LatencyReferences, 6) && References(ConsistencyReferences, 5))
				{
					return null;
				}
				return "Эталонные значения должны быть от 0.000001 до 1000000000.";
			}
			return "Веса должны быть конечными числами 0–1000; сумма каждой группы должна быть больше нуля.";
		}
		return "Масштаб баллов должен быть от 1 до 1000000.";
	}

	internal static bool Weights(double[] values, int count)
	{
		if (values != null && values.Length == count && values.All((double value3) => Finite(value3) && value3 >= 0.0 && value3 <= 1000.0))
		{
			return values.Sum() > 0.0;
		}
		return false;
	}

	private static bool References(double[] values, int count)
	{
		if (values != null && values.Length == count)
		{
			return values.All((double value4) => Finite(value4) && value4 >= 1E-06 && value4 <= 1000000000.0);
		}
		return false;
	}

	internal static bool Finite(double value2)
	{
		if (!double.IsNaN(value2))
		{
			return !double.IsInfinity(value2);
		}
		return false;
	}
}
