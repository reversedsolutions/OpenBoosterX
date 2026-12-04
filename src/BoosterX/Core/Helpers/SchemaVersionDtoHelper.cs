using System;
using System.Collections.Generic;
using System.Linq;
using BoosterX.Modules.Common.Utils.Hardware.MemoryMsrReader;

namespace BoosterX.Core;

internal static class SchemaVersionDtoHelper
{
	internal static SchemaVersionDto ResolveSchemaVersionDto(SchemaVersionDto schemaVersionDto, PublicAliasModel publicAliasModel)
	{
		if (schemaVersionDto != null && publicAliasModel != null && string.Equals(schemaVersionDto.SchemaVersion, "pcbx-system-profile-v1", StringComparison.Ordinal))
		{
			if (!publicAliasModel.GetFlag7() && !publicAliasModel.GetFlag8() && !publicAliasModel.GetFlag9() && !publicAliasModel.GetFlag10() && !publicAliasModel.GetFlag11() && !publicAliasModel.GetFlag12())
			{
				return null;
			}
			return new SchemaVersionDto
			{
				Cpu = (publicAliasModel.GetFlag12() ? ResolveNameModel15(schemaVersionDto.Cpu) : null),
				Gpus = ((publicAliasModel.GetFlag8() || publicAliasModel.GetFlag12()) ? ResolveNameModel18(schemaVersionDto.Gpus, publicAliasModel.GetFlag8(), publicAliasModel.GetFlag12()) : null),
				Memory = (publicAliasModel.GetFlag7() ? ResolveModelsModel(schemaVersionDto.Memory) : null),
				Windows = (publicAliasModel.GetFlag8() ? ResolveProductModel(schemaVersionDto.Windows) : null),
				Motherboard = (publicAliasModel.GetFlag9() ? ResolveManufacturerModel3(schemaVersionDto.Motherboard) : null),
				Display = (publicAliasModel.GetFlag10() ? ResolveWidthModel(schemaVersionDto.Display) : null),
				BenchmarkEnvironment = (publicAliasModel.GetFlag11() ? ResolvePresentationPathModel(schemaVersionDto.BenchmarkEnvironment) : null),
				BoosterXContext = (publicAliasModel.GetFlag12() ? ResolveCoreController16(schemaVersionDto.BoosterXContext) : null),
				CollectionMetadata = null
			};
		}
		return null;
	}

	private static NameModel15 ResolveNameModel15(NameModel15 nameModel15)
	{
		if (nameModel15 != null)
		{
			return new NameModel15
			{
				Name = FormatText(nameModel15.Name),
				Vendor = FormatText(nameModel15.Vendor),
				Family = ResolveInt32(nameModel15.Family, 0, 10000),
				Model = ResolveInt32(nameModel15.Model, 0, 10000),
				Stepping = ResolveInt32(nameModel15.Stepping, 0, 10000),
				PhysicalCores = ResolveInt32(nameModel15.PhysicalCores, 1, 1024),
				LogicalProcessors = ResolveInt32(nameModel15.LogicalProcessors, 1, 4096),
				PerformanceCores = ResolveInt32(nameModel15.PerformanceCores, 0, 1024),
				EfficiencyCores = ResolveInt32(nameModel15.EfficiencyCores, 0, 1024),
				SmtEnabled = nameModel15.SmtEnabled,
				NominalClockMhz = ResolveInt32(nameModel15.NominalClockMhz, 1, 20000),
				MaxClockMhz = ResolveInt32(nameModel15.MaxClockMhz, 1, 20000),
				EffectiveClockMhz = ResolveDouble(nameModel15.EffectiveClockMhz, 1.0, 20000.0),
				Microcode = FormatText(nameModel15.Microcode),
				Hypervisor = nameModel15.Hypervisor
			};
		}
		return null;
	}

	private static List<NameModel18> ResolveNameModel18(IReadOnlyList<NameModel18> items, bool flag, bool flag2)
	{
		return items?.Take(8).Select(delegate(NameModel18 nameModel182)
		{
			NameModel18 obj = new NameModel18
			{
				Name = FormatText(nameModel182.Name),
				VendorId = (flag2 ? ResolveInt32(nameModel182.VendorId, 0, 65535) : null),
				DeviceId = (flag2 ? ResolveInt32(nameModel182.DeviceId, 0, 65535) : null)
			};
			long? subsystemId;
			if (!flag2)
			{
				subsystemId = null;
			}
			else
			{
				long? subsystemId2 = nameModel182.SubsystemId;
				if (subsystemId2.HasValue)
				{
					long valueOrDefault = subsystemId2.GetValueOrDefault();
					if (valueOrDefault >= -2147483648L && valueOrDefault < 0L)
					{
						subsystemId = (uint)nameModel182.SubsystemId.Value;
						goto IL_00e2;
					}
				}
				subsystemId = ResolveInt64(nameModel182.SubsystemId, 0L, 4294967295L);
			}
			goto IL_00e2;
			IL_00e2:
			obj.SubsystemId = subsystemId;
			obj.VramBytes = (flag2 ? ResolveInt64(nameModel182.VramBytes, 1L, 1099511627776L) : null);
			obj.IsDiscrete = (flag2 ? nameModel182.IsDiscrete : null);
			obj.IsPrimary = (flag2 ? nameModel182.IsPrimary : null);
			obj.HybridGraphics = (flag2 ? nameModel182.HybridGraphics : null);
			obj.DriverVersion = (flag ? FormatText(nameModel182.DriverVersion) : null);
			obj.DriverVersionRaw = (flag2 ? FormatText(nameModel182.DriverVersionRaw) : null);
			obj.DriverProvider = (flag ? FormatText(nameModel182.DriverProvider) : null);
			obj.DriverBranch = (flag2 ? FormatText(nameModel182.DriverBranch) : null);
			obj.PcieLinkWidth = (flag2 ? ResolveInt32(nameModel182.PcieLinkWidth, 1, 32) : null);
			obj.PcieLinkSpeedGtps = (flag2 ? ResolveDouble(nameModel182.PcieLinkSpeedGtps, 0.1, 128.0) : null);
			obj.ResizableBar = (flag2 ? nameModel182.ResizableBar : null);
			obj.Hags = (flag ? nameModel182.Hags : null);
			obj.Vbios = (flag2 ? FormatText(nameModel182.Vbios) : null);
			return obj;
		}).ToList();
	}

	private static ModelsModel ResolveModelsModel(ModelsModel modelsModel)
	{
		if (modelsModel != null)
		{
			return new ModelsModel
			{
				ActiveTimings = ResolveActiveMemorySnapshot(modelsModel.ActiveTimings),
				TotalBytes = ResolveInt64(modelsModel.TotalBytes, 1L, 8796093022208L),
				DdrGeneration = FormatText(modelsModel.DdrGeneration),
				ModuleCount = ResolveInt32(modelsModel.ModuleCount, 1, 64),
				ModuleCapacitiesBytes = modelsModel.ModuleCapacitiesBytes?.Take(64).Select((long value5) => ResolveInt64(value5, 1L, 1099511627776L)).Where((long? value6) => value6.HasValue)
					.Select((long? value7) => value7.Value)
					.ToList(),
				ConfiguredSpeedMtps = ResolveInt32(modelsModel.ConfiguredSpeedMtps, 100, 20000),
				MemoryClockMhz = ResolveDouble(modelsModel.MemoryClockMhz, 50.0, 10000.0),
				ChannelMode = FormatText(modelsModel.ChannelMode),
				CasLatency = ResolveInt32(modelsModel.CasLatency, 1, 256),
				Trcd = ResolveInt32(modelsModel.Trcd, 1, 1024),
				Trp = ResolveInt32(modelsModel.Trp, 1, 1024),
				Tras = ResolveInt32(modelsModel.Tras, 1, 4096),
				Trc = ResolveInt32(modelsModel.Trc, 1, 4096),
				CommandRate = ResolveInt32(modelsModel.CommandRate, 1, 8),
				GearMode = FormatText(modelsModel.GearMode),
				XmpExpo = FormatText(modelsModel.XmpExpo),
				Manufacturers = ResolveString(modelsModel.Manufacturers),
				Models = ResolveString(modelsModel.Models),
				Ranks = modelsModel.Ranks?.Take(64).Where((int value8) => value8 >= 1 && value8 <= 8).ToList()
			};
		}
		return null;
	}

	private static ActiveMemorySnapshot ResolveActiveMemorySnapshot(ActiveMemorySnapshot activeMemorySnapshot)
	{
		List<ControllerDto> list = activeMemorySnapshot?.Channels?.Where((ControllerDto controllerDto9) => controllerDto9 != null && controllerDto9.Controller >= 0 && controllerDto9.Controller < 64 && controllerDto9.Channel >= 0 && controllerDto9.Channel < 64).Take(64).Select((ControllerDto controllerDto10) => new ControllerDto
		{
			Controller = controllerDto10.Controller,
			Channel = controllerDto10.Channel,
			Cl = ResolveInt32(controllerDto10.Cl, 1, 512),
			TrcdRd = ResolveInt32(controllerDto10.TrcdRd, 1, 2048),
			TrcdWr = ResolveInt32(controllerDto10.TrcdWr, 1, 2048),
			Trp = ResolveInt32(controllerDto10.Trp, 1, 2048),
			Tras = ResolveInt32(controllerDto10.Tras, 1, 4096),
			Trc = ResolveInt32(controllerDto10.Trc, 1, 8192),
			Trfc = ResolveInt32(controllerDto10.Trfc, 1, 65535),
			CommandRate = ResolveInt32(controllerDto10.CommandRate, 1, 16),
			GearDown = controllerDto10.GearDown,
			MemoryClockMhz = ResolveDouble(controllerDto10.MemoryClockMhz, 1.0, 10000.0),
			MemoryClockRatio = ResolveDouble(controllerDto10.MemoryClockRatio, 0.001, 1000.0)
		})
			.Where((ControllerDto controllerDto11) => controllerDto11.Validate())
			.ToList();
		if (list != null && list.Count > 0)
		{
			return new ActiveMemorySnapshot
			{
				ChannelsOnly = true,
				Channels = list
			};
		}
		return null;
	}

	private static ProductModel ResolveProductModel(ProductModel productModel)
	{
		if (productModel != null)
		{
			return new ProductModel
			{
				Product = FormatText(productModel.Product),
				Edition = FormatText(productModel.Edition),
				Version = FormatText(productModel.Version),
				Build = ResolveInt32(productModel.Build, 1, 100000),
				Ubr = ResolveInt32(productModel.Ubr, 0, 1000000),
				Vbs = productModel.Vbs,
				Hvci = productModel.Hvci,
				VbsRunning = productModel.VbsRunning,
				HvciRunning = productModel.HvciRunning,
				Hypervisor = productModel.Hypervisor,
				GameMode = productModel.GameMode,
				Hags = productModel.Hags,
				PowerPlan = FormatText(productModel.PowerPlan)
			};
		}
		return null;
	}

	private static ManufacturerModel3 ResolveManufacturerModel3(ManufacturerModel3 manufacturerModel3)
	{
		if (manufacturerModel3 != null)
		{
			return new ManufacturerModel3
			{
				Manufacturer = FormatText(manufacturerModel3.Manufacturer),
				Model = FormatText(manufacturerModel3.Model),
				Chipset = FormatText(manufacturerModel3.Chipset),
				BiosVersion = FormatText(manufacturerModel3.BiosVersion),
				BiosDate = FormatText(manufacturerModel3.BiosDate)
			};
		}
		return null;
	}

	private static WidthModel ResolveWidthModel(WidthModel widthModel)
	{
		if (widthModel != null)
		{
			return new WidthModel
			{
				Width = ResolveInt32(widthModel.Width, 320, 32768),
				Height = ResolveInt32(widthModel.Height, 200, 32768),
				RefreshRateHz = ResolveDouble(widthModel.RefreshRateHz, 1.0, 2000.0),
				MonitorCount = ResolveInt32(widthModel.MonitorCount, 1, 32),
				PrimaryDisplay = FormatText(widthModel.PrimaryDisplay),
				Hdr = widthModel.Hdr,
				Vrr = widthModel.Vrr
			};
		}
		return null;
	}

	private static PresentationPathModel ResolvePresentationPathModel(PresentationPathModel presentationPathModel)
	{
		if (presentationPathModel != null)
		{
			return new PresentationPathModel
			{
				BackgroundCpuPercent = ResolveDouble(presentationPathModel.BackgroundCpuPercent, 0.0, 100.0),
				BackgroundRamBytes = ResolveInt64(presentationPathModel.BackgroundRamBytes, 0L, 8796093022208L),
				ProcessCount = ResolveInt32(presentationPathModel.ProcessCount, 0, 100000),
				CpuTemperatureC = ResolveDouble(presentationPathModel.CpuTemperatureC, -50.0, 200.0),
				GpuTemperatureC = ResolveDouble(presentationPathModel.GpuTemperatureC, -50.0, 200.0),
				CpuEffectiveClockMhz = ResolveDouble(presentationPathModel.CpuEffectiveClockMhz, 0.0, 20000.0),
				GpuClockMhz = ResolveDouble(presentationPathModel.GpuClockMhz, 0.0, 10000.0),
				CpuPackagePowerWatts = ResolveDouble(presentationPathModel.CpuPackagePowerWatts, 0.0, 5000.0),
				GpuBoardPowerWatts = ResolveDouble(presentationPathModel.GpuBoardPowerWatts, 0.0, 5000.0),
				PresentMode = FormatText(presentationPathModel.PresentMode),
				PresentationPath = FormatText(presentationPathModel.PresentationPath)
			};
		}
		return null;
	}

	private static CoreController16 ResolveCoreController16(CoreController16 coreController16)
	{
		if (coreController16 != null)
		{
			return new CoreController16
			{
				OptimizationProfile = null,
				AppliedOptimizationCount = ResolveInt32(coreController16.AppliedOptimizationCount, 0, 100000)
			};
		}
		return null;
	}

	private static string FormatText(string value)
	{
		return AZHelper.FormatText(value);
	}

	private static List<string> ResolveString(IEnumerable<string> items)
	{
		return items?.Select(FormatText).Where((string value12) => value12 != null).Distinct(StringComparer.OrdinalIgnoreCase)
			.Take(64)
			.ToList();
	}

	private static int? ResolveInt32(int? value, int count, int count2)
	{
		if (value.HasValue && value.GetValueOrDefault() >= 0 && value >= count && value <= count2)
		{
			return value;
		}
		return null;
	}

	private static long? ResolveInt64(long? value, long count, long count2)
	{
		if (value >= count && value <= count2)
		{
			return value;
		}
		return null;
	}

	private static double? ResolveDouble(double? value, double amount, double amount2)
	{
		if (value.HasValue && !double.IsNaN(value.Value) && !double.IsInfinity(value.Value) && value.Value >= amount && !(value.Value > amount2))
		{
			return value;
		}
		return null;
	}
}
