using System;
using System.Collections.Generic;
using System.Linq;
using BoosterX.Modules.AppFeatures.Modules.AmdPboTuner;
using BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.Protocol;

namespace BoosterX.Core;

internal static class ReadOnlyTelemetryHelper
{
	internal static ScopeModelManager ResolveScopeModelManager(BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.ScopeModel scopeModel, VersionModel9 versionModel9, SessionIdModel sessionIdModel, VersionModel17 versionModel17, SingleManager5 singleManager5, DateTime? timestamp)
	{
		ScopeModelManager scopeModelManager = new ScopeModelManager();
		scopeModelManager.SetScopeModel(scopeModel ?? BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.ScopeModel.GetInstance());
		scopeModelManager.SetBoosterXCurrentBootJournalService(ResolveBoosterXCurrentBootJournalService(versionModel9, sessionIdModel));
		scopeModelManager.SetSourceModel3(ResolveSourceModel3(versionModel17));
		scopeModelManager.SetSingleManager2((singleManager5 == null) ? null : SingleManager2.Create(singleManager5, "ReadOnlyTelemetry", timestamp));
		return scopeModelManager;
	}

	internal static BoosterXCurrentBootJournalService ResolveBoosterXCurrentBootJournalService(VersionModel9 versionModel9, SessionIdModel sessionIdModel)
	{
		if (versionModel9 == null && sessionIdModel == null)
		{
			return null;
		}
		bool flag = TransportAmbiguousService.IsValidVersionModel9(versionModel9) || (sessionIdModel?.PendingTransactionId.HasValue ?? false);
		BoosterXCurrentBootJournalService boosterXCurrentBootJournalService = new BoosterXCurrentBootJournalService();
		object obj;
		if (versionModel9 != null)
		{
			obj = versionModel9.BootIdentity;
			if (obj != null)
			{
				goto IL_004a;
			}
		}
		obj = sessionIdModel?.BootIdentity;
		goto IL_004a;
		IL_004a:
		boosterXCurrentBootJournalService.SetText((string)obj);
		object obj2;
		if (versionModel9 != null)
		{
			obj2 = versionModel9.CpuKey;
			if (obj2 != null)
			{
				goto IL_006c;
			}
		}
		obj2 = sessionIdModel?.CpuKey;
		goto IL_006c;
		IL_006c:
		boosterXCurrentBootJournalService.SetTextString((string)obj2);
		boosterXCurrentBootJournalService.SetDateTime(versionModel9?.LastAppliedUtc ?? sessionIdModel?.LastAppliedUtc);
		boosterXCurrentBootJournalService.SetReasonKind3(TransportAmbiguousService.ResolveReasonKind3(versionModel9, sessionIdModel));
		boosterXCurrentBootJournalService.SetFlag(flag);
		boosterXCurrentBootJournalService.SetFlagBoolean(flag || (versionModel9?.ResumeRequired ?? false));
		boosterXCurrentBootJournalService.SetReadOnlyDictionary(ResolveReadOnlyDictionary(versionModel9));
		boosterXCurrentBootJournalService.SetReadOnlyDictionary2(ResolveReadOnlyDictionaryVersionModel9(versionModel9));
		boosterXCurrentBootJournalService.SetReadOnlyDictionary3(ResolveReadOnlyDictionarySessionIdModel(sessionIdModel));
		return boosterXCurrentBootJournalService;
	}

	private static IReadOnlyDictionary<AmdPboControl, ScopeModel> ResolveReadOnlyDictionary(VersionModel9 versionModel9)
	{
		Dictionary<AmdPboControl, ScopeModel> dictionary = new Dictionary<AmdPboControl, ScopeModel>();
		if (versionModel9?.LastAcceptedValues == null)
		{
			return dictionary;
		}
		foreach (KeyValuePair<AmdPboControl, int> lastAcceptedValue in versionModel9.LastAcceptedValues)
		{
			dictionary[lastAcceptedValue.Key] = ScopeModel.CreateInt32(lastAcceptedValue.Value, "BoosterXCurrentBootJournal", versionModel9.BootIdentity, versionModel9.LastAppliedUtc, "TransportAndSmuAcceptedEffectNotVerified");
		}
		return dictionary;
	}

	private static IReadOnlyDictionary<AmdPboControl, ScopeModel> ResolveReadOnlyDictionaryVersionModel9(VersionModel9 versionModel9)
	{
		Dictionary<AmdPboControl, ScopeModel> dictionary = new Dictionary<AmdPboControl, ScopeModel>();
		if (versionModel9?.PendingValues == null)
		{
			return dictionary;
		}
		foreach (KeyValuePair<AmdPboControl, int> pendingValue in versionModel9.PendingValues)
		{
			dictionary[pendingValue.Key] = ScopeModel.CreateInt32(pendingValue.Value, "BoosterXPendingIntent", versionModel9.BootIdentity, null, "NotApplied");
		}
		return dictionary;
	}

	private static IReadOnlyDictionary<string, ScopeModel> ResolveReadOnlyDictionarySessionIdModel(SessionIdModel sessionIdModel)
	{
		Dictionary<string, ScopeModel> dictionary = new Dictionary<string, ScopeModel>();
		if (sessionIdModel?.AcceptedValues == null)
		{
			return dictionary;
		}
		foreach (KeyValuePair<string, int> acceptedValue in sessionIdModel.AcceptedValues)
		{
			dictionary[acceptedValue.Key] = ScopeModel.CreateInt32(acceptedValue.Value, "BoosterXCurrentBootJournal", sessionIdModel.BootIdentity, sessionIdModel.LastAppliedUtc, "TransportAndSmuAcceptedEffectNotVerified");
		}
		return dictionary;
	}

	private static SourceModel3 ResolveSourceModel3(VersionModel17 versionModel17)
	{
		if (versionModel17 == null)
		{
			return null;
		}
		SourceModel3 sourceModel = new SourceModel3();
		sourceModel.Name = versionModel17.Name;
		sourceModel.Source = versionModel17.Source.ToString();
		sourceModel.SetReadOnlyDictionary((versionModel17.Controls == null) ? new Dictionary<AmdPboControl, int>() : versionModel17.Controls.ToDictionary((KeyValuePair<AmdPboControl, int> keyValuePair3) => keyValuePair3.Key, (KeyValuePair<AmdPboControl, int> keyValuePair4) => keyValuePair4.Value));
		sourceModel.SetReadOnlyDictionary2((versionModel17.CurveOptimizer == null) ? new Dictionary<string, int>() : versionModel17.CurveOptimizer.ToDictionary((KeyValuePair<string, int> keyValuePair5) => keyValuePair5.Key, (KeyValuePair<string, int> keyValuePair6) => keyValuePair6.Value));
		sourceModel.SetFlag(versionModel17.ApplyAtStartupOptIn);
		sourceModel.SetFlagBoolean(versionModel17.SyntheticEvidence);
		return sourceModel;
	}
}
