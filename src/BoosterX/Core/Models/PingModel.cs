namespace BoosterX.Core;

public sealed class PingModel
{
	public double Ping { get; set; }

	public long SendTime { get; set; }

	public long ReceiveTime { get; set; }

	public bool Success { get; set; }
}
