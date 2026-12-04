using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Management;
using System.Threading;
using BoosterX.Internal.Json;
using BoosterX.Modules.AppFeatures.Modules.AmdPboTuner;
using BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.Profiles;
using BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.Protocol;
using BoosterX.Modules.Common.Utils.Hardware;
using BoosterX.UI;

namespace BoosterX.Core;

internal static class AutoCoPreviousHelper
{
	internal static string SerializeJson(BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.CpuNameModel cpuNameModel, NormalizedCoreIndexModelManager input1, SourceModel4 sourceModel4, string text3, PrimaryMode? primaryMode, int? count5)
	{
		if (AmdPboProductBlockRangeUnknownHelper.IsValidCpuNameModel(cpuNameModel) && input1 != null && input1.GetFlag())
		{
			bool flag = sourceModel4?.GetFlag2() ?? false;
			string cpu = CpuNameModelHelper.FormatText(cpuNameModel);
			string topology = CpuNameModelHelper.FormatTextNormalizedCoreIndexModelManager(input1);
			string text4 = cpuNameModel.GetText3();
			float? ppt = ResolveSingle(flag ? sourceModel4.GetNullable2() : null);
			float? tdc = ResolveSingle(flag ? sourceModel4.GetNullable3() : null);
			float? edc = ResolveSingle(flag ? sourceModel4.GetNullable() : null);
			float? thermal = ResolveSingle(flag ? sourceModel4.GetNullable4() : null);
			BoosterX.Modules.Common.Utils.Hardware.UInt32Manager uInt32Manager = cpuNameModel.GetUInt32Manager();
			float? scalar = ResolveSingle((uInt32Manager != null && uInt32Manager.GetNullable14().GetValueOrDefault()) ? cpuNameModel.GetUInt32Manager().GetNullable15() : null);
			BoosterX.Modules.Common.Utils.Hardware.UInt32Manager uInt32Manager2 = cpuNameModel.GetUInt32Manager();
			return JsonConvert.SerializeObject2(new
			{
				ContractVersion = "family-autoco-4",
				Algorithm = "AdaptiveVectorDescent-2",
				Cpu = cpu,
				Topology = topology,
				Protocol = text4,
				Ppt = ppt,
				Tdc = tdc,
				Edc = edc,
				Thermal = thermal,
				Scalar = scalar,
				BoostCeilingMhz = ((uInt32Manager2 != null && uInt32Manager2.GetNullable12().GetValueOrDefault()) ? cpuNameModel.GetUInt32Manager().GetNullable13() : null),
				Platform = (text3 ?? "Unavailable"),
				Agesa = "Unavailable",
				Bclk = "Unavailable",
				Expo = "Unavailable;ConfiguredMemoryClockRecorded",
				CurveShaper = ((cpuNameModel.GetCSummitCPUMode2() == CSummitCPUMode.CRaphaelCPU) ? "NotSupported" : "Unavailable"),
				StresserX = "9F5017A8F79430B85A8F534CB65061A93650583C5F42CC8909B5ABF9FE86637D",
				Worker = "1.2.1",
				Kernels = "ks3",
				Monitoring = new
				{
					Scope = (primaryMode ?? LibreHardwareService.GetPrimaryMode()).ToString(),
					IntervalMilliseconds = (count5 ?? LibreHardwareService.CalculateValue())
				}
			});
		}
		return null;
	}

	internal static string FormatText(NormalizedCoreIndexModelManager input, string text, string text2, CancellationToken cancellationToken)
	{
		cancellationToken.ThrowIfCancellationRequested();
		BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.CpuNameModel cpuNameModel = new AmdCompatibilityService().ResolveCpuNameModel(cancellationToken);
		SourceModel4 result = new BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.HardwareSensorService2().ResolveSourceModel4Async(cpuNameModel, AmdPboControl.Ppt, "AutoCoReadOnlyConditions", text, cancellationToken).GetAwaiter().GetResult();
		cancellationToken.ThrowIfCancellationRequested();
		return SerializeJson(cpuNameModel, input, result, text2, null, null);
	}

	internal static bool Matches(VersionModel17 versionModel17, string text, BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.CpuNameModel cpuNameModel, NormalizedCoreIndexModelManager input3)
	{
		VersionModel17 versionModel18 = versionModel17;
		bool flag;
		if (flag = versionModel18 != null && !versionModel18.SyntheticEvidence && versionModel17.CombinedValidated.GetValueOrDefault() && versionModel17.ValidatedUtc.HasValue && versionModel17.Confidence != "FunctionalSmokeOnly")
		{
			AmdWindowsValidationScope validationScope = versionModel17.ValidationScope;
			bool flag2 = (uint)(validationScope - 1) <= 1u;
			flag = flag2;
		}
		if (flag && !string.IsNullOrWhiteSpace(text) && Validate(text) && versionModel17.ExtensionData != null && versionModel17.ExtensionData.TryGetValue("AutoCoConditionsFingerprint", out var value) && versionModel17.ExtensionData.TryGetValue("AutoCoValidationContractVersion", out var value2) && value2.ToString() == 7.ToString() && versionModel17.ExtensionData.TryGetValue("AutoCoProbationValidated", out var value3) && value3.Compute3<bool>() && versionModel17.ExtensionData.TryGetValue("AutoCoResultState", out var value4) && value4.ToString() == "VectorValidated" && versionModel17.Confidence != "FastPreliminary" && value != null && value.Type == BoosterX.UI.ObjectMode.String && string.Equals(value?.Compute3<string>(), text, StringComparison.Ordinal) && AmdProfileValidator.Check(versionModel17, cpuNameModel, input3).GetFlag() && versionModel17.CurveOptimizer.Count == input3.GetReadOnlyList().Count)
		{
			return input3.GetReadOnlyList().All((NormalizedCoreIndexModel normalizedCore9) => versionModel17.CurveOptimizer.ContainsKey($"{normalizedCore9.CcdIndex}:{normalizedCore9.CoreIndexWithinCcd}"));
		}
		return false;
	}

	internal static bool Validate(string value)
	{
		try
		{
			JObject jObject = JObject.CreateString(value);
			JObject jObject2 = default(JObject);
			int num;
			if (jObject["ContractVersion"]?.ToString() == "family-autoco-4" && jObject["Algorithm"]?.ToString() == "AdaptiveVectorDescent-2")
			{
				jObject2 = jObject["Monitoring"] as JObject;
				num = ((jObject2 != null) ? 1 : 0);
			}
			else
			{
				num = 0;
			}
			bool flag = (byte)num != 0;
			if (num != 0)
			{
				bool flag2;
				switch (jObject2["Scope"]?.ToString())
				{
				default:
					flag2 = false;
					break;
				case "Primary":
				case "All":
				case "CpuOnly":
					flag2 = true;
					break;
				}
				flag = flag2;
			}
			int result;
			return flag && int.TryParse(jObject2["IntervalMilliseconds"]?.ToString(), out result) && result >= 100 && result <= 10000 && new string[14]
			{
				"Ppt", "Tdc", "Edc", "Thermal", "Scalar", "BoostCeilingMhz", "Agesa", "Bclk", "Expo", "CurveShaper",
				"Platform", "StresserX", "Worker", "Kernels"
			}.All((string value2) => !string.IsNullOrWhiteSpace(jObject[value2]?.ToString()) && jObject[value2].ToString().IndexOf("Unavailable", StringComparison.OrdinalIgnoreCase) < 0);
		}
		catch (BoosterXException3 boosterXException)
		{
			AppLogger.Debug("[AutoCoPrevious] Invalid condition fingerprint: " + boosterXException.GetType().Name);
			return false;
		}
	}

	internal static string GetText()
	{
		try
		{
			string text = QueryWmi("Win32_BIOS", new string[3] { "Manufacturer", "SMBIOSBIOSVersion", "ReleaseDate" });
			string text2 = QueryWmi("Win32_PhysicalMemory", new string[6] { "DeviceLocator", "Manufacturer", "PartNumber", "Capacity", "Speed", "ConfiguredClockSpeed" });
			return (string.IsNullOrEmpty(text) || string.IsNullOrEmpty(text2)) ? null : (text + "|RAM|" + text2);
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[AmdAutoCo] Read-only BIOS/RAM condition evidence unavailable", exception);
			return null;
		}
	}

	private static string QueryWmi(string value, string[] values)
	{
		ManagementObjectSearcher managementObjectSearcher = new ManagementObjectSearcher("SELECT " + string.Join(",", values) + " FROM " + value);
		try
		{
			managementObjectSearcher.Options.Timeout = TimeSpan.FromSeconds(3.0);
			using ManagementObjectCollection managementObjectCollection = managementObjectSearcher.Get();
			List<string> list = new List<string>();
			foreach (ManagementObject managementObject in managementObjectCollection)
			{
				using (managementObject)
				{
					list.Add(string.Join("|", values.Select(delegate(string value7)
					{
						string text = Convert.ToString(managementObject[value7], CultureInfo.InvariantCulture);
						object obj;
						if (text != null)
						{
							obj = text.Trim();
							if (obj != null)
							{
								goto IL_002c;
							}
						}
						obj = "Unavailable";
						goto IL_002c;
						IL_002c:
						return (string)obj;
					})));
				}
			}
			return string.Join(";", list.OrderBy((string value5) => value5, StringComparer.Ordinal));
		}
		finally
		{
			((IDisposable)managementObjectSearcher).Dispose();
		}
	}

	private static bool IsValidSingle(float? value)
	{
		if (value.HasValue && !float.IsNaN(value.Value))
		{
			return !float.IsInfinity(value.Value);
		}
		return false;
	}

	private static float? ResolveSingle(float? value)
	{
		if (!IsValidSingle(value))
		{
			return null;
		}
		return value;
	}
}
