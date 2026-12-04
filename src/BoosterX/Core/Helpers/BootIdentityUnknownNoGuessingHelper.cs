using System;
using BoosterX.Modules.AppFeatures.Modules.AmdPboTuner;

namespace BoosterX.Core;

internal static class BootIdentityUnknownNoGuessingHelper
{
	internal static string GetText()
	{
		return AmdPboRecoveryHelper.QueryWmi();
	}

	internal static bool Matches(string value)
	{
		if (!string.IsNullOrWhiteSpace(value))
		{
			return !string.Equals(value, "unknown", StringComparison.OrdinalIgnoreCase);
		}
		return false;
	}

	internal static ReasonModel24 ResolveReasonModel24(string value, string text, bool flag2, SuspendResumeMode suspendResumeMode, string text4, string text5)
	{
		if (text4 == null)
		{
			text4 = GetText();
		}
		if (text5 == null)
		{
			text5 = CoreUtility30.GetString();
		}
		if (!Matches(value) || !Matches(text4))
		{
			ReasonModel24 reasonModel = new ReasonModel24();
			reasonModel.SetSameBootMode(SameBootMode.Unknown);
			reasonModel.SetSuspendResumeMode(suspendResumeMode);
			reasonModel.SetText(value);
			reasonModel.SetTextString(text4);
			reasonModel.SetText2(text);
			reasonModel.SetText3(text5);
			reasonModel.SetFlag(enabled: false);
			reasonModel.SetFlag2(flag2);
			reasonModel.SetFlag3(enabled: true);
			reasonModel.Reason = "BootIdentityUnknownNoGuessing";
			return reasonModel;
		}
		if (!string.Equals(value, text4, StringComparison.Ordinal))
		{
			ReasonModel24 reasonModel2 = new ReasonModel24();
			reasonModel2.SetSameBootMode(SameBootMode.NewBoot);
			reasonModel2.SetSuspendResumeMode(suspendResumeMode);
			reasonModel2.SetText(value);
			reasonModel2.SetTextString(text4);
			reasonModel2.SetText2(text);
			reasonModel2.SetText3(text5);
			reasonModel2.SetFlag(enabled: true);
			reasonModel2.SetFlagBoolean(enabled: false);
			reasonModel2.SetFlag2(flag2);
			reasonModel2.SetFlag3(enabled: false);
			reasonModel2.Reason = "NewBootFirmwareAuthorityRestoredFirmwareValuesUnknown";
			return reasonModel2;
		}
		if ((uint)(suspendResumeMode - 2) <= 2u)
		{
			ReasonModel24 reasonModel3 = new ReasonModel24();
			reasonModel3.SetSameBootMode(SameBootMode.ResumeUncertain);
			reasonModel3.SetSuspendResumeMode(suspendResumeMode);
			reasonModel3.SetText(value);
			reasonModel3.SetTextString(text4);
			reasonModel3.SetText2(text);
			reasonModel3.SetText3(text5);
			reasonModel3.SetFlag(enabled: true);
			reasonModel3.SetFlagBoolean(Validate(text));
			reasonModel3.SetFlag2(enabled: true);
			reasonModel3.SetFlag3(enabled: true);
			reasonModel3.Reason = "ResumeSignal" + suspendResumeMode;
			return reasonModel3;
		}
		bool flag3;
		bool flag4 = (flag3 = Validate(text) && Validate(text5)) && string.Equals(text, text5, StringComparison.Ordinal);
		if (flag3 && !flag4)
		{
			ReasonModel24 reasonModel4 = new ReasonModel24();
			reasonModel4.SetSameBootMode(SameBootMode.ProcessRestart);
			reasonModel4.SetSuspendResumeMode(suspendResumeMode);
			reasonModel4.SetText(value);
			reasonModel4.SetTextString(text4);
			reasonModel4.SetText2(text);
			reasonModel4.SetText3(text5);
			reasonModel4.SetFlag(enabled: true);
			reasonModel4.SetFlagBoolean(enabled: true);
			reasonModel4.SetFlag2(flag2);
			reasonModel4.SetFlag3(flag2);
			reasonModel4.Reason = (flag2 ? "ProcessRestartInterruptedSessionResumeRequired" : "ProcessRestartSettledSessionPreserved");
			return reasonModel4;
		}
		ReasonModel24 reasonModel5 = new ReasonModel24();
		reasonModel5.SetSameBootMode(SameBootMode.SameBoot);
		reasonModel5.SetSuspendResumeMode(suspendResumeMode);
		reasonModel5.SetText(value);
		reasonModel5.SetTextString(text4);
		reasonModel5.SetText2(text);
		reasonModel5.SetText3(text5);
		reasonModel5.SetFlag(enabled: true);
		reasonModel5.SetFlagBoolean(flag3);
		reasonModel5.SetFlag2(flag2);
		reasonModel5.SetFlag3(flag2);
		reasonModel5.Reason = (flag2 ? "SameBootInterruptedSessionResumeRequired" : "SameBootSettled");
		return reasonModel5;
	}

	private static bool Validate(string value)
	{
		return !string.IsNullOrWhiteSpace(value);
	}
}
