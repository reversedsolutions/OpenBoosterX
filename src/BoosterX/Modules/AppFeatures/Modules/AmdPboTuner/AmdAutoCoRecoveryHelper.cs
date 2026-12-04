using System;
using System.Collections.Generic;
using System.Linq;
using BoosterX.Core;
using BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.Protocol;
using BoosterX.UI;

namespace BoosterX.Modules.AppFeatures.Modules.AmdPboTuner;

internal static class AmdAutoCoRecoveryHelper
{
	internal static CanResumeModel ResolveCanResumeModel(VerifiedComputationFailuModel input, CpuNameModel cpuNameModel, NormalizedCoreIndexModelManager input2)
	{
		VerifiedComputationFailuModel verifiedComputationFailuModel = input;
		if (verifiedComputationFailuModel == null || !verifiedComputationFailuModel.ResumeRequired)
		{
			return CreateCanResumeModel("NoRecoveredSession");
		}
		RestoreStatus restoreStatus = input.RestoreStatus;
		if ((restoreStatus == (RestoreStatus)1 || restoreStatus == (RestoreStatus)3) ? true : false)
		{
			return CreateCanResumeModel("AutoCoRestoreRecoveryRequired");
		}
		if (!input.IsSchemaSupported)
		{
			return CreateCanResumeModel("AutoCoJournalSchemaUnsupported");
		}
		if (!string.Equals(input.CpuKey, BoosterX.Core.CpuNameModelHelper2.FormatText(cpuNameModel), StringComparison.Ordinal))
		{
			return CreateCanResumeModel("CpuIdentityMismatch");
		}
		if (!AmdPboProductBlockRangeUnknownHelper.ResolveCSummitCPUModeManager(cpuNameModel, input2, null).First((CSummitCPUModeManager cSummitCPUMode15) => cSummitCPUMode15.GetAmdPboControl() == AmdPboControl.CurveOptimizerPerCore).GetFlag7())
		{
			return CreateCanResumeModel("CurveOptimizerRuntimeUnqualified");
		}
		if (input2 == null || !input2.GetReadOnlyList().Any((NormalizedCoreIndexModel normalizedCore21) => normalizedCore21.NormalizedCoreIndex == input.TargetCore && normalizedCore21.SmuCoreSelector.HasValue))
		{
			return CreateCanResumeModel("RecoveredCoreTopologyMismatch");
		}
		return new CanResumeModel
		{
			CanResume = true
		};
	}

	internal static CanResumeModel ResolveCanResumeModelVerifiedComputationFailuModel(VerifiedComputationFailuModel input, CpuNameModel cpuNameModel, NormalizedCoreIndexModelManager input2, VersionModelManager2 versionModelManager2)
	{
		if (versionModelManager2 == null)
		{
			versionModelManager2 = new VersionModelManager2();
		}
		VerifiedComputationFailuModel verifiedComputationFailuModel = input;
		if (verifiedComputationFailuModel == null || !verifiedComputationFailuModel.ResumeRequired)
		{
			return CreateCanResumeModel("NoRecoveredSession");
		}
		RestoreStatus restoreStatus = input.RestoreStatus;
		if ((restoreStatus == (RestoreStatus)1 || restoreStatus == (RestoreStatus)3) ? true : false)
		{
			return CreateCanResumeModel("AutoCoRestoreRecoveryRequired");
		}
		if (!input.IsSchemaSupported)
		{
			return CreateCanResumeModel("AutoCoJournalSchemaUnsupported");
		}
		if (!string.Equals(input.CpuKey, BoosterX.Core.CpuNameModelHelper2.FormatText(cpuNameModel), StringComparison.Ordinal))
		{
			return CreateCanResumeModel("CpuIdentityMismatch");
		}
		if (!Matches(input, input2))
		{
			return CreateCanResumeModel("RecoveredCoreTopologyMismatch");
		}
		BootIdentityModel2 preSessionAppliedVector = input.PreSessionAppliedVector;
		bool flag;
		int num;
		if (preSessionAppliedVector != null && preSessionAppliedVector.Validate() && input.PreSessionAppliedVector.Values.Count == input2.GetReadOnlyList().Count)
		{
			if (!versionModelManager2.GetFlag2())
			{
				if (!(versionModelManager2.GetCSummitCPUModeManager() ?? AmdPboProductBlockRangeUnknownHelper.ResolveCSummitCPUModeManager(cpuNameModel, input2, null).First((CSummitCPUModeManager cSummitCPUMode16) => cSummitCPUMode16.GetAmdPboControl() == AmdPboControl.CurveOptimizerPerCore)).GetFlag7() && versionModelManager2.GetVersionModel15().GetFunc() == null)
				{
					return CreateCanResumeModel("CurveOptimizerRuntimeUnqualified");
				}
				string text = versionModelManager2.GetVersionModel15().GetFunc()?.Invoke();
				if (text != null)
				{
					return CreateCanResumeModel(text);
				}
			}
			if (versionModelManager2.GetVersionModel15().GetFlag2() && !versionModelManager2.GetFlag())
			{
				return CreateCanResumeModel("AutoCoExplicitResumeConfirmationRequired");
			}
			if (input.ResumeAttempts >= versionModelManager2.GetVersionModel15().GetNumber4())
			{
				return CreateCanResumeModel("AutoCoResumeAlreadyAttempted");
			}
			if (input.RebootRequired)
			{
				return CreateCanResumeModel("AutoCoExplicitResumeRequired");
			}
			if (!AmdPboRecoveryHelper.Matches(versionModelManager2.GetText()))
			{
				return CreateCanResumeModel("AutoCoResumeBootChanged");
			}
			BootIdentityModel2 bootIdentityModel = versionModelManager2.GetBootIdentityModel2();
			if (bootIdentityModel != null && bootIdentityModel.PendingTransaction)
			{
				return CreateCanResumeModel("AutoCoResumePendingRuntimeTransaction");
			}
			if (versionModelManager2.GetBootIdentityModel2() != null && string.Equals(versionModelManager2.GetBootIdentityModel2().BootIdentity, versionModelManager2.GetText(), StringComparison.Ordinal) && string.Equals(versionModelManager2.GetBootIdentityModel2().CpuKey, input.CpuKey, StringComparison.Ordinal))
			{
				if (versionModelManager2.GetFlag3())
				{
					BootIdentityModel2 bootIdentityModel2 = versionModelManager2.GetBootIdentityModel2();
					if (bootIdentityModel2 == null || !bootIdentityModel2.Validate())
					{
						return CreateCanResumeModel("AutoCoResumeAppliedVectorUnknown");
					}
				}
				if (!(flag = string.Equals(input.BootIdentity, versionModelManager2.GetText(), StringComparison.Ordinal)) && string.Equals(input.RecoveryClassification, "CandidateGroupInstabilityTemporalRebootEvidence", StringComparison.Ordinal))
				{
					List<int> candidateCoreIndices = input.CandidateCoreIndices;
					if (candidateCoreIndices != null && candidateCoreIndices.Count > 0 && input.CandidateVector?.Count == input2.GetReadOnlyList().Count)
					{
						num = ((input.KnownGoodVector?.Count == input2.GetReadOnlyList().Count) ? 1 : 0);
						goto IL_03f4;
					}
				}
				num = 0;
				goto IL_03f4;
			}
			return CreateCanResumeModel("AutoCoResumeAppliedVectorMismatch");
		}
		return CreateCanResumeModel("AutoCoResumeAppliedVectorUnknown");
		IL_057f:
		return CreateCanResumeModel("AutoCoResumeValidationEvidenceUnavailable");
		IL_03f4:
		bool flag2 = (byte)num != 0;
		if (!flag && !flag2)
		{
			return CreateCanResumeModel("AutoCoResumeBootChanged");
		}
		bool num2;
		if (!flag)
		{
			if (!flag2)
			{
				goto IL_043f;
			}
			num2 = IsValidVerifiedComputationFailuModel2(input, versionModelManager2.GetBootIdentityModel2());
		}
		else
		{
			num2 = MatchesVerifiedComputationFailuModel(input, versionModelManager2.GetBootIdentityModel2());
		}
		if (!num2)
		{
			goto IL_043f;
		}
		if (string.Equals(input.SessionPolicyVersion, versionModelManager2.GetVersionModel15().Version, StringComparison.Ordinal) && !(input.AlgorithmVersion != "AdaptiveVectorDescent-2") && !(input.WorkloadSignature != HighBoostHelper.ResolveAmdAutoCoOptionManager(versionModelManager2.GetAmdAutoCoOption(), 0, null, null, null, input.Configuration, flag6: false, LegacyMode.Legacy, 0).GetText()))
		{
			bool num3;
			if (!flag2)
			{
				if (input.BaselineByCore == null || input.BaselineByCore.Count == 0)
				{
					goto IL_057f;
				}
				num3 = input.BaselineByCore.Any((KeyValuePair<int, StagesModel> keyValuePair6) => !input2.GetReadOnlyList().Any((NormalizedCoreIndexModel normalizedCore2) => normalizedCore2.NormalizedCoreIndex == keyValuePair6.Key) || AutoCoClockStretchHelper.ResolveNoRegressionDetectedMode(keyValuePair6.Value, keyValuePair6.Value, null) != NoRegressionDetectedMode.NoRegressionDetected);
			}
			else
			{
				num3 = !IsValidVerifiedComputationFailuModel(input, input2);
			}
			if (!num3 && !input.ExpectedAppliedVector.Keys.Any((string value7) => !input2.GetReadOnlyList().Any((NormalizedCoreIndexModel normalizedCore12) => value7 == BootIdentityModel2.FormatTextInt32(normalizedCore12.CcdIndex, normalizedCore12.CoreIndexWithinCcd))) && !input.QualifiedBackoff.Any((KeyValuePair<string, int> keyValuePair8) => input.QualifiedEvidence == null || !input.QualifiedEvidence.TryGetValue(keyValuePair8.Key, out var value8) || !value8.Any(delegate(ValidationTierModel validationTier23)
			{
				if (validationTier23.Classification == BoosterX.Core.PassedMode.Passed)
				{
					PassedMode2? stabilityStatus = validationTier23.StabilityStatus;
					if (((stabilityStatus.GetValueOrDefault() == PassedMode2.Passed) & stabilityStatus.HasValue) && validationTier23.PerformanceComparison == NoRegressionDetectedMode.NoRegressionDetected && validationTier23.Tier == versionModelManager2.GetAmdAutoCoOption() && validationTier23.Candidate <= keyValuePair8.Value && validationTier23.Applied?.TargetCoreMargin == validationTier23.Candidate && validationTier23.CapturedUtc <= DateTime.UtcNow && validationTier23.CapturedUtc != default(DateTime) && validationTier23.Synthetic == versionModelManager2.GetFlag2())
					{
						BootIdentityModel applied = validationTier23.Applied;
						if (applied != null && !applied.PendingTransaction && validationTier23.Applied.TargetCoreApplied && validationTier23.Applied.VectorSource == (BoosterX.UI.UnavailableMode)((!versionModelManager2.GetFlag2()) ? 1 : 4) && !string.IsNullOrWhiteSpace(validationTier23.Applied.VectorFingerprint) && validationTier23.Applied.BootIdentity == input.BootIdentity && validationTier23.Applied.CpuKey == input.CpuKey)
						{
							return validationTier23.Applied.WorkloadSignature == input.WorkloadSignature;
						}
					}
				}
				return false;
			})))
			{
				return new CanResumeModel
				{
					CanResume = true
				};
			}
		}
		goto IL_057f;
		IL_043f:
		return CreateCanResumeModel("AutoCoResumeAppliedVectorMismatch");
	}

	internal static bool IsValidVerifiedComputationFailuModel(VerifiedComputationFailuModel input, NormalizedCoreIndexModelManager input1)
	{
		if (input?.BaselineByCore != null)
		{
			NormalizedCoreIndexModelManager normalizedCoreIndexModelManager = input1;
			if ((normalizedCoreIndexModelManager == null || normalizedCoreIndexModelManager.GetReadOnlyList().Count != 0) && input.BaselineByCore.Count == input1.GetReadOnlyList().Count)
			{
				int count = new HighBoostService().GetNumber();
				return input.BaselineByCore.All(delegate(KeyValuePair<int, StagesModel> keyValuePair10)
				{
					if (input1.GetReadOnlyList().Any((NormalizedCoreIndexModel normalizedCore25) => normalizedCore25.NormalizedCoreIndex == keyValuePair10.Key) && keyValuePair10.Value != null && keyValuePair10.Value.RepeatedSamples >= count)
					{
						float? maximumTemperatureCelsius = keyValuePair10.Value.MaximumTemperatureCelsius;
						if (maximumTemperatureCelsius.HasValue)
						{
							float valueOrDefault = maximumTemperatureCelsius.GetValueOrDefault();
							if (valueOrDefault > 0f && !float.IsNaN(valueOrDefault) && !float.IsInfinity(valueOrDefault) && keyValuePair10.Value.WheaCount == 0)
							{
								return keyValuePair10.Value.CalculationMismatches == 0;
							}
						}
					}
					return false;
				});
			}
		}
		return false;
	}

	internal static bool IsValidVerifiedComputationFailuModel2(VerifiedComputationFailuModel input, BootIdentityModel2 bootIdentityModel2)
	{
		if (input?.KnownGoodVector != null && input.KnownGoodVector.Count != 0)
		{
			BootIdentityModel2 bootIdentityModel3 = bootIdentityModel2;
			if (bootIdentityModel3 != null && bootIdentityModel3.Validate() && !bootIdentityModel2.PendingTransaction && bootIdentityModel2.Values.Count == input.KnownGoodVector.Count)
			{
				int value;
				return input.KnownGoodVector.All((KeyValuePair<string, int> keyValuePair4) => bootIdentityModel2.Values.TryGetValue(keyValuePair4.Key, out value) && value >= keyValuePair4.Value);
			}
		}
		return false;
	}

	private static bool Matches(VerifiedComputationFailuModel input, NormalizedCoreIndexModelManager input1)
	{
		if ((input1 != null && input1.GetReadOnlyList().Count == 0) || string.IsNullOrWhiteSpace(input?.PreSessionTopology))
		{
			return false;
		}
		string b = string.Join(";", input1.GetReadOnlyList().OrderBy((NormalizedCoreIndexModel normalizedCore17) => normalizedCore17.NormalizedCoreIndex).Select((NormalizedCoreIndexModel normalizedCore18) => $"{normalizedCore18.NormalizedCoreIndex}:{normalizedCore18.CcdIndex}:{normalizedCore18.CoreIndexWithinCcd}:{normalizedCore18.SmuCoreSelector}:" + string.Join(",", normalizedCore18.LogicalProcessors.Select((GroupModel groupModel19) => groupModel19.Label))));
		return string.Equals(input.PreSessionTopology, b, StringComparison.Ordinal);
	}

	private static bool MatchesVerifiedComputationFailuModel(VerifiedComputationFailuModel input, BootIdentityModel2 bootIdentityModel2)
	{
		Dictionary<string, int> expectedAppliedVector = input.ExpectedAppliedVector;
		if ((expectedAppliedVector == null || expectedAppliedVector.Count != 0) && input.ExpectedAppliedVector != null)
		{
			if (BootIdentityModelHelper.IsValidBootIdentityModel2(bootIdentityModel2, input.ExpectedAppliedVector))
			{
				return string.Equals(input.AppliedVectorFingerprint, bootIdentityModel2.GetText(), StringComparison.Ordinal);
			}
			return false;
		}
		return false;
	}

	internal static RecommendedValueModel ResolveRecommendedValueModel(VerifiedComputationFailuModel input, NormalizedCoreIndexModel normalizedCoreIndexModel)
	{
		if (input != null && input.ResumeRequired && normalizedCoreIndexModel != null && input.TargetCore == normalizedCoreIndexModel.NormalizedCoreIndex)
		{
			RecommendedValueModel recommendedValueModel = new RecommendedValueModel();
			recommendedValueModel.SetNumber(normalizedCoreIndexModel.NormalizedCoreIndex);
			recommendedValueModel.SetInt32(normalizedCoreIndexModel.CcdIndex);
			recommendedValueModel.SetInt322(normalizedCoreIndexModel.CoreIndexWithinCcd);
			recommendedValueModel.SetInt323(normalizedCoreIndexModel.SmuCoreSelector);
			recommendedValueModel.SetNullable3(input.StableBound);
			recommendedValueModel.SetNullable4(input.UnstableBound);
			recommendedValueModel.SetFlag5(enabled: true);
			recommendedValueModel.State = NotStartedMode2.Searching;
			recommendedValueModel.SetTextString("RecoveredAfterReboot");
			RecommendedValueModel recommendedValueModel2 = recommendedValueModel;
			if (input.Candidate.HasValue)
			{
				int value = input.Candidate.Value;
				if (!string.Equals(input.RecoveryClassification, "CandidateInstabilityTemporalRebootEvidence", StringComparison.Ordinal) && !string.Equals(input.RecoveryClassification, "CandidateGroupInstabilityTemporalRebootEvidence", StringComparison.Ordinal))
				{
					recommendedValueModel2.SetNullable2(value);
					recommendedValueModel2.State = NotStartedMode2.CandidatePending;
					List<CandidateModeManager> list = recommendedValueModel2.GetList();
					CandidateModeManager candidateModeManager = new CandidateModeManager();
					candidateModeManager.SetNumber(value);
					candidateModeManager.SetNumber3(1);
					list.Add(candidateModeManager);
				}
				else
				{
					recommendedValueModel2.SetNullable4((!recommendedValueModel2.GetNullable8().HasValue || value > recommendedValueModel2.GetNullable8().Value) ? new int?(value) : recommendedValueModel2.GetNullable8());
					List<CandidateModeManager> list2 = recommendedValueModel2.GetList();
					CandidateModeManager candidateModeManager2 = new CandidateModeManager();
					candidateModeManager2.SetNumber(value);
					candidateModeManager2.SetNumber2(1);
					list2.Add(candidateModeManager2);
				}
			}
			return recommendedValueModel2;
		}
		throw new InvalidOperationException("Recovered Auto CO state does not match the selected physical core.");
	}

	private static CanResumeModel CreateCanResumeModel(string value)
	{
		CanResumeModel canResumeModel = new CanResumeModel();
		canResumeModel.SetText(value);
		return canResumeModel;
	}
}
