namespace BoosterX.Core;

internal static class CoreUtility34
{
	internal static readonly string[] _entries = new string[7] { "interactive_benchmark", "automated_validation", "official_hud", "execution_profiles", "self_check", "preflight", "bundle_verification" };

	internal static readonly string[] _entries2 = new string[7] { "d3d12", "hardware_adapter", "attached_output", "timestamp_queries", "gpu_validation_infrastructure", "present_data_embedded", "can_start_official" };

	internal static bool Validate(string value, string text)
	{
		if (value == "0.5.2" && text == "score-model-1.2-candidate-1")
		{
			return true;
		}
		if (value == "0.6.0")
		{
			return text == "score-model-2.0-candidate-1";
		}
		return false;
	}
}
