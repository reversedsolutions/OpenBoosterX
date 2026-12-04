using System;
using BoosterX.Core;
using BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.Protocol;
using BoosterX.Modules.Common.Utils.Hardware;
using LibreHardwareMonitor.PawnIo;

namespace BoosterX.Modules.AppFeatures.Modules.AmdPboTuner;

internal static class CpuNameModelHelper2
{
	internal static string FormatText(CpuNameModel cpuNameModel)
	{
		if (cpuNameModel != null && cpuNameModel.GetFlag() && cpuNameModel.GetNullable().GetValueOrDefault() == 25 && cpuNameModel.GetNullable2().GetValueOrDefault() == 97)
		{
			if (cpuNameModel.GetNullable3().GetValueOrDefault() == 2)
			{
				int? nullable = cpuNameModel.GetNullable4();
				if (((nullable.GetValueOrDefault() == 0) & nullable.HasValue) && cpuNameModel.GetMatisseMode() == MatisseMode.Raphael && cpuNameModel.GetAm4V2Mode() == Am4V2Mode.Am5V1)
				{
					if (!string.IsNullOrWhiteSpace(cpuNameModel.CpuName) && cpuNameModel.CpuName.IndexOf("7800X3D", StringComparison.OrdinalIgnoreCase) >= 0)
					{
						if (cpuNameModel.GetUInt32Manager() != null && cpuNameModel.GetUInt32Manager().GetNullable().GetValueOrDefault() && cpuNameModel.GetUInt32Manager().GetNullable2().GetValueOrDefault() && cpuNameModel.GetUInt32Manager().GetNullable3().GetValueOrDefault())
						{
							RyzenSmuProbeStatus? nullable2 = cpuNameModel.GetUInt32Manager().GetNullable7();
							if (((nullable2.GetValueOrDefault() == RyzenSmuProbeStatus.Success) & nullable2.HasValue) && cpuNameModel.GetUInt32Manager().GetNullable4().GetValueOrDefault())
							{
								if (cpuNameModel.GetUInt32Manager().GetNullable6().GetValueOrDefault() != 72614912)
								{
									return "The SMU version does not match the qualified test target.";
								}
								return null;
							}
						}
						return "The PawnIO/RyzenSMU preflight is incomplete.";
					}
					return "Only the Ryzen 7 7800X3D qualification machine is allowed.";
				}
			}
			return "Only the qualified desktop Raphael stepping is allowed.";
		}
		return "Only AMD Family 19h Model 61h is allowed.";
	}

	internal static string FormatTextCpuNameModel(CpuNameModel cpuNameModel, bool flag, bool flag2, bool flag3)
	{
		if (!flag2)
		{
			return "Developer qualification is disabled in this build.";
		}
		if (!flag)
		{
			return "Explicit confirmation is required.";
		}
		if (flag3)
		{
			return "An unfinished qualification marker exists. Reboot before another test.";
		}
		string text = FormatText(cpuNameModel);
		if (text != null)
		{
			return text;
		}
		if (BoosterX.Modules.Common.Utils.Hardware.HardwareSensorHelper.TryGetValueAm4V2Mode(cpuNameModel.GetAm4V2Mode(), AmdPboControl.Ppt, out var stateModel) && stateModel.State == (State15)0 && stateModel.GetRsmuMode() == RsmuMode.Rsmu && stateModel.GetNullable().GetValueOrDefault() == 86 && stateModel.GetHardwareSensorResult() == (HardwareSensorResult)0 && stateModel.GetFlag7())
		{
			return null;
		}
		return "The Raphael PPT catalog entry does not match the qualified protocol.";
	}

	internal static bool TryGetValue(float? value, out uint count)
	{
		count = 0u;
		if (value.HasValue && !float.IsNaN(value.Value) && !float.IsInfinity(value.Value) && value.Value >= 65f)
		{
			uint num = (uint)Math.Floor((double)value.Value * 0.85);
			switch (num)
			{
			case 0u:
			case 1u:
			case 2u:
			case 3u:
			case 4u:
			case 5u:
			case 6u:
			case 7u:
			case 8u:
			case 9u:
			case 10u:
			case 11u:
			case 12u:
			case 13u:
			case 14u:
			case 15u:
			case 16u:
			case 17u:
			case 18u:
			case 19u:
			case 20u:
			case 21u:
			case 22u:
			case 23u:
			case 24u:
			case 25u:
			case 26u:
			case 27u:
			case 28u:
			case 29u:
			case 30u:
			case 31u:
			case 32u:
			case 33u:
			case 34u:
			case 35u:
			case 36u:
			case 37u:
			case 38u:
			case 39u:
			case 40u:
			case 41u:
			case 42u:
			case 43u:
			case 44u:
			case 45u:
			case 46u:
			case 47u:
			case 48u:
			case 49u:
			case 50u:
			case 51u:
			case 52u:
			case 53u:
			case 54u:
			case 55u:
			case 56u:
			case 57u:
			case 58u:
			case 59u:
				num = 60u;
				break;
			default:
				num = 100u;
				break;
			case 60u:
			case 61u:
			case 62u:
			case 63u:
			case 64u:
			case 65u:
			case 66u:
			case 67u:
			case 68u:
			case 69u:
			case 70u:
			case 71u:
			case 72u:
			case 73u:
			case 74u:
			case 75u:
			case 76u:
			case 77u:
			case 78u:
			case 79u:
			case 80u:
			case 81u:
			case 82u:
			case 83u:
			case 84u:
			case 85u:
			case 86u:
			case 87u:
			case 88u:
			case 89u:
			case 90u:
			case 91u:
			case 92u:
			case 93u:
			case 94u:
			case 95u:
			case 96u:
			case 97u:
			case 98u:
			case 99u:
			case 100u:
				break;
			}
			if ((float)(num + 5) > value.Value)
			{
				return false;
			}
			count = num;
			return true;
		}
		return false;
	}

	internal static bool IsValidSingle(float value, float? amount, uint count2)
	{
		if (amount.HasValue && !float.IsNaN(amount.Value) && !float.IsInfinity(amount.Value))
		{
			float num = Math.Max(3f, (float)count2 * 0.05f);
			if (value >= (float)(count2 + 5) && amount.Value <= (float)count2 + num)
			{
				return amount.Value <= value - 3f;
			}
			return false;
		}
		return false;
	}
}
