using System;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using BoosterX.Core;
using BoosterX.Internal.Json;
using BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.Protocol;
using BoosterX.Modules.AppFeatures.Modules.StoreX;
using BoosterX.Modules.Common.Utils.Hardware;

namespace BoosterX.Modules.AppFeatures.Modules.AmdPboTuner;

internal sealed class AmdCoSessionService2
{
	private static readonly byte[] _buffer = Encoding.UTF8.GetBytes("BoosterX.CO.DifferentialReview.v1");

	public int Version { get; set; } = 1;


	public Guid QualificationSession { get; set; }

	public string CpuIdentity { get; set; }

	public string TopologyIdentity { get; set; }

	public string QualificationBoot { get; set; }

	public string RecoveredBoot { get; set; }

	public bool ManualSessionVerified { get; set; }

	public string Evidence { get; set; }

	internal static string FormatText(CpuNameModel cpuNameModel, NormalizedCoreIndexModelManager input1)
	{
		if (FormatTextCpuNameModel(cpuNameModel, input1) != null)
		{
			return null;
		}
		return "AmdAutoPlatformUnqualified";
	}

	internal static string FormatTextCpuNameModel(CpuNameModel cpuNameModel, NormalizedCoreIndexModelManager input1)
	{
		if (cpuNameModel != null && AmdPboProductBlockRangeUnknownHelper.IsValidCpuNameModel(cpuNameModel))
		{
			ReasonModel14 reasonModel = AmdPboProductBlockRangeUnknownHelper.ResolveReasonModel14(cpuNameModel);
			if (reasonModel.GetCSummitCPUMode() == cpuNameModel.GetCSummitCPUMode2() && reasonModel.GetRsmuG1Mode() != 0 && (cpuNameModel.GetRsmuG1Mode() == RsmuG1Mode.Unknown || cpuNameModel.GetRsmuG1Mode() == reasonModel.GetRsmuG1Mode()))
			{
				CSummitCPUModeManager cSummitCPUModeManager = AmdPboProductBlockRangeUnknownHelper.ResolveCSummitCPUModeManager(cpuNameModel, input1, reasonModel).FirstOrDefault((CSummitCPUModeManager cSummitCPUMode3) => cSummitCPUMode3.GetAmdPboControl() == AmdPboControl.CurveOptimizerPerCore);
				if (cSummitCPUModeManager != null && cSummitCPUModeManager.GetFlag7() && cSummitCPUModeManager.GetFlag10() && cSummitCPUModeManager.GetFlag4() && cSummitCPUModeManager.GetNullable2().HasValue && cSummitCPUModeManager.GetRsmuMode() == RsmuMode.Rsmu)
				{
					return cSummitCPUModeManager.GetText3() ?? string.Format("Protocol/{0}/{1:X}/{2}", cpuNameModel.GetCSummitCPUMode2(), cSummitCPUModeManager.GetNullable2(), "20260926_amd-family-contract-expansion/handoff/family_contracts.json");
				}
				return null;
			}
			return null;
		}
		return null;
	}

	private static string GetText()
	{
		return Path.Combine(DisabledDevicesService.Text9, "AmdPboTuner", "co-hardware-review.receipt");
	}

	private static AmdCoSessionService2 ReadFile()
	{
		if (File.Exists(GetText()))
		{
			return JsonConvert.DeserializeObject<AmdCoSessionService2>(Encoding.UTF8.GetString(ProtectedData.Unprotect(Convert.FromBase64String(File.ReadAllText(GetText())), _buffer, DataProtectionScope.CurrentUser)));
		}
		return null;
	}

	private void SerializeJson()
	{
		AmdJournalHelper.DeletePath(GetText(), Convert.ToBase64String(ProtectedData.Protect(Encoding.UTF8.GetBytes(JsonConvert.SerializeObject2(this)), _buffer, DataProtectionScope.CurrentUser)), null);
	}

	internal static void SerializeJsonCoreModel(CoreModel coreModel, BoosterX.Modules.Common.Utils.Hardware.ReasonModel5 reasonModel5)
	{
		if (reasonModel5 == null || !reasonModel5.GetFlag2())
		{
			return;
		}
		MatchedMode? nullable = reasonModel5.GetNullable();
		if (((nullable.GetValueOrDefault() == MatchedMode.Matched) & nullable.HasValue) && reasonModel5.GetCpuIdentityModel3() != null)
		{
			string reason = reasonModel5.Reason;
			if (reason != null && reason.Contains("RuntimeValidation=Passed;") && reasonModel5.GetFlag8() && !reasonModel5.GetFlag7() && CapabilityUnavailableHelper.IsValidCoreModel(coreModel))
			{
				AmdCoSessionService2 amdCoSessionService = new AmdCoSessionService2();
				amdCoSessionService.QualificationSession = coreModel.GetGuid();
				amdCoSessionService.CpuIdentity = reasonModel5.GetCpuIdentityModel3().CpuIdentity;
				amdCoSessionService.TopologyIdentity = reasonModel5.GetCpuIdentityModel3().TopologyIdentity;
				amdCoSessionService.QualificationBoot = reasonModel5.GetCpuIdentityModel3().BootIdentity;
				amdCoSessionService.Evidence = JsonConvert.SerializeObject2(new
				{
					BeforeReadback = reasonModel5.GetCpuIdentityModel(),
					AfterReadback = reasonModel5.GetCpuIdentityModel2(),
					FinalReadback = reasonModel5.GetCpuIdentityModel3(),
					Reason = reasonModel5.Reason
				});
				amdCoSessionService.SerializeJson();
			}
		}
	}

	internal static void ApplyGuid(Guid id, string text, string text2)
	{
		AmdCoSessionService2 amdCoSessionService = ReadFile();
		if (amdCoSessionService != null && !(amdCoSessionService.QualificationSession != id) && !(amdCoSessionService.QualificationBoot != text) && AmdPboRecoveryHelper.Matches(text2) && !(text == text2))
		{
			amdCoSessionService.RecoveredBoot = text2;
			amdCoSessionService.SerializeJson();
		}
	}

	internal static string FormatText2(CpuNameModel cpuNameModel, NormalizedCoreIndexModelManager input1, string text2)
	{
		if (text2 == "AutoCO")
		{
			return FormatText(cpuNameModel, input1);
		}
		if (!AmdPboHardwareQualificationService.Validate())
		{
			return "AmdActionDeveloperOnly";
		}
		string text3;
		if (cpuNameModel != null)
		{
			text3 = cpuNameModel.CpuName;
			if (text3 != null)
			{
				goto IL_0037;
			}
		}
		text3 = string.Empty;
		goto IL_0037;
		IL_0037:
		if (text3.IndexOf("7800X3D", StringComparison.OrdinalIgnoreCase) >= 0 && cpuNameModel != null && cpuNameModel.GetNullable().GetValueOrDefault() == 25 && cpuNameModel.GetNullable2().GetValueOrDefault() == 97 && cpuNameModel.GetNullable3().GetValueOrDefault() == 2)
		{
			int? nullable = cpuNameModel.GetNullable4();
			if ((nullable.GetValueOrDefault() == 0) & nullable.HasValue)
			{
				BoosterX.Modules.Common.Utils.Hardware.UInt32Manager uInt32Manager = cpuNameModel.GetUInt32Manager();
				if (uInt32Manager != null && uInt32Manager.GetNullable6().GetValueOrDefault() == 72614912)
				{
					try
					{
						if (CoreUtility10.IsValidIMarker(new MarkerService2()))
						{
							return "AmdCoRebootBeforeNextCheck";
						}
						AmdCoSessionService2 amdCoSessionService = ReadFile();
						if (amdCoSessionService != null && amdCoSessionService.Version == 1 && !(amdCoSessionService.QualificationSession == Guid.Empty) && !string.IsNullOrWhiteSpace(amdCoSessionService.RecoveredBoot) && !(amdCoSessionService.CpuIdentity != BoosterX.Core.CpuNameModelHelper.FormatText(cpuNameModel)) && !(amdCoSessionService.TopologyIdentity != BoosterX.Core.CpuNameModelHelper.FormatTextNormalizedCoreIndexModelManager(input1)))
						{
							if (text2 == "AutoCO" && !amdCoSessionService.ManualSessionVerified)
							{
								return "AmdCoManualSessionReviewRequired";
							}
							return null;
						}
						return "AmdCoDifferentialReviewRequired";
					}
					catch (Exception exception)
					{
						AppLogger.WarnString("[AmdCoSession] Protected hardware evidence unreadable; admission closed", exception);
						return "AmdCoDifferentialReviewRequired";
					}
				}
			}
		}
		return "AmdCoExperimentalScopeUnsupported";
	}

	internal static string GetText2()
	{
		return ReadFile()?.QualificationSession.ToString();
	}

	internal static void SetManualSessionVerified(string value, int count)
	{
		AmdCoSessionService2 amdCoSessionService = ReadFile();
		if (amdCoSessionService != null && !(amdCoSessionService.QualificationSession.ToString() != value) && count >= 2)
		{
			amdCoSessionService.ManualSessionVerified = true;
			amdCoSessionService.SerializeJson();
		}
	}
}
