using System;
using System.Collections.Generic;
using BoosterX.Modules.AppFeatures.Modules.AmdPboTuner;

namespace BoosterX.Core;

internal static class AmdAutoCoHelper
{
	internal static bool IsValidVerifiedComputationFailuModel(VerifiedComputationFailuModel input)
	{
		bool result;
		if (result = input != null)
		{
			bool flag;
			if (!(flag = input.Active || input.ResumeRequired || input.RebootRequired || input.PartialStateApplied))
			{
				NotStartedMode state = input.State;
				bool flag2 = (((uint)(state - 1) <= 5u || (uint)(state - 11) <= 2u) ? true : false);
				flag = flag2;
			}
			result = flag;
		}
		return result;
	}

	internal static bool IsValidSessionService(SessionService sessionService, Func<string> selector, bool flag2)
	{
		using IDisposable disposable = AmdOperationHelper.RunSynchronized("AmdActionCoSession", null);
		if (disposable == null)
		{
			return false;
		}
		VerifiedComputationFailuModel verifiedComputationFailuModel = sessionService.GetVerifiedComputationFailuModel();
		string text = selector();
		bool flag3;
		if (!(flag3 = verifiedComputationFailuModel == null || !verifiedComputationFailuModel.IsSchemaSupported || verifiedComputationFailuModel.Active))
		{
			RestoreStatus restoreStatus = verifiedComputationFailuModel.RestoreStatus;
			bool flag4 = ((restoreStatus == (RestoreStatus)1 || restoreStatus == (RestoreStatus)3) ? true : false);
			flag3 = flag4;
		}
		if (!flag3 && (!flag2 || (!verifiedComputationFailuModel.RebootRequired && verifiedComputationFailuModel.ResumeRequired && verifiedComputationFailuModel.Phase != LegacyMode.Probation)) && AmdPboRecoveryHelper.Matches(text))
		{
			sessionService.EnsureDirectory(new
			{
				Phase = "OwnerAbandoned",
				Original = verifiedComputationFailuModel,
				CurrentBoot = text,
				ParameterWrites = 0
			});
			sessionService.DeletePath();
			AppLogger.Info($"[AmdAutoCo] recovery=OwnerAbandoned; session={verifiedComputationFailuModel.SessionId}; parameter_writes=0");
			return true;
		}
		return false;
	}

	internal static bool IsValidSessionService2(SessionService sessionService, Func<string> selector)
	{
		using IDisposable disposable = AmdOperationHelper.RunSynchronized("AmdActionCoSession", null);
		if (disposable == null)
		{
			return false;
		}
		VerifiedComputationFailuModel verifiedComputationFailuModel = sessionService.GetVerifiedComputationFailuModel();
		string text = selector();
		if (verifiedComputationFailuModel != null && verifiedComputationFailuModel.IsSchemaSupported && AmdPboRecoveryHelper.Matches(text) && AmdPboRecoveryHelper.Matches(verifiedComputationFailuModel.BootIdentity) && !(verifiedComputationFailuModel.BootIdentity == text))
		{
			sessionService.EnsureDirectory(new
			{
				Phase = "OwnerArchivedAfterReboot",
				Original = verifiedComputationFailuModel,
				NewBoot = text,
				AppliedVectorUnknown = true,
				ParameterWrites = 0
			});
			sessionService.DeletePath();
			AppLogger.Info($"[AmdAutoCo] recovery=OwnerArchivedAfterReboot; session={verifiedComputationFailuModel.SessionId}; boot={text}; applied_vector=unknown; parameter_writes=0");
			return true;
		}
		return false;
	}

	internal static NotStartedMode ResolveNotStartedMode(SessionService sessionService, Func<string> selector, Action<string> callback)
	{
		if (sessionService == null)
		{
			sessionService = new SessionService();
		}
		if (selector == null)
		{
			selector = AmdCpuStabilityHelper.QueryWmi;
		}
		if (callback == null)
		{
			callback = AppLogger.InfoInternal;
		}
		try
		{
			VerifiedComputationFailuModel verifiedComputationFailuModel = sessionService.GetVerifiedComputationFailuModel();
			if (verifiedComputationFailuModel == null)
			{
				callback("[AmdAutoCo] recovery=None; marker=none; hardware_writes=0");
				return NotStartedMode.NotStarted;
			}
			if (!verifiedComputationFailuModel.IsSchemaSupported)
			{
				callback($"[AmdAutoCo] recovery=Blocked; reason=JournalSchemaUnsupported; version={verifiedComputationFailuModel.Version}; hardware_writes=0");
				return NotStartedMode.Blocked;
			}
			string text = selector();
			RestoreStatus restoreStatus = verifiedComputationFailuModel.RestoreStatus;
			if ((restoreStatus == (RestoreStatus)1 || restoreStatus == (RestoreStatus)3) ? true : false)
			{
				verifiedComputationFailuModel.Active = false;
				verifiedComputationFailuModel.State = NotStartedMode.ResumeRequired;
				verifiedComputationFailuModel.ResumeRequired = true;
				verifiedComputationFailuModel.RebootRequired = true;
				verifiedComputationFailuModel.RestoreStatus = (RestoreStatus)3;
				verifiedComputationFailuModel.RecoveryClassification = "RestoreInterruptedOrUncertain";
				sessionService.ApplyVerifiedComputationFailuModel(verifiedComputationFailuModel);
				return verifiedComputationFailuModel.State;
			}
			if (verifiedComputationFailuModel.Phase == LegacyMode.Probation && verifiedComputationFailuModel.RestoreStatus != (RestoreStatus)2)
			{
				verifiedComputationFailuModel.Active = false;
				verifiedComputationFailuModel.CombinedValidated = false;
				verifiedComputationFailuModel.ResultState = (string.Equals(verifiedComputationFailuModel.BootIdentity, text, StringComparison.Ordinal) ? CandidateMode2.NeedsRevalidation : CandidateMode2.ProbationInterrupted);
				verifiedComputationFailuModel.RecoveryClassification = verifiedComputationFailuModel.ResultState.ToString();
				verifiedComputationFailuModel.ResumeRequired = true;
				verifiedComputationFailuModel.State = NotStartedMode.ResumeRequired;
				sessionService.ApplyVerifiedComputationFailuModel(verifiedComputationFailuModel);
				callback($"[AutoCoProbation] state={verifiedComputationFailuModel.ResultState}; session={verifiedComputationFailuModel.SessionId}; cause=Unknown; hardware_writes=0");
				return verifiedComputationFailuModel.State;
			}
			if (!verifiedComputationFailuModel.Active)
			{
				callback(string.Format("[AmdAutoCo] recovery={0}; session={1}; hardware_writes=0", verifiedComputationFailuModel.ResumeRequired ? "ResumeRequired" : "Inactive", verifiedComputationFailuModel.SessionId));
				return verifiedComputationFailuModel.ResumeRequired ? NotStartedMode.ResumeRequired : verifiedComputationFailuModel.State;
			}
			bool flag = !string.Equals(verifiedComputationFailuModel.BootIdentity, text, StringComparison.Ordinal);
			verifiedComputationFailuModel.Active = false;
			verifiedComputationFailuModel.ResumeRequired = true;
			verifiedComputationFailuModel.State = NotStartedMode.ResumeRequired;
			List<int> candidateCoreIndices = verifiedComputationFailuModel.CandidateCoreIndices;
			int num;
			if (candidateCoreIndices != null && candidateCoreIndices.Count > 0)
			{
				Dictionary<string, int> candidateVector = verifiedComputationFailuModel.CandidateVector;
				num = ((candidateVector != null && candidateVector.Count > 0) ? 1 : 0);
			}
			else
			{
				num = 0;
			}
			bool flag2 = (byte)num != 0;
			verifiedComputationFailuModel.RecoveryClassification = ((!flag || (!flag2 && !verifiedComputationFailuModel.Candidate.HasValue)) ? "InterruptedProcessCandidateEvidenceUncertain" : "CandidateGroupInstabilityTemporalRebootEvidence");
			verifiedComputationFailuModel.UpdatedUtc = DateTime.UtcNow;
			sessionService.EnsureDirectory(new
			{
				SessionId = verifiedComputationFailuModel.SessionId,
				TargetCore = verifiedComputationFailuModel.TargetCore,
				Candidate = verifiedComputationFailuModel.Candidate,
				CandidateCoreIndices = verifiedComputationFailuModel.CandidateCoreIndices,
				CandidateVector = verifiedComputationFailuModel.CandidateVector,
				PreviousKnownGoodVector = verifiedComputationFailuModel.KnownGoodVector,
				Iteration = verifiedComputationFailuModel.Iteration,
				Tier = verifiedComputationFailuModel.Tier,
				Stage = verifiedComputationFailuModel.Stage,
				RebootRequired = verifiedComputationFailuModel.RebootRequired,
				PartialStateApplied = verifiedComputationFailuModel.PartialStateApplied,
				QualifiedBackoff = verifiedComputationFailuModel.QualifiedBackoff,
				PreviousBootIdentity = verifiedComputationFailuModel.BootIdentity,
				CurrentBootIdentity = text,
				Rebooted = flag,
				Classification = verifiedComputationFailuModel.RecoveryClassification,
				AutomaticWrite = false,
				HardwareWrites = 0
			});
			sessionService.ApplyVerifiedComputationFailuModel(verifiedComputationFailuModel);
			callback($"[AmdAutoCo] recovery=ResumeRequired; rebooted={flag}; session={verifiedComputationFailuModel.SessionId}; " + string.Format("cores={0}; candidate={1}; automatic_write=False; hardware_writes=0", string.Join(",", verifiedComputationFailuModel.CandidateCoreIndices ?? new List<int>()), verifiedComputationFailuModel.Candidate));
			return NotStartedMode.ResumeRequired;
		}
		catch (Exception ex)
		{
			callback("[AmdAutoCo] recovery=Failed; reason=" + ex.GetType().Name + "; automatic_write=False; hardware_writes=0");
			return NotStartedMode.Blocked;
		}
	}
}
