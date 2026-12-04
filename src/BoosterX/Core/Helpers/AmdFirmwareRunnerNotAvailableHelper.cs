namespace BoosterX.Core;

internal static class AmdFirmwareRunnerNotAvailableHelper
{
	internal static CoreController14 ResolveCoreController14(CoreController coreController)
	{
		if (coreController == null)
		{
			coreController = new CoreController();
		}
		CoreController42 coreController2 = coreController.GetCoreController42() ?? CoreController42.GetInstance();
		bool flag = coreController2.GetFlag() && coreController.GetFlag();
		string text = ((!coreController2.GetFlag()) ? "AmdFirmwareReadOptInRequired" : ((!coreController.GetFlag()) ? "AmdFirmwareRunnerNotAvailable" : string.Empty));
		bool flag2 = flag && coreController.GetFlag2() && coreController.GetFlag3();
		string text2 = ((!flag) ? text : ((!coreController.GetFlag2()) ? "AmdFirmwareSnapshotMissing" : ((!coreController.GetFlag3()) ? "AmdFirmwareMappingUnknown" : string.Empty)));
		string text3 = ((!flag2) ? text2 : ((!coreController2.GetFlag2()) ? "AmdFirmwareCommitOptInRequired" : ((!coreController.GetFlag8()) ? "AmdFirmwareExplicitActionRequired" : ((!coreController.GetFlag4()) ? "AmdFirmwareToolIntegrityUnverified" : ((coreController2.GetFlag3() && !coreController.GetFlag5()) ? "AmdFirmwareToolLicenseUnverified" : ((coreController2.GetFlag4() && !coreController.GetFlag6()) ? "AmdFirmwareBackupRequired" : ((!coreController2.GetFlag5() || coreController.GetFlag7()) ? string.Empty : "AmdFirmwareJournalUnavailable")))))));
		CoreController14 coreController3 = new CoreController14();
		coreController3.SetFlag(flag);
		coreController3.SetFlagBoolean(flag2);
		coreController3.SetFlag2(flag2 && text3.Length == 0);
		coreController3.SetText(text);
		coreController3.SetTextString(text2);
		coreController3.SetText2(text3);
		return coreController3;
	}
}
