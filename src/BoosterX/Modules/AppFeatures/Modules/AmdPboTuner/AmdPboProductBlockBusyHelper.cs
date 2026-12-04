using System;
using System.Collections.Generic;
using System.Linq;
using BoosterX.Core;
using BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.Protocol;
using BoosterX.Modules.Common.Utils.Hardware;
using BoosterX.UI;

namespace BoosterX.Modules.AppFeatures.Modules.AmdPboTuner;

internal static class AmdPboProductBlockBusyHelper
{
	internal static IReadOnlyList<ControlModel2> ResolveControlModel2(CpuNameModel cpuNameModel, IReadOnlyList<CSummitCPUModeManager> items, uint? count2, bool flag3, string text4)
	{
		Dictionary<AmdPboControl, CSummitCPUModeManager> dictionary = (items ?? Array.Empty<CSummitCPUModeManager>()).ToDictionary((CSummitCPUModeManager cSummitCPUMode5) => cSummitCPUMode5.GetAmdPboControl());
		List<ControlModel2> list = new List<ControlModel2>();
		foreach (AmdPboControl value2 in Enum.GetValues(typeof(AmdPboControl)))
		{
			dictionary.TryGetValue(value2, out var value);
			list.Add(ResolveControlModel2CpuNameModel(cpuNameModel, value2, value, count2, flag3, text4));
		}
		return list;
	}

	internal static ControlModel2 ResolveControlModel2CpuNameModel(CpuNameModel cpuNameModel, AmdPboControl amdPboControl, CSummitCPUModeManager cSummitCPUModeManager, uint? count3, bool flag4, string text5)
	{
		int num;
		if (BoosterX.Modules.Common.Utils.Hardware.HardwareSensorHelper.TryGetValueCSummitCPUMode(cpuNameModel?.GetCSummitCPUMode2() ?? CSummitCPUMode.Unknown, amdPboControl, out var stateModel))
		{
			StateModel7 stateModel2 = stateModel;
			if (stateModel2 != null)
			{
				num = (stateModel2.GetFlag11() ? 1 : 0);
				goto IL_0027;
			}
		}
		num = 0;
		goto IL_0027;
		IL_0027:
		bool flag5 = (byte)num != 0;
		bool flag6 = num == 0 || AmdPboProductBlockRangeUnknownHelper.IsValidAmdPboControl(amdPboControl, AmdPboProductBlockRangeUnknownHelper.ResolveReasonModel14(cpuNameModel));
		MinimumModel2 minimumModel = ResolveMinimumModel2(amdPboControl, cpuNameModel, count3, flag6);
		bool flag7 = cSummitCPUModeManager?.GetFlag6() ?? false;
		string text6 = null;
		object obj;
		if (flag4)
		{
			text6 = text5 ?? "AmdPboProductBlockBusy";
		}
		else
		{
			if (!flag7)
			{
				if (cSummitCPUModeManager != null)
				{
					obj = cSummitCPUModeManager.GetText2();
					if (obj != null)
					{
						goto IL_0080;
					}
				}
				obj = "AmdPboProductBlockProtocolUnknown";
				goto IL_0080;
			}
			if (flag5 && !flag6)
			{
				text6 = "AmdPboTransferReadbackUnavailable";
			}
			else if (minimumModel == null)
			{
				text6 = ((amdPboControl == AmdPboControl.BoostOverride) ? "AmdPboTransferReadbackUnavailable" : "AmdPboProductBlockRangeUnknown");
			}
		}
		goto IL_00a5;
		IL_00a5:
		return new ControlModel2
		{
			Control = amdPboControl,
			ProductEnabled = flag7,
			TelemetryQualified = (cSummitCPUModeManager?.GetFlag5() ?? false),
			ReadbackRequired = flag5,
			ReadbackAvailable = flag6,
			BaselineMhz = ((amdPboControl == AmdPboControl.BoostOverride) ? count3 : null),
			Range = minimumModel,
			Editable = (text6 == null),
			Reason = text6
		};
		IL_0080:
		text6 = (string)obj;
		goto IL_00a5;
	}

	internal static MinimumModel2 ResolveMinimumModel2(AmdPboControl amdPboControl, CpuNameModel cpuNameModel, uint? count2, bool flag3)
	{
		CSummitCPUMode cSummitCPUMode = cpuNameModel?.GetCSummitCPUMode2() ?? CSummitCPUMode.Unknown;
		if (!BoosterX.Modules.Common.Utils.Hardware.HardwareSensorHelper.TryGetValueCSummitCPUMode(cSummitCPUMode, amdPboControl, out var stateModel))
		{
			return null;
		}
		SourceModel5 sourceModel;
		bool flag4;
		if ((uint)amdPboControl <= 2u)
		{
			uint count3 = amdPboControl switch
			{
				AmdPboControl.Tdc => 327682u, 
				AmdPboControl.Ppt => 327681u, 
				_ => 327683u, 
			};
			sourceModel = cpuNameModel?.GetUInt32Manager2()?.ResolveSourceModel5(count3);
			if (sourceModel != null)
			{
				int? nullable = cpuNameModel.GetUInt32Manager2().GetNullable();
				if (nullable.HasValue)
				{
					int valueOrDefault = nullable.GetValueOrDefault();
					if ((uint)(valueOrDefault - 6) <= 1u)
					{
						flag4 = true;
						goto IL_00ac;
					}
				}
				flag4 = false;
				goto IL_00ac;
			}
			if (cpuNameModel != null && (cpuNameModel.GetUInt32Manager2()?.GetReadOnlyList3()?.Any((ObjectIdModel objectIdModel8) => objectIdModel8.ObjectId == count3)).GetValueOrDefault())
			{
				return null;
			}
			switch (cSummitCPUMode)
			{
			default:
				flag4 = false;
				break;
			case CSummitCPUMode.CMatisseCPU:
			case CSummitCPUMode.CVermeerCPU:
			case CSummitCPUMode.CRaphaelCPU:
			case CSummitCPUMode.CGraniteCPU:
				flag4 = true;
				break;
			}
			bool flag5;
			if (!(flag5 = !flag4))
			{
				bool flag6;
				switch (cpuNameModel.GetNullable4())
				{
				case 0:
				case 2:
					flag6 = true;
					break;
				default:
					flag6 = false;
					break;
				}
				flag5 = !flag6;
			}
			if (flag5)
			{
				return null;
			}
		}
		if ((uint)(amdPboControl - 6) <= 1u)
		{
			if (!FamilyContractsHelper.CreateBoolean(cpuNameModel?.GetCSummitCPUMode2() ?? CSummitCPUMode.Unknown, (amdPboControl == AmdPboControl.CurveOptimizerAllCore) ? PptMode.CurveOptimizerAllCore : PptMode.CurveOptimizerPerCore, out var pptModeManager))
			{
				return null;
			}
			if (pptModeManager.GetNullable4().HasValue && pptModeManager.GetNullable5().HasValue)
			{
				return new MinimumModel2
				{
					Minimum = pptModeManager.GetNullable4().Value,
					Maximum = pptModeManager.GetNullable5().Value,
					Step = 1L
				};
			}
			SourceModel5 sourceModel2 = cpuNameModel?.GetUInt32Manager2()?.ResolveSourceModel5((pptModeManager.GetSourceModel5()?.GetNullable()).GetValueOrDefault());
			if (sourceModel2 != null && sourceModel2.Maximum <= 32768)
			{
				uint num = sourceModel2.Minimum.Value + (sourceModel2.Maximum.Value - sourceModel2.Minimum.Value) / sourceModel2.Step * sourceModel2.Step;
				return new MinimumModel2
				{
					Minimum = (int)(0 - num),
					Maximum = (int)(0 - sourceModel2.Minimum.Value),
					Step = (int)sourceModel2.Step
				};
			}
			return null;
		}
		if (amdPboControl == AmdPboControl.BoostOverride)
		{
			if (flag3 && BoosterX.Core.CpuNameModelHelper2.TryGetValueUInt32(count2.GetValueOrDefault(), out var count4, out var count5))
			{
				SourceModel5 sourceModel3 = cpuNameModel?.GetUInt32Manager2()?.ResolveSourceModel5(stateModel.GetNullable4().GetValueOrDefault());
				if (sourceModel3 == null)
				{
					return new MinimumModel2
					{
						Minimum = count4,
						Maximum = count5,
						Step = 1L,
						IsDelta = true,
						BaselineMhz = count2
					};
				}
				if (sourceModel3.Maximum > 65535)
				{
					return null;
				}
				long num2 = Math.Max(sourceModel3.Minimum.Value, count2.Value + count4);
				long num3 = Math.Min(sourceModel3.Maximum.Value, count2.Value + count5);
				num2 += (sourceModel3.Step - num2 % sourceModel3.Step) % sourceModel3.Step;
				num3 -= num3 % sourceModel3.Step;
				if (num2 > num3)
				{
					return null;
				}
				return new MinimumModel2
				{
					Minimum = num2 - count2.Value,
					Maximum = num3 - count2.Value,
					Step = sourceModel3.Step,
					IsDelta = true,
					BaselineMhz = count2
				};
			}
			return null;
		}
		if (!BoosterX.Modules.Common.Utils.Hardware.HardwareSensorHelper.TryGetValue(amdPboControl, out var minimumModel))
		{
			return null;
		}
		if (amdPboControl == AmdPboControl.Scalar && BoosterX.Modules.Common.Utils.Hardware.HardwareSensorHelper.TryGetValueCSummitCPUMode(cpuNameModel?.GetCSummitCPUMode2() ?? CSummitCPUMode.Unknown, amdPboControl, out var stateModel2) && stateModel2.GetDeclaredMode() == DeclaredMode.AodDescriptor)
		{
			minimumModel = stateModel2.GetMinimumModel() ?? minimumModel;
			long[] array = cpuNameModel?.GetUInt32Manager2()?.GetInt32().Where((int value2) => minimumModel.IsValidUInt32((uint)value2)).Select((Func<int, long>)((int value6) => value6))
				.ToArray();
			if (array != null && array.Length != 0)
			{
				return new MinimumModel2
				{
					Minimum = array[0],
					Maximum = array[array.Length - 1],
					Step = 1L,
					AllowedValues = array
				};
			}
			return null;
		}
		return new MinimumModel2
		{
			Minimum = minimumModel.Minimum,
			Maximum = minimumModel.Maximum,
			Step = minimumModel.Step
		};
		IL_00ac:
		if (!flag4)
		{
			return null;
		}
		return ResolveMinimumModel2SourceModel5(sourceModel);
	}

	private static MinimumModel2 ResolveMinimumModel2SourceModel5(SourceModel5 sourceModel5)
	{
		if (sourceModel5.GetFlag() && sourceModel5.Minimum.HasValue && sourceModel5.Maximum.HasValue && sourceModel5.Step != 0 && sourceModel5.Maximum.GetValueOrDefault() != uint.MaxValue)
		{
			long num = sourceModel5.Minimum.Value;
			int num2 = 0;
			for (; num == 0L || num % 1000L != 0L; num += sourceModel5.Step)
			{
				if (num2++ >= 1000)
				{
					break;
				}
			}
			if (num != 0L && num % 1000L == 0L && num <= sourceModel5.Maximum.Value)
			{
				long num3 = sourceModel5.Step;
				long num4 = 1000L;
				while (num4 != 0L)
				{
					long num5 = num3 % num4;
					num3 = num4;
					num4 = num5;
				}
				long num6 = sourceModel5.Step / num3;
				long num7 = sourceModel5.Maximum.Value / 1000;
				long num8 = num / 1000L;
				num7 = num8 + (num7 - num8) / num6 * num6;
				return new MinimumModel2
				{
					Minimum = num8,
					Maximum = num7,
					Step = num6
				};
			}
			return null;
		}
		return null;
	}
}
