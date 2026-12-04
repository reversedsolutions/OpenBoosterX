namespace BoosterX.Core;

internal sealed class SuccessModel2
{
	public bool Success { get; set; }

	public int? ExitCode { get; set; }

	public string RawOutput { get; set; } = string.Empty;


	public string Reason { get; set; } = string.Empty;


	public bool? ProcessStarted { get; set; }

	public bool ProcessCompleted { get; set; }

	public bool TimedOut { get; set; }

	public bool Cancelled { get; set; }

	public string ProviderId { get; set; } = string.Empty;


	public string StandardOutput { get; set; } = string.Empty;


	public string StandardError { get; set; } = string.Empty;

}
