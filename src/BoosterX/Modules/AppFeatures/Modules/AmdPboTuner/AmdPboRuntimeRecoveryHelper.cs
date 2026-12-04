using System;
using System.IO;
using BoosterX.Core;

namespace BoosterX.Modules.AppFeatures.Modules.AmdPboTuner;

internal static class AmdPboRuntimeRecoveryHelper
{
	internal static AmdPboRuntimeRecoveryResult ResolveAmdPboRuntimeRecoveryResult(RuntimeSessionService runtimeSessionService, Func<string> selector, Action<string> callback, Func<string> selector2, SuspendResumeMode suspendResumeMode, Func<string> selector3)
	{
		if (runtimeSessionService == null)
		{
			runtimeSessionService = new RuntimeSessionService();
		}
		if (selector == null)
		{
			selector = BootIdentityUnknownNoGuessingHelper.GetText;
		}
		if (callback == null)
		{
			callback = AppLogger.InfoInternal;
		}
		if (selector3 == null)
		{
			selector3 = () => CoreUtility30.GetString();
		}
		try
		{
			BoosterX.Core.ReasonModel6<VersionModel9> reasonModel = runtimeSessionService.ReadFile();
			if (!reasonModel.Validate())
			{
				callback($"[AmdPboRuntimeRecovery] result=Failed; reason=schema_{reasonModel.Status}:{reasonModel.Reason}; " + $"journal_preserved={File.Exists(runtimeSessionService.GetText())}; smu_writes=0");
				return (AmdPboRuntimeRecoveryResult)6;
			}
			VersionModel9 value = reasonModel.Value;
			if (value == null)
			{
				callback("[AmdPboRuntimeRecovery] result=None; journal=none; smu_writes=0");
				return (AmdPboRuntimeRecoveryResult)0;
			}
			bool flag = TransportAmbiguousService.IsValidVersionModel9(value);
			string text = selector();
			ReasonModel24 reasonModel2 = BootIdentityUnknownNoGuessingHelper.ResolveReasonModel24(value.BootIdentity, value.ProcessSessionId, flag, suspendResumeMode, text, selector3());
			if (reasonModel2.GetSameBootMode() == SameBootMode.NewBoot)
			{
				return ResolveAmdPboRuntimeRecoveryResultRuntimeSessionService(runtimeSessionService, value, reasonModel2, callback, "InvalidatedByNewBoot");
			}
			if (reasonModel2.GetSameBootMode() == SameBootMode.Unknown)
			{
				callback("[AmdPboRuntimeRecovery] result=BlockedUnknownIdentity; continuity=Unknown; " + $"journal_preserved=True; resume_required={reasonModel2.GetFlag3()}; smu_writes=0");
				return (AmdPboRuntimeRecoveryResult)5;
			}
			string text2 = selector2?.Invoke();
			if (!string.IsNullOrWhiteSpace(text2) && !string.IsNullOrWhiteSpace(value.CpuKey) && !string.Equals(text2, value.CpuKey, StringComparison.Ordinal))
			{
				return ResolveAmdPboRuntimeRecoveryResultRuntimeSessionService(runtimeSessionService, value, reasonModel2, callback, "PlatformIdentityMismatch");
			}
			Action<string> action;
			string text3;
			object obj;
			if (reasonModel2.GetSameBootMode() != SameBootMode.ResumeUncertain && !reasonModel2.GetFlag3() && !reasonModel2.GetFlag4())
			{
				value.ProcessSessionId = reasonModel2.GetText4();
				value.RecoveryClassification = null;
				value.ResumeRequired = false;
				runtimeSessionService.EnsureDirectoryVersionModel9(value);
				action = callback;
				text3 = $"[AmdPboRuntimeRecovery] result=SameBootPreserved; continuity={reasonModel2.GetSameBootMode()}; ";
				uint? uInt = value.UInt32;
				if (uInt.HasValue)
				{
					obj = uInt.GetValueOrDefault().ToString();
					if (obj != null)
					{
						goto IL_0234;
					}
				}
				obj = "-";
				goto IL_0234;
			}
			ApplyRuntimeSessionService(runtimeSessionService, value, reasonModel2, callback);
			return (AmdPboRuntimeRecoveryResult)2;
			IL_0234:
			action(text3 + "last_accepted_w=" + (string)obj + "; resume_required=False; smu_writes=0");
			return (AmdPboRuntimeRecoveryResult)1;
		}
		catch (Exception ex)
		{
			callback("[AmdPboRuntimeRecovery] result=Failed; reason=" + ex.GetType().Name + "; " + $"journal_preserved={File.Exists(runtimeSessionService.GetText())}; smu_writes=0");
			return (AmdPboRuntimeRecoveryResult)6;
		}
	}

	private static AmdPboRuntimeRecoveryResult ResolveAmdPboRuntimeRecoveryResultRuntimeSessionService(RuntimeSessionService runtimeSessionService, VersionModel9 versionModel9, ReasonModel24 reasonModel24, Action<string> callback, string text4)
	{
		bool flag = false;
		try
		{
			runtimeSessionService.RunAction(new
			{
				RecoveredTimestampUtc = DateTime.UtcNow,
				Classification = text4,
				Continuity = reasonModel24.GetSameBootMode(),
				ResumeSignal = reasonModel24.GetSuspendResumeMode(),
				PreviousBootIdentity = versionModel9.BootIdentity,
				CurrentBootIdentity = reasonModel24.GetText2(),
				CpuKey = versionModel9.CpuKey,
				LastAcceptedValues = versionModel9.LastAcceptedValues,
				PendingValues = versionModel9.PendingValues,
				LastAttemptedValues = versionModel9.LastAttemptedValues,
				LastControlResults = versionModel9.LastControlResults,
				LastResult = versionModel9.LastResult,
				LastAppliedUtc = versionModel9.LastAppliedUtc,
				FirmwareAuthorityRestored = true,
				FirmwareValuesUnknown = true,
				CurveOptimizerZeroAssumed = false,
				GuessedWrites = 0,
				StartupWrites = 0
			});
			flag = true;
		}
		catch (Exception ex)
		{
			callback("[AmdPboRuntimeRecovery] result=Failed; reason=archive:" + ex.GetType().Name + "; " + $"journal_preserved={File.Exists(runtimeSessionService.GetText())}; smu_writes=0");
			return (AmdPboRuntimeRecoveryResult)6;
		}
		callback("[AmdPboRuntimeRecovery] result=" + text4 + "; previous_boot=" + versionModel9.BootIdentity + "; current_boot=" + reasonModel24.GetText2() + "; firmware_authority_restored=True; " + $"firmware_values_unknown=True; co_zero_assumed=False; evidence_archived={flag}; smu_writes=0");
		if (!(text4 == "InvalidatedByNewBoot"))
		{
			return (AmdPboRuntimeRecoveryResult)4;
		}
		return (AmdPboRuntimeRecoveryResult)3;
	}

	private static void ApplyRuntimeSessionService(RuntimeSessionService runtimeSessionService, VersionModel9 versionModel9, ReasonModel24 reasonModel24, Action<string> callback)
	{
		string text = ((reasonModel24.GetSameBootMode() == SameBootMode.ResumeUncertain) ? "ResumeUncertainNoGuessing" : ((reasonModel24.GetSameBootMode() == SameBootMode.ProcessRestart) ? "InterruptedProcessResumeRequired" : "InterruptedSessionResumeRequired"));
		try
		{
			versionModel9.ResumeRequired = true;
			versionModel9.RecoveryClassification = text;
			versionModel9.ProcessSessionId = reasonModel24.GetText4();
			runtimeSessionService.EnsureDirectoryVersionModel9(versionModel9);
		}
		catch (Exception ex) when (((ex is IOException || ex is UnauthorizedAccessException) ? 1 : 0) != 0)
		{
			AppLogger.WarnString("[AmdPboRuntimeRecovery] Failed to mark resume-required state; journal preserved", ex);
		}
		callback($"[AmdPboRuntimeRecovery] result=ResumeRequired; continuity={reasonModel24.GetSameBootMode()}; " + "reason=" + reasonModel24.Reason + "; classification=" + text + "; journal_preserved=True; smu_writes=0");
	}
}
