using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using BoosterX.Modules.Common.Utils.Hardware.MemoryMsrReader;

namespace BoosterX.Core;

internal static class PcBenchmarkProfileCpuHelper
{
	internal static IReadOnlyList<TitleModel14> ResolveTitleModel14(SchemaVersionDto schemaVersionDto, Func<string, string> selector, bool flag2, SchemaVersionDto3 schemaVersionDto3)
	{
		if (schemaVersionDto == null)
		{
			return Array.Empty<TitleModel14>();
		}
		List<TitleModel14> list = new List<TitleModel14>();
		AddEntry(list, "cpu", selector("PcBenchmarkProfileCpu"), new IsHeadingModel[4]
		{
			CreateIsHeadingModel(selector, "PcBenchmarkProfileFieldName", schemaVersionDto.Cpu?.Name),
			CreateIsHeadingModel(selector, "PcBenchmarkProfileVendor", schemaVersionDto.Cpu?.Vendor),
			CreateIsHeadingModel(selector, "PcBenchmarkProfileCores", FormatText2(schemaVersionDto.Cpu?.PhysicalCores, schemaVersionDto.Cpu?.LogicalProcessors)),
			CreateIsHeadingModel(selector, "PcBenchmarkProfileClock", FormatTextDouble(((double?)schemaVersionDto.Cpu?.MaxClockMhz) ?? schemaVersionDto.Cpu?.EffectiveClockMhz))
		});
		if (schemaVersionDto.Gpus != null)
		{
			for (int i = 0; i < schemaVersionDto.Gpus.Count; i++)
			{
				NameModel18 nameModel = schemaVersionDto.Gpus[i];
				AddEntry(list, "gpu/" + i, selector("PcBenchmarkProfileGpu") + ((schemaVersionDto.Gpus.Count > 1) ? $" {i + 1}" : string.Empty), new IsHeadingModel[5]
				{
					CreateIsHeadingModel(selector, "PcBenchmarkProfileFieldName", PcBenchmarkRuntimeUnknownHelper.FormatText2(schemaVersionDto3, nameModel?.Name, selector)),
					CreateIsHeadingModel(selector, "PcBenchmarkProfileVram", FormatTextInt64(nameModel?.VramBytes)),
					CreateIsHeadingModel(selector, "PcBenchmarkProfileDriver", nameModel?.DriverVersion),
					CreateIsHeadingModel(selector, "PcBenchmarkProfileDriverRaw", nameModel?.DriverVersionRaw),
					CreateIsHeadingModel(selector, "PcBenchmarkProfilePcie", FormatText3(nameModel?.PcieLinkWidth, nameModel?.PcieLinkSpeedGtps))
				});
			}
		}
		AddEntry(list, "memory", selector("PcBenchmarkProfileMemory"), new IsHeadingModel[6]
		{
			CreateIsHeadingModel(selector, "PcBenchmarkProfileInstalledMemory", FormatTextInt64(schemaVersionDto.Memory?.GetInt64())),
			CreateIsHeadingModel(selector, "PcBenchmarkProfileOsVisibleMemory", FormatTextInt64(schemaVersionDto.Memory?.TotalBytes)),
			CreateIsHeadingModel(selector, "PcBenchmarkProfileGeneration", schemaVersionDto.Memory?.DdrGeneration),
			CreateIsHeadingModel(selector, "PcBenchmarkProfileModules", FormatTextInt32(schemaVersionDto.Memory?.ModuleCount)),
			CreateIsHeadingModel(selector, "PcBenchmarkProfileSpeed", FormatText4(schemaVersionDto.Memory?.ConfiguredSpeedMtps)),
			CreateIsHeadingModel(selector, "PcBenchmarkProfileTimings", FormatTextModelsModel(schemaVersionDto.Memory))
		});
		ActiveMemorySnapshot activeMemorySnapshot = schemaVersionDto.Memory?.ActiveTimings;
		if (activeMemorySnapshot != null)
		{
			List<IsHeadingModel> list2 = new List<IsHeadingModel>();
			foreach (ControllerDto item in activeMemorySnapshot.Channels ?? new List<ControllerDto>())
			{
				list2.Add(new IsHeadingModel($"memory/channel/{item.Controller}/{item.Channel}", string.Format(CultureInfo.CurrentCulture, selector("MemoryTimingsChannelFormat"), item.Controller, item.Channel), item.Validate() ? item.GetText() : selector("MemoryTimingsUnavailable")));
			}
			AddEntry(list, "memory-timings", selector("MemoryTimingsTitle"), list2.ToArray());
		}
		List<TitleModel14> items = list;
		string text = selector("PcBenchmarkRuntimeAndDrivers");
		IsHeadingModel isHeadingModel = CreateIsHeadingModel(selector, "PcBenchmarkRuntimeLabel", (schemaVersionDto3 == null) ? null : PcBenchmarkRuntimeUnknownHelper.FormatText(schemaVersionDto3, schemaVersionDto.Windows?.Product, selector));
		string text2 = schemaVersionDto3?.CompatibilityLayer;
		bool flag3 = ((text2 == "wine" || text2 == "proton") ? true : false);
		AddEntry(items, "windows", text, new IsHeadingModel[6]
		{
			isHeadingModel,
			CreateIsHeadingModel(selector, flag3 ? "PcBenchmarkReportedWindows" : "PcBenchmarkProfileVersion", FormatText(new string[3]
			{
				schemaVersionDto.Windows?.Product,
				schemaVersionDto.Windows?.Edition,
				schemaVersionDto.Windows?.Version
			})),
			CreateIsHeadingModel(selector, "PcBenchmarkProfileBuild", FormatText6(schemaVersionDto.Windows?.Build, schemaVersionDto.Windows?.Ubr)),
			CreateIsHeadingModel(selector, "PcBenchmarkProfilePowerPlan", schemaVersionDto.Windows?.PowerPlan),
			CreateIsHeadingModel(selector, "PcBenchmarkProfileSecurityConfigured", FormatTextString(selector, schemaVersionDto.Windows?.Hags, schemaVersionDto.Windows?.Vbs, schemaVersionDto.Windows?.Hvci)),
			CreateIsHeadingModel(selector, "PcBenchmarkProfileSecurityRunning", (schemaVersionDto.Windows == null) ? null : FormatText(new string[2]
			{
				"VBS " + FormatText7(selector, schemaVersionDto.Windows.VbsRunning),
				"HVCI " + FormatText7(selector, schemaVersionDto.Windows.HvciRunning)
			}))
		});
		AddEntry(list, "motherboard", selector("PcBenchmarkProfileMotherboard"), new IsHeadingModel[3]
		{
			CreateIsHeadingModel(selector, "PcBenchmarkProfileModel", FormatText(new string[2]
			{
				schemaVersionDto.Motherboard?.Manufacturer,
				schemaVersionDto.Motherboard?.Model
			})),
			CreateIsHeadingModel(selector, "PcBenchmarkProfileChipset", schemaVersionDto.Motherboard?.Chipset),
			CreateIsHeadingModel(selector, "PcBenchmarkProfileBios", FormatText(new string[2]
			{
				schemaVersionDto.Motherboard?.BiosVersion,
				schemaVersionDto.Motherboard?.BiosDate
			}))
		});
		AddEntry(list, "display", selector("PcBenchmarkProfileDisplay"), new IsHeadingModel[3]
		{
			CreateIsHeadingModel(selector, "PcBenchmarkProfileResolution", FormatTextWidthModel(schemaVersionDto.Display)),
			CreateIsHeadingModel(selector, "PcBenchmarkProfileMonitors", FormatTextInt32(schemaVersionDto.Display?.MonitorCount)),
			CreateIsHeadingModel(selector, "PcBenchmarkProfileFeatures", FormatText8(selector, schemaVersionDto.Display?.Hdr, schemaVersionDto.Display?.Vrr))
		});
		AddEntry(list, "environment", selector("PcBenchmarkProfileEnvironment"), new IsHeadingModel[7]
		{
			CreateIsHeadingModel(selector, "PcBenchmarkProfileProcesses", FormatTextInt32(schemaVersionDto.BenchmarkEnvironment?.ProcessCount)),
			CreateIsHeadingModel(selector, "PcBenchmarkProfileBackgroundLoad", FormatText5(schemaVersionDto.BenchmarkEnvironment?.BackgroundCpuPercent)),
			CreateIsHeadingModel(selector, "PcBenchmarkProfileAvailableRam", FormatTextInt64(schemaVersionDto.BenchmarkEnvironment?.BackgroundRamBytes)),
			CreateIsHeadingModel(selector, "PcBenchmarkProfileTemperatures", FormatTextPresentationPathModel(schemaVersionDto.BenchmarkEnvironment)),
			CreateIsHeadingModel(selector, "PcBenchmarkProfileTelemetry", FormatText10(schemaVersionDto.BenchmarkEnvironment)),
			CreateIsHeadingModel(selector, "PcBenchmarkProfilePresentationPath", (!flag2) ? null : schemaVersionDto.BenchmarkEnvironment?.PresentationPath),
			CreateIsHeadingModel(selector, "PcBenchmarkProfilePresentMode", (!flag2) ? null : schemaVersionDto.BenchmarkEnvironment?.PresentMode)
		});
		AddEntry(list, "boosterx", selector("PcBenchmarkProfileBoosterX"), new IsHeadingModel[1] { CreateIsHeadingModel(selector, "PcBenchmarkProfileAppliedCount", FormatTextInt32(schemaVersionDto.BoosterXContext?.AppliedOptimizationCount)) });
		return list;
	}

	private static void AddEntry(List<TitleModel14> items, string text, string text2, IsHeadingModel[] isHeadingModelArray)
	{
		IsHeadingModel[] array = isHeadingModelArray.Where((IsHeadingModel isHeadingModel3) => isHeadingModel3 != null).ToArray();
		if (array.Length != 0)
		{
			items.Add(new TitleModel14(text, text2, array));
		}
	}

	private static IsHeadingModel CreateIsHeadingModel(Func<string, string> selector, string text, string text2)
	{
		if (!string.IsNullOrWhiteSpace(text2))
		{
			return new IsHeadingModel(text, selector(text), text2);
		}
		return null;
	}

	private static string FormatText(string[] values)
	{
		return string.Join(" · ", values.Where((string value4) => !string.IsNullOrWhiteSpace(value4)));
	}

	private static string FormatTextInt32(int? value)
	{
		return value?.ToString(CultureInfo.CurrentCulture);
	}

	private static string FormatText2(int? value, int? count)
	{
		if (value.HasValue && count.HasValue)
		{
			return $"{value} / {count}";
		}
		return FormatTextInt32(value ?? count);
	}

	private static string FormatText3(int? value, double? amount)
	{
		if (!value.HasValue && !amount.HasValue)
		{
			return null;
		}
		string[] obj = new string[5] { "x", null, null, null, null };
		object obj2;
		if (value.HasValue)
		{
			obj2 = value.GetValueOrDefault().ToString();
			if (obj2 != null)
			{
				goto IL_0048;
			}
		}
		obj2 = "?";
		goto IL_0048;
		IL_0081:
		object obj3;
		obj[3] = (string)obj3;
		obj[4] = " GT/s";
		return string.Concat(obj);
		IL_0048:
		obj[1] = (string)obj2;
		obj[2] = " · ";
		if (amount.HasValue)
		{
			obj3 = amount.GetValueOrDefault().ToString("0.##", CultureInfo.CurrentCulture);
			if (obj3 != null)
			{
				goto IL_0081;
			}
		}
		obj3 = "?";
		goto IL_0081;
	}

	private static string FormatTextDouble(double? value)
	{
		if (!value.HasValue)
		{
			return null;
		}
		return value.Value.ToString("0", CultureInfo.CurrentCulture) + " MHz";
	}

	private static string FormatText4(int? value)
	{
		if (!value.HasValue)
		{
			return null;
		}
		return value.Value.ToString(CultureInfo.CurrentCulture) + " MT/s";
	}

	private static string FormatText5(double? value)
	{
		if (!value.HasValue)
		{
			return null;
		}
		return value.Value.ToString("0.0", CultureInfo.CurrentCulture) + "%";
	}

	private static string FormatTextInt64(long? value)
	{
		if (value.HasValue && value.GetValueOrDefault() > 0L)
		{
			return ((double)value.Value / 1073741824.0).ToString("0.##", CultureInfo.CurrentCulture) + " GB";
		}
		return null;
	}

	private static string FormatText6(int? value, int? count)
	{
		if (!value.HasValue)
		{
			return null;
		}
		int? num = value;
		string text = num.ToString();
		string text2;
		if (!count.HasValue)
		{
			text2 = string.Empty;
		}
		else
		{
			num = count;
			text2 = "." + num;
		}
		return text + text2;
	}

	private static string FormatTextModelsModel(ModelsModel modelsModel)
	{
		if (modelsModel == null || !modelsModel.CasLatency.HasValue)
		{
			return null;
		}
		object[] obj = new object[4] { modelsModel.CasLatency, null, null, null };
		int? trcd = modelsModel.Trcd;
		object obj2;
		if (trcd.HasValue)
		{
			obj2 = trcd.GetValueOrDefault().ToString();
			if (obj2 != null)
			{
				goto IL_0061;
			}
		}
		obj2 = "?";
		goto IL_0061;
		IL_0061:
		obj[1] = obj2;
		trcd = modelsModel.Trp;
		object obj3;
		if (trcd.HasValue)
		{
			obj3 = trcd.GetValueOrDefault().ToString();
			if (obj3 != null)
			{
				goto IL_0090;
			}
		}
		obj3 = "?";
		goto IL_0090;
		IL_00bf:
		object obj4;
		obj[3] = obj4;
		return string.Format("CL{0}-{1}-{2}-{3}", obj);
		IL_0090:
		obj[2] = obj3;
		trcd = modelsModel.Tras;
		if (trcd.HasValue)
		{
			obj4 = trcd.GetValueOrDefault().ToString();
			if (obj4 != null)
			{
				goto IL_00bf;
			}
		}
		obj4 = "?";
		goto IL_00bf;
	}

	private static string FormatTextWidthModel(WidthModel widthModel)
	{
		if (widthModel != null && widthModel.Width.HasValue && widthModel.Height.HasValue)
		{
			return $"{widthModel.Width}×{widthModel.Height}" + (widthModel.RefreshRateHz.HasValue ? $" · {widthModel.RefreshRateHz:0.##} Hz" : string.Empty);
		}
		return null;
	}

	private static string FormatTextString(Func<string, string> selector, bool? flag, bool? flag2, bool? flag3)
	{
		return FormatText(new string[3]
		{
			FormatText9(selector, "HAGS", flag),
			FormatText9(selector, "VBS", flag2),
			FormatText9(selector, "HVCI", flag3)
		});
	}

	private static string FormatText7(Func<string, string> selector, bool? flag)
	{
		return selector((!flag.HasValue) ? "PcBenchmarkUnavailable" : (flag.Value ? "PcBenchmarkProfileEnabled" : "PcBenchmarkProfileDisabled"));
	}

	private static string FormatText8(Func<string, string> selector, bool? flag, bool? flag2)
	{
		return FormatText(new string[2]
		{
			FormatText9(selector, "HDR", flag),
			FormatText9(selector, "VRR", flag2)
		});
	}

	private static string FormatText9(Func<string, string> selector, string text, bool? flag2)
	{
		if (!flag2.HasValue)
		{
			return null;
		}
		return text + " " + selector(flag2.Value ? "PcBenchmarkProfileEnabled" : "PcBenchmarkProfileDisabled");
	}

	private static string FormatTextPresentationPathModel(PresentationPathModel presentationPathModel)
	{
		if (presentationPathModel != null)
		{
			return FormatText(new string[2]
			{
				presentationPathModel.CpuTemperatureC.HasValue ? $"CPU {presentationPathModel.CpuTemperatureC:0.#} °C" : null,
				presentationPathModel.GpuTemperatureC.HasValue ? $"GPU {presentationPathModel.GpuTemperatureC:0.#} °C" : null
			});
		}
		return null;
	}

	private static string FormatText10(PresentationPathModel presentationPathModel)
	{
		if (presentationPathModel != null)
		{
			return FormatText(new string[4]
			{
				presentationPathModel.CpuEffectiveClockMhz.HasValue ? $"CPU {presentationPathModel.CpuEffectiveClockMhz:0} MHz" : null,
				presentationPathModel.GpuClockMhz.HasValue ? $"GPU {presentationPathModel.GpuClockMhz:0} MHz" : null,
				presentationPathModel.CpuPackagePowerWatts.HasValue ? $"CPU {presentationPathModel.CpuPackagePowerWatts:0.#} W" : null,
				presentationPathModel.GpuBoardPowerWatts.HasValue ? $"GPU {presentationPathModel.GpuBoardPowerWatts:0.#} W" : null
			});
		}
		return null;
	}
}
