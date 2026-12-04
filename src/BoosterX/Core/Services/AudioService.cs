using System;
using System.Diagnostics;
using PIManagerX.Audio;

namespace BoosterX.Core;

internal sealed class AudioService : NameModel16
{
	private bool? _nullable;

	internal bool? GetNullable()
	{
		return _nullable;
	}

	private void SetNullable(bool? enabled)
	{
		_nullable = enabled;
	}

	protected override void DeletePath(object value)
	{
		if (!(value is AudioEndpointChangeSet audioEndpointChangeSet) || audioEndpointChangeSet.IsEmpty)
		{
			return;
		}
		SetNullable(null);
		try
		{
			Stopwatch stopwatch = Stopwatch.StartNew();
			AppLogger.Info("[Audio][TempDiag][Tweak] Apply started; endpoint_id=" + (audioEndpointChangeSet.EndpointId ?? "<none>") + ".");
			RunAction2("AudioApplyingEndpoint");
			AudioOperationResult result = AudioService3.GetInstance().ResolveAudioOperationResultAsync(audioEndpointChangeSet).GetAwaiter()
				.GetResult();
			if (!result.Succeeded)
			{
				AppLogger.Warn("[Audio][TempDiag][Tweak] Apply failed validation; endpoint_id=" + (audioEndpointChangeSet.EndpointId ?? "<none>") + "; " + $"errors={result.Errors.Count}; elapsed_ms={stopwatch.ElapsedMilliseconds}.");
				throw new InvalidOperationException(string.Join(Environment.NewLine, result.Errors));
			}
			SetNullable(true);
			AppLogger.Info("[Audio][TempDiag][Tweak] Apply finished; endpoint_id=" + (audioEndpointChangeSet.EndpointId ?? "<none>") + "; " + $"elapsed_ms={stopwatch.ElapsedMilliseconds}.");
		}
		catch
		{
			SetNullable(false);
			RunAction2("AudioApplyFailed");
			throw;
		}
	}
}
