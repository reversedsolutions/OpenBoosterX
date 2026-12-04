using BoosterX.Core;
using BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.Protocol;

namespace BoosterX.Modules.AppFeatures.Modules.AmdPboTuner;

internal static class AmdPboProductDesiredNotSetHelper
{
	internal static ReasonModel7 ResolveReasonModel7(AmdPboControl amdPboControl, long? count, long? count2, bool flag3, bool flag4)
	{
		bool hasValue;
		bool flag5 = (hasValue = count.HasValue) && count.Value != count2.GetValueOrDefault();
		bool flag6 = flag3 && hasValue && flag5 && flag4;
		string reason = null;
		if (!flag4)
		{
			reason = "AmdPboProductBlockRuntimeUnqualified";
		}
		else if (!hasValue)
		{
			reason = "AmdPboProductDesiredNotSet";
		}
		else if (!flag3)
		{
			reason = "AmdPboApplyNotSelected";
		}
		else if (!flag5)
		{
			reason = "AmdPboApplyUnchanged";
		}
		ReasonModel7 reasonModel = new ReasonModel7();
		reasonModel.SetAmdPboControl(amdPboControl);
		reasonModel.SetInt64(count);
		reasonModel.SetInt642(count2);
		reasonModel.SetFlag(flag3);
		reasonModel.SetFlagBoolean(flag5);
		reasonModel.SetFlag2(flag4);
		reasonModel.SetFlag3(flag6);
		reasonModel.Reason = reason;
		return reasonModel;
	}
}
