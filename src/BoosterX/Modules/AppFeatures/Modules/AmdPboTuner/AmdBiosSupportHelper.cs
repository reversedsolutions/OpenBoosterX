using BoosterX.Core;

namespace BoosterX.Modules.AppFeatures.Modules.AmdPboTuner;

internal static class AmdBiosSupportHelper
{
	internal static ReasonModel25 ResolveReasonModel25(VersionModel17 versionModel17, bool flag, bool flag2, bool flag3)
	{
		if (!flag)
		{
			return CreateReasonModel25((State7)0, "AmdPboProductBiosNotSupported");
		}
		if (!flag2)
		{
			return CreateReasonModel25((State7)1, "AmdPboProductBiosMappingUnknown");
		}
		if (versionModel17 == null)
		{
			return CreateReasonModel25((State7)2, "AmdPboProductBiosProfileRequired");
		}
		if (!flag3)
		{
			return CreateReasonModel25((State7)3, "AmdPboProductBiosBackupRequired");
		}
		return CreateReasonModel25((State7)4, "AmdPboProductBiosReadyForVerifiedPipeline");
	}

	private static ReasonModel25 CreateReasonModel25(State7 state7, string text)
	{
		return new ReasonModel25
		{
			State = state7,
			Reason = text
		};
	}

	internal static CoreController14 ResolveCoreController14(CoreController coreController)
	{
		return AmdFirmwareRunnerNotAvailableHelper.ResolveCoreController14(coreController);
	}
}
