using BoosterX.Internal.Json;

namespace BoosterX.Core;

public static class ResultsDtoExtensions
{
	public static string FormatText(this ResultsDto resultsDto)
	{
		return JsonConvert.FormatText16(resultsDto, CoreUtility25.ErrorModel3);
	}
}
