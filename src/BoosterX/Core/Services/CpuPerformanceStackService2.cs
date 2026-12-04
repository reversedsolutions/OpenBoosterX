using System;
using System.Collections.Generic;
using System.Globalization;
using System.Management;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Win32;

namespace BoosterX.Core;

internal sealed class CpuPerformanceStackService2 : ICpuCapabilitiesSection
{
	[SpecialName]
	public string GetText()
	{
		return "oem-firmware";
	}

	string ICpuCapabilitiesSection.GetText()
	{

		return this.GetText();
	}

	[SpecialName]
	public LocalizedText GetLocalizedText()
	{
		return LocalizedText.Create("CpuStackSectionOemFirmware", Array.Empty<object>());
	}

	LocalizedText ICpuCapabilitiesSection.GetLocalizedText()
	{

		return this.GetLocalizedText();
	}

	[SpecialName]
	public LocalizedText GetLocalizedText2()
	{
		return LocalizedText.Create("CpuStackSectionOemFirmwareDescription", Array.Empty<object>());
	}

	LocalizedText ICpuCapabilitiesSection.GetLocalizedText2()
	{

		return this.GetLocalizedText2();
	}

	public Task<TitleModel8> ResolveTitleModel8Async(ManufacturerModelManager manufacturerModelManager, CancellationToken cancellationToken)
	{
		return Task.Run(() => ResolveTitleModel8(cancellationToken), cancellationToken);
	}

	Task<TitleModel8> ICpuCapabilitiesSection.ResolveTitleModel8Async(ManufacturerModelManager manufacturerModelManager, CancellationToken cancellationToken)
	{

		return this.ResolveTitleModel8Async(manufacturerModelManager, cancellationToken);
	}

	private TitleModel8 ResolveTitleModel8(CancellationToken cancellationToken)
	{
		cancellationToken.ThrowIfCancellationRequested();
		Dictionary<string, string> map = QueryWmi("SELECT Manufacturer, Model FROM Win32_ComputerSystem", new string[2] { "Manufacturer", "Model" });
		cancellationToken.ThrowIfCancellationRequested();
		Dictionary<string, string> dictionary = QueryWmi("SELECT Manufacturer, SMBIOSBIOSVersion, ReleaseDate FROM Win32_BIOS", new string[3] { "Manufacturer", "SMBIOSBIOSVersion", "ReleaseDate" });
		ReadRegistryValue(map, dictionary);
		List<TitleModel15> items = new List<TitleModel15>(5)
		{
			ResolveTitleModel15("oem.manufacturer", "CpuStackSystemManufacturer", FormatTextReadOnlyDictionary(map, "Manufacturer")),
			ResolveTitleModel15("oem.model", "CpuStackSystemModel", FormatTextReadOnlyDictionary(map, "Model")),
			ResolveTitleModel15("oem.bios-manufacturer", "CpuStackBiosManufacturer", FormatTextReadOnlyDictionary(dictionary, "Manufacturer")),
			ResolveTitleModel15("oem.bios-version", "CpuStackBiosVersion", FormatTextReadOnlyDictionary(dictionary, "SMBIOSBIOSVersion")),
			ResolveTitleModel15("oem.bios-date", "CpuStackBiosDate", FormatTextString(FormatTextReadOnlyDictionary(dictionary, "ReleaseDate")))
		};
		return new TitleModel8(GetText(), GetLocalizedText(), GetLocalizedText2(), items);
	}

	private static TitleModel15 ResolveTitleModel15(string value, string text, string text2)
	{
		bool flag = !string.IsNullOrWhiteSpace(text2);
		LocalizedText localizedText = LocalizedText.Create(text, Array.Empty<object>());
		LocalizedText localizedText2 = (flag ? LocalizedText.CreateString(text2) : LocalizedText.Create("CpuStackUnknown", Array.Empty<object>()));
		CoreController2 coreController;
		if (!flag)
		{
			coreController = CoreController2.GetInstance();
		}
		else
		{
			bool? flag2 = true;
			coreController = new CoreController2(null, flag2);
		}
		return new TitleModel15(value, localizedText, localizedText2, null, coreController);
	}

	private static Dictionary<string, string> QueryWmi(string value, string[] values)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
		try
		{
			ManagementObjectSearcher managementObjectSearcher = new ManagementObjectSearcher("root\\CIMV2", value);
			try
			{
				using ManagementObjectCollection managementObjectCollection = managementObjectSearcher.Get();
				using ManagementObjectCollection.ManagementObjectEnumerator managementObjectEnumerator = managementObjectCollection.GetEnumerator();
				if (managementObjectEnumerator.MoveNext())
				{
					ManagementObject managementObject = (ManagementObject)managementObjectEnumerator.Current;
					using (managementObject)
					{
						foreach (string text in values)
						{
							dictionary[text] = managementObject[text]?.ToString()?.Trim();
						}
					}
				}
			}
			finally
			{
				((IDisposable)managementObjectSearcher).Dispose();
			}
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[CpuPerformanceStack] WMI query failed: " + value, exception);
		}
		return dictionary;
	}

	private static void ReadRegistryValue(IDictionary<string, string> map, IDictionary<string, string> map2)
	{
		try
		{
			using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("HARDWARE\\DESCRIPTION\\System\\BIOS", writable: false);
			ApplyDictionary(map, "Manufacturer", FormatText(registryKey?.GetValue("SystemManufacturer")));
			ApplyDictionary(map, "Model", FormatText(registryKey?.GetValue("SystemProductName")));
			ApplyDictionary(map2, "Manufacturer", FormatText(registryKey?.GetValue("BIOSVendor")));
			ApplyDictionary(map2, "SMBIOSBIOSVersion", FormatText(registryKey?.GetValue("BIOSVersion")));
			ApplyDictionary(map2, "ReleaseDate", FormatText(registryKey?.GetValue("BIOSReleaseDate")));
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[CpuPerformanceStack] OEM registry fallback failed", exception);
		}
	}

	private static void ApplyDictionary(IDictionary<string, string> map, string text, string text2)
	{
		if ((!map.TryGetValue(text, out var value) || string.IsNullOrWhiteSpace(value)) && !string.IsNullOrWhiteSpace(text2))
		{
			map[text] = text2;
		}
	}

	private static string FormatText(object value)
	{
		if (!(value is string text))
		{
			if (!(value is string[] value2))
			{
				return value?.ToString()?.Trim();
			}
			return string.Join("; ", value2);
		}
		return text.Trim();
	}

	private static string FormatTextReadOnlyDictionary(IReadOnlyDictionary<string, string> map, string text)
	{
		if (!map.TryGetValue(text, out var value))
		{
			return null;
		}
		return value;
	}

	private static string FormatTextString(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return null;
		}
		if (value.Length >= 15 && value[14] == '.')
		{
			try
			{
				return ManagementDateTimeConverter.ToDateTime(value).ToString("d", CultureInfo.CurrentCulture);
			}
			catch (Exception exception)
			{
				AppLogger.WarnString("[CpuPerformanceStack] Failed to parse BIOS date", exception);
				return value;
			}
		}
		return value;
	}
}
