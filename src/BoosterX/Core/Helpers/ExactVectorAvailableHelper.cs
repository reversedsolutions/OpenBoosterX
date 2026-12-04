namespace BoosterX.Core;

internal static class ExactVectorAvailableHelper
{
	internal static ReasonModel9 ResolveReasonModel9(ReasonKind3 reasonKind3, bool flag)
	{
		if (reasonKind3 != (ReasonKind3)2)
		{
			ReasonModel9 reasonModel = new ReasonModel9();
			reasonModel.SetFlag(enabled: false);
			reasonModel.SetReasonKind3(reasonKind3);
			reasonModel.SetFlagBoolean(flag);
			reasonModel.SetFlag2(enabled: true);
			reasonModel.Reason = "PreviousExactVectorUnknownNoGuessedWrites";
			return reasonModel;
		}
		ReasonModel9 reasonModel2 = new ReasonModel9();
		reasonModel2.SetFlag(enabled: true);
		reasonModel2.SetReasonKind3(reasonKind3);
		reasonModel2.SetFlagBoolean(flag);
		reasonModel2.SetFlag2(flag);
		reasonModel2.Reason = (flag ? "InterruptedSessionExplicitResumeRequired" : "ExactVectorAvailable");
		return reasonModel2;
	}

	internal static ReasonModel9 ResolveReasonModel9VersionModel9(VersionModel9 versionModel9, SessionIdModel sessionIdModel)
	{
		return ResolveReasonModel9(TransportAmbiguousService.ResolveReasonKind3(versionModel9, sessionIdModel), TransportAmbiguousService.IsValidVersionModel9(versionModel9) || (sessionIdModel?.PendingTransactionId.HasValue ?? false));
	}
}
