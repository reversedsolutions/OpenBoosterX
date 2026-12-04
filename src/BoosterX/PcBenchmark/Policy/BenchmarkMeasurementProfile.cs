namespace PcBenchmark.Policy;

public sealed class BenchmarkMeasurementProfile
{
	public string Kind { get; set; } = "candidate";


	public bool Enabled { get; set; } = true;


	public int[] DurationsMs { get; set; } = new int[9];


	public int MinimumFrameSamples { get; set; } = 100;


	public int MinimumLatencySamples { get; set; } = 1000;


	public string Validate()
	{
		if (Kind != "quick" && Kind != "candidate" && Kind != "extended")
		{
			return "Неизвестный профиль.";
		}
		if (DurationsMs != null && DurationsMs.Length == 9)
		{
			int num = 0;
			while (true)
			{
				if (num < 9)
				{
					if (DurationsMs[num] < num switch
					{
						6 => 500, 
						0 => 100, 
						_ => 1000, 
					} || DurationsMs[num] > 180000)
					{
						break;
					}
					num++;
					continue;
				}
				if (MinimumFrameSamples >= 100 && MinimumFrameSamples <= 100000 && MinimumLatencySamples >= 1000 && MinimumLatencySamples <= 100000)
				{
					if (Enabled && Kind != "quick" && (DurationsMs[7] < MinimumLatencySamples * 12L || DurationsMs[8] < MinimumLatencySamples * 12L))
					{
						return "Baseline и Loaded требуют не менее 12 мс на каждое обязательное измерение задержки.";
					}
					return null;
				}
				return "Недопустимое минимальное число измерений.";
			}
			return "Длительности вне допустимых границ (максимум 180 секунд на фазу).";
		}
		return "Требуются девять длительностей.";
	}
}
