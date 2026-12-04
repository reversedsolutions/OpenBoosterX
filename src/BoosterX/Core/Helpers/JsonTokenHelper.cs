using Newtonsoft.Json;

namespace BoosterX.Core;

internal static class JsonTokenHelper
{
	internal static bool IsValidJsonToken(JsonToken jsonToken)
	{
		if ((uint)(jsonToken - 13) <= 2u)
		{
			return true;
		}
		return false;
	}

	internal static bool IsValidJsonToken2(JsonToken jsonToken)
	{
		if ((uint)(jsonToken - 1) <= 2u)
		{
			return true;
		}
		return false;
	}

	internal static bool IsValidJsonToken3(JsonToken jsonToken)
	{
		if ((uint)(jsonToken - 7) > 5u && (uint)(jsonToken - 16) > 1u)
		{
			return false;
		}
		return true;
	}
}
