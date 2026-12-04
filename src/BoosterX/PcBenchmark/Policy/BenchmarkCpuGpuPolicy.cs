namespace PcBenchmark.Policy;

public sealed class BenchmarkCpuGpuPolicy
{
	public double[] CpuWeights { get; set; } = new double[2] { 0.6, 0.4 };


	public double[] GpuWeights { get; set; } = new double[3] { 0.45, 0.45, 0.1 };


	public double CpuP99ReferenceMs { get; set; } = 0.3;


	public string Validate()
	{
		if (BenchmarkScorePolicy.Weights(CpuWeights, 2) && BenchmarkScorePolicy.Weights(GpuWeights, 3) && BenchmarkScorePolicy.Finite(CpuP99ReferenceMs) && !(CpuP99ReferenceMs < 1E-06) && !(CpuP99ReferenceMs > 1000000000.0))
		{
			return null;
		}
		return "Некорректные веса CPU/GPU или эталон CPU p99.";
	}
}
