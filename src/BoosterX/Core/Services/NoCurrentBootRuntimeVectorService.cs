using System;
using System.Collections.Generic;
using BoosterX.Modules.AppFeatures.Modules.AmdPboTuner;
using BoosterX.UI;

namespace BoosterX.Core;

internal sealed class NoCurrentBootRuntimeVectorService
{
	private readonly AmdCoSessionService _amdCoSessionService;

	private readonly string _name;

	internal NoCurrentBootRuntimeVectorService(AmdCoSessionService amdCoSessionService, string text)
	{
		_amdCoSessionService = amdCoSessionService ?? throw new ArgumentNullException("service");
		_name = text ?? throw new ArgumentNullException("cpuKey");
	}

	internal BootIdentityModel2 GetBootIdentityModel2()
	{
		SessionIdModel sessionIdModel = _amdCoSessionService.ResolveSessionIdModel(_name);
		if (sessionIdModel == null)
		{
			return new BootIdentityModel2
			{
				CpuKey = _name,
				Source = BoosterX.UI.UnavailableMode.Unavailable,
				Reason = "NoCurrentBootRuntimeVector"
			};
		}
		return new BootIdentityModel2
		{
			BootIdentity = sessionIdModel.BootIdentity,
			CpuKey = sessionIdModel.CpuKey,
			PendingTransaction = sessionIdModel.PendingTransactionId.HasValue,
			Values = new Dictionary<string, int>(sessionIdModel.AcceptedValues ?? new Dictionary<string, int>()),
			Source = BoosterX.UI.UnavailableMode.RuntimeSessionStore
		};
	}
}
