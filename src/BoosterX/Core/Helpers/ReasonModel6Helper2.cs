using System.Collections.Generic;
using BoosterX.Internal.Json;

namespace BoosterX.Core;

internal static class ReasonModel6Helper2
{
	internal static BoosterX.Core.ReasonModel6<SessionIdModel> CreateReasonModel6(string value)
	{
		return ReasonModel6Helper.ResolveReasonModel6(value, 1, ResolveSessionIdModel, "co-runtime-session");
	}

	private static SessionIdModel ResolveSessionIdModel(JObject jObject)
	{
		SessionIdModel sessionIdModel = jObject.Compute3<SessionIdModel>() ?? new SessionIdModel();
		return new SessionIdModel
		{
			Version = 1,
			BootIdentity = sessionIdModel.BootIdentity,
			CpuKey = sessionIdModel.CpuKey,
			PendingTransactionId = sessionIdModel.PendingTransactionId,
			AcceptedValues = (sessionIdModel.AcceptedValues ?? new Dictionary<string, int>()),
			LastAppliedUtc = sessionIdModel.LastAppliedUtc
		};
	}
}
