using System;
using System.Linq;

namespace PcBenchmark.Policy;

public sealed class BenchmarkPolicyDocument
{
	public const string LegacyAlgorithm = "weighted-geometric-v1";

	public const string CpuGpuAlgorithm = "cpu-gpu-latency-v1";

	public string Format { get; set; } = "pcbx-policy-v1";


	public long Revision { get; set; }

	public string Algorithm { get; set; } = "weighted-geometric-v1";


	public BenchmarkScorePolicy Score { get; set; } = new BenchmarkScorePolicy();


	public BenchmarkMeasurementProfile[] Profiles { get; set; } = DefaultProfiles();


	public string Validate()
	{
		object obj;
		if (!(Format != "pcbx-policy-v1") && (!(Algorithm != "weighted-geometric-v1") || !(Algorithm != "cpu-gpu-latency-v1")) && Revision >= 0L && Revision <= 9007199254740991L)
		{
			if (Score != null && Score.Validate() == null)
			{
				if (Algorithm == "cpu-gpu-latency-v1" != (Score.CpuGpu != null))
				{
					return "Параметры CPU/GPU не соответствуют алгоритму.";
				}
				if (Profiles != null && Profiles.Length == 3 && !Profiles.Any((BenchmarkMeasurementProfile input3) => input3 == null) && Profiles.Select((BenchmarkMeasurementProfile input4) => input4.Kind).OrderBy((string value5) => value5, StringComparer.Ordinal).SequenceEqual(new string[3] { "candidate", "extended", "quick" }))
				{
					BenchmarkMeasurementProfile[] profiles = Profiles;
					int num = 0;
					string text;
					while (true)
					{
						if (num < profiles.Length)
						{
							text = profiles[num].Validate();
							if (text != null)
							{
								break;
							}
							num++;
							continue;
						}
						return null;
					}
					return text;
				}
				return "Требуются профили Quick, Candidate, Extended.";
			}
			BenchmarkScorePolicy score = Score;
			if (score != null)
			{
				obj = score.Validate();
				if (obj != null)
				{
					goto IL_01af;
				}
			}
			obj = "Нет формулы.";
			goto IL_01af;
		}
		return "Неподдерживаемая версия методики.";
		IL_01af:
		return (string)obj;
	}

	public static BenchmarkPolicyDocument CpuFocused()
	{
		BenchmarkPolicyDocument benchmarkPolicyDocument = new BenchmarkPolicyDocument();
		benchmarkPolicyDocument.Algorithm = "cpu-gpu-latency-v1";
		benchmarkPolicyDocument.Score = new BenchmarkScorePolicy
		{
			GroupWeights = new double[3] { 0.6, 0.2, 0.2 },
			LatencyWeights = new double[6] { 0.1, 0.06, 0.04, 0.4, 0.24, 0.16 },
			CpuGpu = new BenchmarkCpuGpuPolicy()
		};
		return benchmarkPolicyDocument;
	}

	public static BenchmarkMeasurementProfile[] DefaultProfiles()
	{
		return new BenchmarkMeasurementProfile[3]
		{
			new BenchmarkMeasurementProfile
			{
				Kind = "quick",
				DurationsMs = new int[9] { 250, 7500, 10000, 15000, 15000, 5000, 1000, 2500, 10000 }
			},
			new BenchmarkMeasurementProfile
			{
				Kind = "candidate",
				DurationsMs = new int[9] { 500, 15000, 20000, 30000, 30000, 10000, 2000, 20000, 20000 }
			},
			new BenchmarkMeasurementProfile
			{
				Kind = "extended",
				DurationsMs = new int[9] { 1000, 30000, 40000, 60000, 60000, 20000, 4000, 40000, 40000 }
			}
		};
	}
}
