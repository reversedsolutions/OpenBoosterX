namespace BoosterX.Core;

internal sealed class TransitionModel
{
	public int Transition { get; set; } = 500;


	public int Warmup { get; set; } = 15000;


	public int Cpu { get; set; } = 20000;


	public int Gpu { get; set; } = 30000;


	public int Combined { get; set; } = 30000;


	public int Calibration { get; set; } = 10000;


	public int LatencyWarmup { get; set; } = 2000;


	public int LatencyBaseline { get; set; } = 20000;


	public int LatencyLoaded { get; set; } = 20000;


	internal TransitionModel GetTransitionModel()
	{
		return (TransitionModel)MemberwiseClone();
	}
}
