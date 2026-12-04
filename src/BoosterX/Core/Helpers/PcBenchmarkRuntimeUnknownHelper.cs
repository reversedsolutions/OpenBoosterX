using System;
using System.Globalization;

namespace BoosterX.Core;

internal static class PcBenchmarkRuntimeUnknownHelper
{
	internal static string FormatText(SchemaVersionDto3 schemaVersionDto3, string text, Func<string, string> selector)
	{
		if (schemaVersionDto3 == null)
		{
			return text;
		}
		if (schemaVersionDto3.SchemaVersion != 1)
		{
			return selector("PcBenchmarkRuntimeUnknown");
		}
		string text2 = schemaVersionDto3.CompatibilityLayer switch
		{
			"none" => text, 
			"proton" => selector("PcBenchmarkPossiblyProton"), 
			"wine" => (schemaVersionDto3.CompatibilityConfidence == "detected") ? "Wine" : selector("PcBenchmarkPossiblyWine"), 
			_ => selector("PcBenchmarkRuntimeUnknown"), 
		};
		string compatibilityLayer = schemaVersionDto3.CompatibilityLayer;
		bool flag = ((compatibilityLayer == "wine" || compatibilityLayer == "proton") ? true : false);
		if (flag && !string.IsNullOrWhiteSpace(schemaVersionDto3.HostOs))
		{
			text2 = schemaVersionDto3.HostOs + " · " + text2;
		}
		string text3 = FormatTextSchemaVersionDto3(schemaVersionDto3, selector);
		if (!string.IsNullOrWhiteSpace(text3))
		{
			if (!string.IsNullOrWhiteSpace(text2))
			{
				return text2 + " · " + text3;
			}
			return text3;
		}
		return text2;
	}

	internal static string FormatTextSchemaVersionDto3(SchemaVersionDto3 schemaVersionDto3, Func<string, string> selector)
	{
		string text = schemaVersionDto3?.Virtualization switch
		{
			"xen" => "Xen", 
			"kvm" => "KVM", 
			"qemu" => "QEMU", 
			"vmware" => "VMware", 
			"hyper_v" => "Hyper-V VM", 
			"parallels" => "Parallels", 
			"virtualbox" => "VirtualBox", 
			"unknown_vm" => selector("PcBenchmarkVirtualMachine"), 
			"hypervisor" => selector("PcBenchmarkHypervisorDetected"), 
			_ => null, 
		};
		if (text != null && schemaVersionDto3.VirtualizationConfidence == "possible")
		{
			return string.Format(CultureInfo.CurrentCulture, selector("PcBenchmarkPossiblyFormat"), text);
		}
		return text;
	}

	internal static string FormatText2(SchemaVersionDto3 schemaVersionDto3, string text, Func<string, string> selector)
	{
		if (schemaVersionDto3 != null && schemaVersionDto3.IsEnabled)
		{
			return string.Format(CultureInfo.CurrentCulture, selector("PcBenchmarkReportedGpuFormat"), text ?? selector("PcBenchmarkUnavailable"));
		}
		return text;
	}
}
