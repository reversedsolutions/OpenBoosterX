using BoosterX.Core;
using BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.Protocol;
using LibreHardwareMonitor.PawnIo;

namespace BoosterX.Modules.Common.Utils.Hardware;

internal static class BlockedNoQualifiedReadbackHelper
{
	internal static bool TryGetValue(MatisseMode matisseMode, out MinimumModel minimumModel)
	{
		return HardwareSensorHelper.TryGetValue2(matisseMode, AmdPboControl.Scalar, out minimumModel);
	}

	internal static bool TryGetValueMatisseMode(MatisseMode matisseMode, uint count, out RyzenSmuCommandRequest ryzenSmuCommandRequest)
	{
		return HardwareSensorHelper.TryGetValue3(matisseMode, count, out ryzenSmuCommandRequest);
	}

	internal static bool TryGetValue2(MatisseMode matisseMode, uint count, out uint count2)
	{
		return HardwareSensorHelper.TryGetValue4(matisseMode, count, out count2);
	}

	internal static CurrentValueModel ResolveCurrentValueModel(MatisseMode matisseMode, uint? count)
	{
		if (HardwareSensorHelper.TryGetValueMatisseMode(matisseMode, AmdPboControl.Scalar, out var stateModel) && stateModel.GetFlag6())
		{
			if (!count.HasValue)
			{
				CurrentValueModel currentValueModel = new CurrentValueModel();
				currentValueModel.SetMatisseMode(matisseMode);
				currentValueModel.CurrentValue = count;
				currentValueModel.SetUInt322(stateModel.GetNullable3());
				currentValueModel.SetMinimumModel(stateModel.GetMinimumModel());
				currentValueModel.SetFlag(stateModel.GetFlag());
				currentValueModel.SetFlagBoolean(stateModel.GetFlag3());
				currentValueModel.SetFlag2(enabled: false);
				currentValueModel.State = ((!stateModel.GetFlag3()) ? ((State8)1) : ((State8)4));
				currentValueModel.SetText(stateModel.GetFlag3() ? "CurrentValueUnknown" : "BlockedNoQualifiedReadback");
				return currentValueModel;
			}
			if (stateModel.GetMinimumModel() != null && stateModel.GetMinimumModel().IsValidUInt32(count.Value))
			{
				uint? uInt = ResolveUInt32(stateModel.GetMinimumModel(), count.Value);
				if (uInt.HasValue && TryGetValueMatisseMode(matisseMode, uInt.Value, out var ryzenSmuCommandRequest))
				{
					if (!stateModel.GetFlag3())
					{
						CurrentValueModel currentValueModel2 = new CurrentValueModel();
						currentValueModel2.SetMatisseMode(matisseMode);
						currentValueModel2.CurrentValue = count;
						currentValueModel2.SetUInt32(uInt);
						currentValueModel2.SetRyzenSmuCommandRequest(ryzenSmuCommandRequest);
						currentValueModel2.SetUInt322(stateModel.GetNullable3());
						currentValueModel2.SetMinimumModel(stateModel.GetMinimumModel());
						currentValueModel2.SetFlag(stateModel.GetFlag());
						currentValueModel2.SetFlagBoolean(enabled: false);
						currentValueModel2.SetFlag2(enabled: false);
						currentValueModel2.State = (State8)1;
						currentValueModel2.SetText("BlockedNoQualifiedReadback");
						return currentValueModel2;
					}
					if (!stateModel.GetFlag())
					{
						CurrentValueModel currentValueModel3 = new CurrentValueModel();
						currentValueModel3.SetMatisseMode(matisseMode);
						currentValueModel3.CurrentValue = count;
						currentValueModel3.SetUInt32(uInt);
						currentValueModel3.SetRyzenSmuCommandRequest(ryzenSmuCommandRequest);
						currentValueModel3.SetUInt322(stateModel.GetNullable3());
						currentValueModel3.SetMinimumModel(stateModel.GetMinimumModel());
						currentValueModel3.SetFlag(enabled: false);
						currentValueModel3.SetFlagBoolean(enabled: true);
						currentValueModel3.SetFlag2(enabled: false);
						currentValueModel3.State = (State8)2;
						currentValueModel3.SetText("BlockedRangeUnknown");
						return currentValueModel3;
					}
					CurrentValueModel currentValueModel4 = new CurrentValueModel();
					currentValueModel4.SetMatisseMode(matisseMode);
					currentValueModel4.CurrentValue = count;
					currentValueModel4.SetUInt32(uInt);
					currentValueModel4.SetRyzenSmuCommandRequest(ryzenSmuCommandRequest);
					currentValueModel4.SetUInt322(stateModel.GetNullable3());
					currentValueModel4.SetMinimumModel(stateModel.GetMinimumModel());
					currentValueModel4.SetFlag(stateModel.GetFlag());
					currentValueModel4.SetFlagBoolean(enabled: true);
					currentValueModel4.SetFlag2(enabled: true);
					currentValueModel4.State = (State8)0;
					currentValueModel4.SetText(string.Empty);
					return currentValueModel4;
				}
				CurrentValueModel currentValueModel5 = new CurrentValueModel();
				currentValueModel5.SetMatisseMode(matisseMode);
				currentValueModel5.CurrentValue = count;
				currentValueModel5.SetUInt322(stateModel.GetNullable3());
				currentValueModel5.SetMinimumModel(stateModel.GetMinimumModel());
				currentValueModel5.SetFlag(stateModel.GetFlag());
				currentValueModel5.SetFlagBoolean(stateModel.GetFlag3());
				currentValueModel5.State = (State8)6;
				currentValueModel5.SetText("NoDistinctSupportedValue");
				return currentValueModel5;
			}
			CurrentValueModel currentValueModel6 = new CurrentValueModel();
			currentValueModel6.SetMatisseMode(matisseMode);
			currentValueModel6.CurrentValue = count;
			currentValueModel6.SetUInt322(stateModel.GetNullable3());
			currentValueModel6.SetMinimumModel(stateModel.GetMinimumModel());
			currentValueModel6.SetFlag(stateModel.GetFlag());
			currentValueModel6.SetFlagBoolean(stateModel.GetFlag3());
			currentValueModel6.State = (State8)5;
			currentValueModel6.SetText("ValueOutOfRange");
			return currentValueModel6;
		}
		CurrentValueModel currentValueModel7 = new CurrentValueModel();
		currentValueModel7.SetMatisseMode(matisseMode);
		currentValueModel7.CurrentValue = count;
		currentValueModel7.SetUInt322(stateModel?.GetNullable3());
		currentValueModel7.SetMinimumModel(stateModel?.GetMinimumModel());
		currentValueModel7.SetFlag(stateModel?.GetFlag() ?? false);
		currentValueModel7.SetFlagBoolean(stateModel?.GetFlag3() ?? false);
		currentValueModel7.State = (State8)3;
		currentValueModel7.SetText("ProtocolUnknown");
		return currentValueModel7;
	}

	private static uint? ResolveUInt32(MinimumModel minimumModel, uint count)
	{
		if (count < minimumModel.Maximum && count <= (uint)(-1 - (int)minimumModel.Step))
		{
			return count + minimumModel.Step;
		}
		if (count > minimumModel.Minimum && count >= minimumModel.Minimum + minimumModel.Step)
		{
			return count - minimumModel.Step;
		}
		return null;
	}
}
