using System;
using BoosterX.Core;
using Microsoft.Win32;
using PIManagerX;

namespace BoosterX.Modules.PcBenchmark;

internal static class PcBenchmarkHelper
{
	internal static SchemaVersionDto3 ReadRegistryValue(bool enabled)
	{
		try
		{
			string version;
			string host;
			bool enabled2 = PManagerX.TryReadWineRuntime(out version, out host);
			using RegistryKey registryKey2 = Registry.CurrentUser.OpenSubKey("Software\\Wine");
			using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("HARDWARE\\DESCRIPTION\\System\\BIOS");
			string text = string.Join(" ", registryKey?.GetValue("SystemManufacturer"), registryKey?.GetValue("SystemProductName"), registryKey?.GetValue("BIOSVendor"));
			return ResolveSchemaVersionDto3(enabled2, registryKey2 != null || Validate("WINEPREFIX") || Validate("WINELOADERNOEXEC"), Validate("STEAM_COMPAT_DATA_PATH"), text, enabled, version, host);
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[PCBenchmark] Runtime environment detection is unavailable.", exception);
			return new SchemaVersionDto3();
		}
	}

	private static bool Validate(string value)
	{
		return !string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable(value));
	}

	internal static SchemaVersionDto3 ResolveSchemaVersionDto3(bool enabled, bool flag, bool flag2, string text3, bool flag4, string text5, string text6)
	{
		string text7 = ((!(enabled || flag)) ? "none" : (flag2 ? "proton" : "wine"));
		string text8 = FormatText(text3);
		SchemaVersionDto3 schemaVersionDto = new SchemaVersionDto3();
		schemaVersionDto.CompatibilityLayer = text7;
		schemaVersionDto.CompatibilityConfidence = ((text7 == "none") ? "detected" : ((!enabled || flag2) ? "possible" : "detected"));
		schemaVersionDto.Virtualization = text8 ?? (flag4 ? "hypervisor" : "not_detected");
		schemaVersionDto.VirtualizationConfidence = ((text8 != null) ? "possible" : "detected");
		schemaVersionDto.RuntimeVersion = (enabled ? IsAlphanumeric(text5) : null);
		SchemaVersionDto3 schemaVersionDto2 = schemaVersionDto;
		bool flag5;
		if (flag5 = enabled)
		{
			bool flag6;
			switch (text6)
			{
			default:
				flag6 = false;
				break;
			case "Linux":
			case "Darwin":
			case "FreeBSD":
				flag6 = true;
				break;
			}
			flag5 = flag6;
		}
		schemaVersionDto2.HostOs = (flag5 ? text6 : null);
		return schemaVersionDto;
	}

	private static string FormatText(string value)
	{
		string text = (value ?? string.Empty).ToLowerInvariant();
		if (text.Contains("vmware"))
		{
			return "vmware";
		}
		if (!text.Contains("virtualbox") && !text.Contains("innotek"))
		{
			if (text.Contains("kvm"))
			{
				return "kvm";
			}
			if (!text.Contains("qemu") && !text.Contains("bochs"))
			{
				if (text.Contains("xen"))
				{
					return "xen";
				}
				if (text.Contains("parallels"))
				{
					return "parallels";
				}
				if (text.Contains("microsoft") && text.Contains("virtual machine"))
				{
					return "hyper_v";
				}
				if (!text.Contains("virtual machine"))
				{
					return null;
				}
				return "unknown_vm";
			}
			return "qemu";
		}
		return "virtualbox";
	}

	private static string IsAlphanumeric(string value)
	{
		if (!string.IsNullOrWhiteSpace(value) && value.Length <= 80)
		{
			int num = 0;
			while (true)
			{
				if (num < value.Length)
				{
					char c = value[num];
					bool flag;
					if (!(flag = char.IsLetterOrDigit(c)))
					{
						bool flag2;
						switch (c)
						{
						default:
							flag2 = false;
							break;
						case ' ':
						case '(':
						case ')':
						case '-':
						case '.':
						case '_':
							flag2 = true;
							break;
						}
						flag = flag2;
					}
					if (!flag)
					{
						break;
					}
					num++;
					continue;
				}
				return value;
			}
			return null;
		}
		return null;
	}
}
