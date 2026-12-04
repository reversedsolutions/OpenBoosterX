using BoosterX.Core;
using BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.Protocol;
using LibreHardwareMonitor.PawnIo;

namespace BoosterX.Modules.Common.Utils.Hardware;

internal static class UnsupportedOnX3DHelper
{
	internal static bool TryGetValue(MatisseMode matisseMode, int count, out RyzenSmuCommandRequest ryzenSmuCommandRequest)
	{
		return HardwareSensorHelper.TryGetValue5(matisseMode, count, out ryzenSmuCommandRequest);
	}

	internal static bool TryGetValueMatisseMode(MatisseMode matisseMode, out MinimumModel minimumModel)
	{
		return HardwareSensorHelper.TryGetValue2(matisseMode, AmdPboControl.BoostOverride, out minimumModel);
	}

	internal static StateModel ResolveStateModel(MatisseMode matisseMode, int? count, bool flag2)
	{
		if (flag2)
		{
			StateModel stateModel = new StateModel();
			stateModel.SetMatisseMode(matisseMode);
			stateModel.SetInt32(count);
			stateModel.State = (State17)2;
			stateModel.SetText("UnsupportedOnX3D");
			return stateModel;
		}
		if (HardwareSensorHelper.TryGetValueMatisseMode(matisseMode, AmdPboControl.BoostOverride, out var stateModel2) && stateModel2.GetFlag6())
		{
			if (count.HasValue && TryGetValue(matisseMode, count.Value, out var ryzenSmuCommandRequest))
			{
				if (stateModel2.GetMinimumModel() == null)
				{
					return ResolveStateModelMatisseMode(matisseMode, count, stateModel2, ryzenSmuCommandRequest, (State17)0, "BlockedRangeUnknown");
				}
				if (!stateModel2.GetFlag3())
				{
					return ResolveStateModelMatisseMode(matisseMode, count, stateModel2, ryzenSmuCommandRequest, (State17)1, "BlockedNoQualifiedReadback");
				}
				return ResolveStateModelMatisseMode(matisseMode, count, stateModel2, ryzenSmuCommandRequest, (State17)0, "BlockedRangeUnknown");
			}
			return ResolveStateModelMatisseMode(matisseMode, count, stateModel2, null, (State17)4, "ValueEncodingUnsupported");
		}
		StateModel stateModel3 = new StateModel();
		stateModel3.SetMatisseMode(matisseMode);
		stateModel3.SetInt32(count);
		stateModel3.State = (State17)3;
		stateModel3.SetText("ProtocolUnknown");
		return stateModel3;
	}

	private static StateModel ResolveStateModelMatisseMode(MatisseMode matisseMode, int? count, StateModel7 stateModel7, RyzenSmuCommandRequest ryzenSmuCommandRequest, State17 state17, string text5)
	{
		StateModel stateModel8 = new StateModel();
		stateModel8.SetMatisseMode(matisseMode);
		stateModel8.SetInt32(count);
		stateModel8.SetRyzenSmuCommandRequest(ryzenSmuCommandRequest);
		stateModel8.SetUInt32(stateModel7.GetNullable3());
		stateModel8.SetMinimumModel(stateModel7.GetMinimumModel());
		stateModel8.SetFlag(stateModel7.GetFlag());
		stateModel8.SetFlagBoolean(stateModel7.GetFlag5());
		stateModel8.SetFlag2(stateModel7.GetFlag4());
		stateModel8.SetFlag3(stateModel7.GetFlag3());
		stateModel8.SetFlag4(enabled: false);
		stateModel8.State = state17;
		stateModel8.SetText(text5);
		return stateModel8;
	}
}
