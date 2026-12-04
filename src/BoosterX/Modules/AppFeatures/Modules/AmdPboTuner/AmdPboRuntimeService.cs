using System;
using BoosterX.Core;
using BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.Protocol;
using BoosterX.Modules.Common.Utils.Hardware;
using LibreHardwareMonitor.PawnIo;

namespace BoosterX.Modules.AppFeatures.Modules.AmdPboTuner;

internal sealed class AmdPboRuntimeService
{
	private readonly Func<CSummitCPUMode, AmdPboControl, uint, DetailModel2> _selector;

	internal AmdPboRuntimeService(Func<CSummitCPUMode, AmdPboControl, uint, DetailModel2> selector = null)
	{
		_selector = selector;
	}

	internal DetailModel2 ResolveDetailModel2(CSummitCPUMode cSummitCPUMode, AmdPboControl amdPboControl, uint count2, uint count3)
	{
		if (_selector != null)
		{
			return _selector(cSummitCPUMode, amdPboControl, count2);
		}
		switch (amdPboControl)
		{
		case AmdPboControl.Ppt:
		case AmdPboControl.Tdc:
		case AmdPboControl.Edc:
			return ResolveDetailModel23(cSummitCPUMode, amdPboControl, count2);
		default:
			return DetailModel2.Create(amdPboControl);
		case AmdPboControl.Scalar:
			return ResolveDetailModel2CSummitCPUMode(cSummitCPUMode, count2);
		case AmdPboControl.BoostOverride:
			return ResolveDetailModel22(cSummitCPUMode, count2, count3);
		}
	}

	private static DetailModel2 ResolveDetailModel2CSummitCPUMode(CSummitCPUMode cSummitCPUMode, uint count)
	{
		uint? num = ResolveUInt32(cSummitCPUMode, AmdPboControl.Scalar, 0u);
		if (!num.HasValue)
		{
			return DetailModel2.CreateAmdPboControl(AmdPboControl.Scalar, "ScalarGetterUnreadable");
		}
		bool flag = UInt32Helper5.IsValidUInt32(count, num.Value, 1f);
		DetailModel2 detailModel = new DetailModel2();
		detailModel.SetAmdPboControl(AmdPboControl.Scalar);
		detailModel.SetNotApplicableMode2(flag ? NotApplicableMode2.Observed : NotApplicableMode2.Mismatch);
		detailModel.SetUInt32(count);
		detailModel.SetUInt322(num.Value);
		detailModel.SetDouble(UInt32Helper5.TryGetValueUInt32(num.Value, out var amount) ? new double?(amount) : null);
		detailModel.Detail = UInt32Helper5.FormatText(count, num.Value);
		detailModel.SetText(FormatText(cSummitCPUMode, AmdPboControl.Scalar, "float32"));
		return detailModel;
	}

	private static DetailModel2 ResolveDetailModel22(CSummitCPUMode cSummitCPUMode, uint count, uint count2)
	{
		uint? num = ResolveUInt32(cSummitCPUMode, AmdPboControl.BoostOverride, 1u);
		if (!num.HasValue)
		{
			return DetailModel2.CreateAmdPboControl(AmdPboControl.BoostOverride, "BoostGetterUnreadable");
		}
		bool flag;
		uint count3;
		bool flag2 = (flag = UInt32Helper4.TryGetValue(num.Value, out count3)) && count3 == count;
		DetailModel2 detailModel = new DetailModel2();
		detailModel.SetAmdPboControl(AmdPboControl.BoostOverride);
		detailModel.SetNotApplicableMode2(flag2 ? NotApplicableMode2.Observed : NotApplicableMode2.Mismatch);
		detailModel.SetUInt32(count);
		detailModel.SetUInt322(num.Value);
		detailModel.SetDouble(flag ? new double?(count3) : null);
		detailModel.Detail = UInt32Helper4.FormatText(count2, count, flag ? count3 : 0u);
		detailModel.SetText(FormatText(cSummitCPUMode, AmdPboControl.BoostOverride, "absolute-u16"));
		return detailModel;
	}

	internal static bool TryGetValue(CSummitCPUMode cSummitCPUMode, out uint count)
	{
		count = 0u;
		uint? num = ResolveUInt32(cSummitCPUMode, AmdPboControl.BoostOverride, 1u);
		if (num.HasValue && UInt32Helper4.TryGetValue(num.Value, out var count2))
		{
			count = count2;
			return true;
		}
		return false;
	}

	private static uint? ResolveUInt32(CSummitCPUMode cSummitCPUMode, AmdPboControl amdPboControl, uint count2)
	{
		if (!TryGetValueCSummitCPUMode(cSummitCPUMode, amdPboControl, count2, out var ryzenSmuCommandRequest))
		{
			return null;
		}
		RyzenSmu ryzenSmu = null;
		try
		{
			ryzenSmu = new RyzenSmu();
			RyzenSmuCommandResult ryzenSmuCommandResult = ryzenSmu.ExecuteCommand(ryzenSmuCommandRequest);
			return (ryzenSmuCommandResult == null || !ryzenSmuCommandResult.Success || ryzenSmuCommandResult.OutputArguments.Count <= 0) ? null : new uint?(ryzenSmuCommandResult.OutputArguments[0]);
		}
		catch (Exception ex)
		{
			AppLogger.Debug($"[AmdPboRuntime] {amdPboControl} readback failed: {ex.GetType().Name}");
			return null;
		}
		finally
		{
			ryzenSmu?.Close();
		}
	}

	private static DetailModel2 ResolveDetailModel23(CSummitCPUMode cSummitCPUMode, AmdPboControl amdPboControl, uint count2)
	{
		if (BoosterX.Modules.Common.Utils.Hardware.HardwareSensorHelper.TryGetValueCSummitCPUMode(cSummitCPUMode, amdPboControl, out var stateModel) && stateModel.GetFlag11())
		{
			RyzenSmu ryzenSmu = null;
			try
			{
				ryzenSmu = new RyzenSmu();
				ryzenSmu.ResolvePmTable(out var version, out var _);
				if (CryptoHelper6.IsValidUInt32(version, cSummitCPUMode) && CryptoHelper6.TryGetValueCSummitCPUMode(cSummitCPUMode, version, out var versionModel))
				{
					return ResolveDetailModel2ValuesModel3(AmdPboRuntimeHelper.ResolveValuesModel3(versionModel, () => ryzenSmu.TryUpdatePmTable()?.Status, (int value3) => ryzenSmu.ReadPmTable(value3)), amdPboControl, count2);
				}
				return DetailModel2.CreateAmdPboControl(amdPboControl, "PmLayoutUnknownForClass");
			}
			catch (Exception ex)
			{
				AppLogger.Debug("[AmdPboRuntime] PM limit readback failed: " + ex.GetType().Name);
				return DetailModel2.CreateAmdPboControl(amdPboControl, "PmLimitUnreadable");
			}
			finally
			{
				ryzenSmu?.Close();
			}
		}
		return DetailModel2.Create(amdPboControl);
	}

	internal static DetailModel2 ResolveDetailModel2ValuesModel3(ValuesModel3 valuesModel3, AmdPboControl amdPboControl, uint count2)
	{
		PptLimitMode pptLimitMode = amdPboControl switch
		{
			AmdPboControl.Ppt => PptLimitMode.PptLimit, 
			AmdPboControl.Tdc => PptLimitMode.TdcLimit, 
			AmdPboControl.Edc => PptLimitMode.EdcLimit, 
			_ => throw new ArgumentOutOfRangeException("control"), 
		};
		float? num = valuesModel3?.ResolveSingle(pptLimitMode);
		if (num.HasValue && !float.IsNaN(num.Value) && !float.IsInfinity(num.Value) && !(num <= 0f) && !(num > 1000f))
		{
			DetailModel2 detailModel = new DetailModel2();
			detailModel.SetAmdPboControl(amdPboControl);
			detailModel.SetUInt32(count2);
			detailModel.SetDouble(num);
			detailModel.SetNotApplicableMode2((Math.Abs((double)num.Value - (double)count2 / 1000.0) <= 0.05) ? NotApplicableMode2.Observed : NotApplicableMode2.Mismatch);
			detailModel.SetText($"PMTV{valuesModel3.GetVersionModel6().Version:X8}/{valuesModel3.GetVersionModel6().FormatText(pptLimitMode)}");
			return detailModel;
		}
		return DetailModel2.CreateAmdPboControl(amdPboControl, "PmLimitInvalid");
	}

	internal static bool TryGetValueCSummitCPUMode(CSummitCPUMode cSummitCPUMode, AmdPboControl amdPboControl, uint count2, out RyzenSmuCommandRequest ryzenSmuCommandRequest)
	{
		ryzenSmuCommandRequest = null;
		bool flag = (uint)(amdPboControl - 4) <= 1u;
		if (flag && BoosterX.Modules.Common.Utils.Hardware.HardwareSensorHelper.TryGetValueCSummitCPUMode(cSummitCPUMode, amdPboControl, out var stateModel) && stateModel.GetNullable3().HasValue && stateModel.GetRsmuMode() == RsmuMode.Rsmu)
		{
			ryzenSmuCommandRequest = ((amdPboControl == AmdPboControl.Scalar) ? new RyzenSmuCommandRequest(RyzenSmuMailbox.Rsmu, stateModel.GetNullable3().Value) : new RyzenSmuCommandRequest(RyzenSmuMailbox.Rsmu, stateModel.GetNullable3().Value, count2));
			return true;
		}
		return false;
	}

	private static string FormatText(CSummitCPUMode cSummitCPUMode, AmdPboControl amdPboControl, string text2)
	{
		if (!BoosterX.Modules.Common.Utils.Hardware.HardwareSensorHelper.TryGetValueCSummitCPUMode(cSummitCPUMode, amdPboControl, out var stateModel))
		{
			return "GetterUnavailable";
		}
		return $"{stateModel.GetRsmuMode()}/0x{stateModel.GetNullable3():X2}/{text2}";
	}
}
