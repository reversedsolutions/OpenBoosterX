using System;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using BoosterX.Modules.PcBenchmark;

namespace BoosterX.Core;

internal static class CpuDtoHelper
{
	private static readonly Regex _regex = new Regex("\\s+", RegexOptions.Compiled);

	private static readonly Regex _regex2 = new Regex("\\(R\\)|\\(TM\\)|®|™|\\bCPU\\b|\\bPROCESSOR\\b", RegexOptions.IgnoreCase | RegexOptions.Compiled | RegexOptions.CultureInvariant);

	internal static CpuDto ResolveCpuDto(OperatingSystemModel operatingSystemModel, bool flag, long? count2)
	{
		if (operatingSystemModel == null)
		{
			operatingSystemModel = new OperatingSystemModel();
		}
		string text = AZHelper.FormatText(operatingSystemModel.CpuModel);
		string text2 = FormatText(text);
		string text3 = NormalizeText(text);
		CoreController38 coreController = (flag ? PcBenchmarkHelper2.GetCoreController38() : null);
		if (!string.IsNullOrWhiteSpace(coreController?.GetText()))
		{
			text2 = coreController.GetText();
		}
		string text4 = ((coreController == null || string.IsNullOrWhiteSpace(text3)) ? null : string.Format(CultureInfo.InvariantCulture, "cpu:{0}:f{1:x}:m{2:x}:{3}", text2.ToLowerInvariant(), coreController.GetNumber(), coreController.GetNumber2(), text3.ToLowerInvariant()));
		ValueDto valueDto = new ValueDto
		{
			Value = text4,
			Resolved = (text4 != null),
			Resolution = ((text4 != null) ? "cpuid_vendor_family_model_and_normalized_sku" : (string.IsNullOrWhiteSpace(text3) ? "unresolved_missing_model" : "unresolved_cpuid_unavailable"))
		};
		SchemaVersionDto3 runtimeEnvironment = operatingSystemModel.RuntimeEnvironment;
		string text5 = (((runtimeEnvironment != null && runtimeEnvironment.IsEnabled) || !operatingSystemModel.GpuVendorId.HasValue || !operatingSystemModel.GpuDeviceId.HasValue) ? null : string.Format(CultureInfo.InvariantCulture, "pci:{0:x4}:{1:x4}", operatingSystemModel.GpuVendorId.Value, operatingSystemModel.GpuDeviceId.Value));
		ValueDto valueDto2 = new ValueDto
		{
			Value = text5,
			Resolved = (text5 != null),
			Resolution = ((text5 == null) ? "unresolved_missing_pci_identity" : "pci_vendor_device")
		};
		CoreController25 coreController2 = (flag ? PcBenchmarkHelper2.QueryWmi() : null);
		ProductModel2 productModel = (flag ? PcBenchmarkHelper2.ReadRegistryValue() : null);
		return new CpuDto
		{
			Cpu = new VendorDto
			{
				Vendor = text2,
				DisplayName = text,
				NormalizedModel = text3,
				Family = coreController?.GetNumber(),
				Model = coreController?.GetNumber2(),
				Stepping = coreController?.GetNumber3(),
				PhysicalCores = operatingSystemModel.PhysicalCores,
				LogicalProcessors = operatingSystemModel.LogicalProcessors,
				Architecture = RuntimeInformation.ProcessArchitecture.ToString(),
				CanonicalKey = valueDto
			},
			Gpu = new VendorDto2
			{
				Vendor = FormatTextInt32(operatingSystemModel.GpuVendorId),
				DisplayName = AZHelper.FormatText(operatingSystemModel.GpuAdapterName),
				PciVendorId = operatingSystemModel.GpuVendorId,
				PciDeviceId = operatingSystemModel.GpuDeviceId,
				PciSubsystemId = null,
				VramBytes = operatingSystemModel.VramBytes,
				Driver = AZHelper.FormatText(operatingSystemModel.DriverVersion),
				CanonicalKey = valueDto2
			},
			Memory = new TotalInstalledBytesDto
			{
				TotalInstalledBytes = (count2 ?? operatingSystemModel.RamBytes),
				DdrGeneration = coreController2?.GetText(),
				ConfiguredSpeedBucket = coreController2?.GetText2(),
				ModuleCount = coreController2?.GetNumber()
			},
			OperatingSystem = new DisplayNameDto
			{
				RuntimeEnvironment = operatingSystemModel.RuntimeEnvironment,
				DisplayName = AZHelper.FormatText(operatingSystemModel.OperatingSystem),
				Build = productModel?.GetText2(),
				Architecture = RuntimeInformation.OSArchitecture.ToString(),
				Product = productModel?.Product,
				Edition = productModel?.GetText(),
				DisplayVersion = productModel?.DisplayVersion,
				FormFactor = productModel?.GetText3()
			},
			SameHardwareKey = new ValueDto
			{
				Value = ((text4 == null || text5 == null) ? null : (text4 + "+" + text5)),
				Resolved = (valueDto.Resolved && valueDto2.Resolved),
				Resolution = ((!valueDto.Resolved || !valueDto2.Resolved) ? "unresolved_component_key" : "cpu_and_gpu_resolved")
			}
		};
	}

	internal static bool Matches(ValueDto valueDto, ValueDto valueDto2)
	{
		if (valueDto != null && valueDto.Resolved && valueDto2 != null && valueDto2.Resolved)
		{
			return string.Equals(valueDto.Value, valueDto2.Value, StringComparison.OrdinalIgnoreCase);
		}
		return false;
	}

	private static string NormalizeText(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return null;
		}
		return _regex.Replace(_regex2.Replace(value, " "), " ").Trim().ToUpperInvariant();
	}

	private static string FormatText(string value)
	{
		if (value != null && value.IndexOf("AMD", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			return "AMD";
		}
		if (value != null && value.IndexOf("Intel", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			return "Intel";
		}
		return "Unknown";
	}

	private static string FormatTextInt32(int? value)
	{
		switch (value)
		{
		case 4098:
		case 4130:
			return "AMD";
		case 32902:
			return "Intel";
		case 4318:
			return "NVIDIA";
		default:
			return "Unknown";
		}
	}
}
