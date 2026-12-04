using System;
using BoosterX.Core;
using BoosterX.UI;

namespace BoosterX.Modules.AppFeatures.Modules.AmdPboTuner;

internal static class CcdIndexHelper
{
	internal static bool TryGetValue(CSummitCPUMode cSummitCPUMode, MarginKind marginKind, int count2, int count3, int count4, SourceModel5 sourceModel5, out CommandModel4 commandModel4)
	{
		commandModel4 = null;
		bool flag = (uint)marginKind <= 1u;
		if (flag && count2 >= -32768 && count2 <= 32767)
		{
			PptMode pptMode = ((marginKind == (MarginKind)0) ? PptMode.CurveOptimizerAllCore : PptMode.CurveOptimizerPerCore);
			if (FamilyContractsHelper.CreateBoolean(cSummitCPUMode, pptMode, out var pptModeManager) && pptModeManager.GetNullable().HasValue && !pptModeManager.GetFlag2() && pptModeManager.GetRsmuMode() == RsmuMode.Rsmu)
			{
				int num;
				int num2;
				if (pptModeManager.GetNullable4().HasValue && pptModeManager.GetNullable5().HasValue)
				{
					num = pptModeManager.GetNullable4().Value;
					num2 = pptModeManager.GetNullable5().Value;
				}
				else
				{
					SourceModel5 sourceModel6 = pptModeManager.GetSourceModel5();
					if (sourceModel6 == null || sourceModel6.Source != DeclaredMode.AodDescriptor || sourceModel5 == null || !sourceModel5.GetFlag() || !sourceModel5.Minimum.HasValue || !sourceModel5.Maximum.HasValue || !(sourceModel5.Minimum <= sourceModel5.Maximum) || !(sourceModel5.Maximum <= 32768) || sourceModel5.Step == 0)
					{
						return false;
					}
					num = (int)(0 - sourceModel5.Maximum.Value);
					num2 = (int)(0 - sourceModel5.Minimum.Value);
					if (count2 > 0 || !sourceModel5.IsValidUInt32((uint)(-count2)))
					{
						return false;
					}
				}
				if (count2 >= num && count2 <= num2)
				{
					uint num3 = 0u;
					if (marginKind == (MarginKind)1)
					{
						flag = ((count3 < 0 || count3 > 15) ? true : false);
						bool flag2;
						if (!(flag2 = flag))
						{
							bool flag3 = ((count4 < 0 || count4 > 7) ? true : false);
							flag2 = flag3;
						}
						if (flag2 || (pptModeManager.GetFlag5() && count3 != 0) || (cSummitCPUMode == CSummitCPUMode.CStrixCPU && count3 > 1))
						{
							return false;
						}
						num3 = (uint)((count3 << 28) | (count4 << 20));
					}
					uint num4 = ((marginKind == (MarginKind)1 || pptModeManager.GetFlag4()) ? ((uint)(ushort)count2) : ((uint)(short)count2));
					CommandModel4 commandModel5 = new CommandModel4();
					commandModel5.SetCSummitCPUMode(cSummitCPUMode);
					Zen3ModeManager zen3ModeManager = new Zen3ModeManager();
					zen3ModeManager.SetZen3Mode((CSummitCPUModeManager4Helper.CalculateValue(cSummitCPUMode) >= 5) ? Zen3Mode.Zen5 : ((CSummitCPUModeManager4Helper.CalculateValue(cSummitCPUMode) == 4) ? Zen3Mode.Zen4 : Zen3Mode.Zen3));
					zen3ModeManager.SetMp1Mode(Mp1Mode.Rsmu);
					zen3ModeManager.SetNumber((marginKind == (MarginKind)0) ? pptModeManager.GetNullable().Value : 0u);
					zen3ModeManager.SetNumberUInt32((marginKind == (MarginKind)1) ? pptModeManager.GetNullable().Value : 0u);
					zen3ModeManager.SetNumberInt32(num);
					zen3ModeManager.SetNumber2(num2);
					zen3ModeManager.SetText("ExactDeviceClassReferenceDryRunOnly");
					commandModel5.SetZen3ModeManager(zen3ModeManager);
					commandModel5.SetMarginKind(marginKind);
					commandModel5.SetMp1Mode(Mp1Mode.Rsmu);
					commandModel5.Command = pptModeManager.GetNullable().Value;
					commandModel5.SetNumber(num3);
					commandModel5.SetNumberUInt32(num4);
					commandModel5.SetNumberInt32(1);
					commandModel5.SetUInt32(new BoosterX.Core.SingleItemReadOnlyList<uint>(num3 | num4));
					commandModel4 = commandModel5;
					return true;
				}
				return false;
			}
			return false;
		}
		return false;
	}

	internal static Zen3ModeManager ResolveZen3ModeManager(Zen3Mode zen3Mode)
	{
		switch (zen3Mode)
		{
		default:
			throw new ArgumentOutOfRangeException("family");
		case Zen3Mode.Zen4:
		case Zen3Mode.Zen5:
		{
			Zen3ModeManager zen3ModeManager2 = new Zen3ModeManager();
			zen3ModeManager2.SetZen3Mode(zen3Mode);
			zen3ModeManager2.SetMp1Mode(Mp1Mode.Rsmu);
			zen3ModeManager2.SetNumber(7u);
			zen3ModeManager2.SetNumberUInt32(6u);
			zen3ModeManager2.SetMp1Mode2(Mp1Mode.Mp1);
			zen3ModeManager2.SetUInt32(54u);
			zen3ModeManager2.SetUInt322(53u);
			zen3ModeManager2.SetNumberInt32(-50);
			zen3ModeManager2.SetNumber2(50);
			zen3ModeManager2.SetText((zen3Mode == Zen3Mode.Zen4) ? "RaphaelExactProtocolSourceQualifiedDryRunOnly" : "MailboxAndFieldWidthConflictDryRunOnly");
			return zen3ModeManager2;
		}
		case Zen3Mode.Zen3:
		{
			Zen3ModeManager zen3ModeManager = new Zen3ModeManager();
			zen3ModeManager.SetZen3Mode(zen3Mode);
			zen3ModeManager.SetMp1Mode(Mp1Mode.Mp1);
			zen3ModeManager.SetNumber(54u);
			zen3ModeManager.SetNumberUInt32(53u);
			zen3ModeManager.SetMp1Mode2(Mp1Mode.Rsmu);
			zen3ModeManager.SetUInt32(11u);
			zen3ModeManager.SetUInt322(10u);
			zen3ModeManager.SetNumberInt32(-30);
			zen3ModeManager.SetNumber2(30);
			zen3ModeManager.SetText("MultipleImplementationsDryRunOnly");
			return zen3ModeManager;
		}
		}
	}

	internal static CommandModel4 ResolveCommandModel4(MarginModel marginModel)
	{
		if (marginModel == null)
		{
			throw new ArgumentNullException("request");
		}
		Zen3ModeManager zen3ModeManager = ResolveZen3ModeManager(marginModel.GetZen3Mode());
		if (marginModel.Margin >= zen3ModeManager.GetNumber() && marginModel.Margin <= zen3ModeManager.GetNumber2())
		{
			uint num = ((marginModel.GetMarginKind() != 0) ? CalculateValue(marginModel) : 0u);
			uint num2 = ((marginModel.GetMarginKind() == (MarginKind)0) ? ((uint)(short)marginModel.Margin) : ((ushort)marginModel.Margin & 0xFFFFu));
			uint[] uInt = new uint[1] { num | num2 };
			CommandModel4 commandModel = new CommandModel4();
			commandModel.SetZen3ModeManager(zen3ModeManager);
			commandModel.SetMarginKind(marginModel.GetMarginKind());
			commandModel.SetMp1Mode(zen3ModeManager.GetMp1Mode());
			commandModel.Command = ((marginModel.GetMarginKind() == (MarginKind)0) ? zen3ModeManager.GetUInt32() : zen3ModeManager.GetUInt322());
			commandModel.SetNumber(num);
			commandModel.SetNumberUInt32(num2);
			commandModel.SetNumberInt32(1);
			commandModel.SetUInt32(uInt);
			return commandModel;
		}
		throw new ArgumentOutOfRangeException("Margin", $"{marginModel.GetZen3Mode()} Curve Optimizer margin must be between {zen3ModeManager.GetNumber()} and {zen3ModeManager.GetNumber2()}.");
	}

	private static uint CalculateValue(MarginModel marginModel)
	{
		if (marginModel.GetNullable().HasValue && marginModel.GetNullable3().HasValue)
		{
			int valueOrDefault = marginModel.GetNullable2().GetValueOrDefault();
			int value = marginModel.GetNullable().Value;
			if ((value < 0 || value > 15) ? true : false)
			{
				throw new ArgumentOutOfRangeException("CcdIndex");
			}
			if (valueOrDefault != 0)
			{
				throw new InvalidOperationException("Modern Zen3/Zen4/Zen5 dry-run supports only the source-proven CCX selector value 0.");
			}
			value = marginModel.GetNullable3().Value;
			if ((value < 0 || value > 7) ? true : false)
			{
				throw new ArgumentOutOfRangeException("SmuCoreSelector");
			}
			return (uint)((marginModel.GetNullable().Value << 28) | (valueOrDefault << 24) | (marginModel.GetNullable3().Value << 20));
		}
		throw new InvalidOperationException("Per-core Curve Optimizer requires a proven CCD and SMU core selector.");
	}
}
