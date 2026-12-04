using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Management;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using BoosterX.Internal.Json;
using BoosterX.Modules.AppFeatures.Modules.StoreX;
using BoosterX.Modules.Tweaking;
using BoosterX.Modules.Tweaking.Modules.Nvidia;
using BoosterX.UI;
using Microsoft.Win32;
using PIManagerX.Audio;

namespace BoosterX.Core;

internal sealed class BackupService2
{
	internal static List<TypeDto2> CreateTypeDto2(IEnumerable<IsEnabledModel2> items)
	{
		return items.SelectMany((IsEnabledModel2 isEnabledModel13) => isEnabledModel13.GetList().Select((KeyModel3 keyModel327) => new TypeDto2
		{
			Type = AutorunsMode.NetworkAdapter,
			Name = isEnabledModel13.Name + "|" + keyModel327.GetText().Replace("*", string.Empty),
			State = keyModel327.GetText2()
		})).ToList();
	}

	public static bool WriteRegistryValue(string value)
	{
		if (!ReadRegistryValue())
		{
			AppLogger.Info("[BackUp] Windows System Restore is disabled; restore point creation skipped");
			return false;
		}
		object obj = null;
		RegistryValueKind valueKind = RegistryValueKind.Unknown;
		bool flag = false;
		try
		{
			using (RegistryKey registryKey = Registry.LocalMachine.CreateSubKey("SOFTWARE\\Microsoft\\Windows NT\\CurrentVersion\\SystemRestore", writable: true))
			{
				if (registryKey == null)
				{
					AppLogger.Warn("[BackUp] Failed to open the System Restore registry key");
					return false;
				}
				obj = registryKey.GetValue("SystemRestorePointCreationFrequency", null, RegistryValueOptions.DoNotExpandEnvironmentNames);
				if (flag = obj != null)
				{
					valueKind = registryKey.GetValueKind("SystemRestorePointCreationFrequency");
				}
				registryKey.SetValue("SystemRestorePointCreationFrequency", 0, RegistryValueKind.DWord);
			}
			ManagementScope managementScope = new ManagementScope("\\\\.\\root\\default");
			managementScope.Connect();
			ManagementClass managementClass = new ManagementClass(managementScope, new ManagementPath("SystemRestore"), null);
			try
			{
				for (int i = 1; i <= 2; i++)
				{
					HashSet<uint> set = QueryWmi();
					using ManagementBaseObject managementBaseObject = managementClass.GetMethodParameters("CreateRestorePoint");
					managementBaseObject["Description"] = value;
					managementBaseObject["EventType"] = 100;
					managementBaseObject["RestorePointType"] = 12;
					using ManagementBaseObject managementBaseObject2 = managementClass.InvokeMethod("CreateRestorePoint", managementBaseObject, null);
					uint num2 = ((!(managementBaseObject2?["ReturnValue"] is uint num)) ? uint.MaxValue : num);
					if (num2 == 0 && QueryWmiString(value, set))
					{
						return true;
					}
					AppLogger.Warn((num2 == 0) ? $"[BackUp] Windows restore point {value} did not persist after VSS attempt {i}" : $"[BackUp] Windows restore point attempt {i} failed with code {num2}");
					if (i < 2)
					{
						AppLogger.Info("[BackUp] Retrying Windows restore point " + value);
						Thread.Sleep(2000);
					}
				}
				return false;
			}
			finally
			{
				((IDisposable)managementClass).Dispose();
			}
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[BackUp] Failed to create a Windows restore point", exception);
			return false;
		}
		finally
		{
			try
			{
				using RegistryKey registryKey2 = Registry.LocalMachine.CreateSubKey("SOFTWARE\\Microsoft\\Windows NT\\CurrentVersion\\SystemRestore", writable: true);
				if (registryKey2 != null)
				{
					if (flag)
					{
						registryKey2.SetValue("SystemRestorePointCreationFrequency", obj, valueKind);
					}
					else
					{
						registryKey2.DeleteValue("SystemRestorePointCreationFrequency", throwOnMissingValue: false);
					}
				}
			}
			catch (Exception exception2)
			{
				AppLogger.WarnString("[BackUp] Failed to restore SystemRestorePointCreationFrequency", exception2);
			}
		}
	}

	private static HashSet<uint> QueryWmi()
	{
		HashSet<uint> hashSet = new HashSet<uint>();
		ManagementObjectSearcher managementObjectSearcher = new ManagementObjectSearcher("\\\\.\\root\\default", "SELECT SequenceNumber FROM SystemRestore");
		try
		{
			foreach (ManagementObject item in managementObjectSearcher.Get())
			{
				using (item)
				{
					if (item["SequenceNumber"] != null)
					{
						hashSet.Add(Convert.ToUInt32(item["SequenceNumber"]));
					}
				}
			}
			return hashSet;
		}
		finally
		{
			((IDisposable)managementObjectSearcher).Dispose();
		}
	}

	private static bool QueryWmiString(string value, HashSet<uint> set)
	{
		DateTime dateTime = DateTime.UtcNow.AddSeconds(45.0);
		DateTime dateTime2 = DateTime.MinValue;
		uint? num = null;
		while (DateTime.UtcNow < dateTime)
		{
			try
			{
				ManagementObjectSearcher managementObjectSearcher = new ManagementObjectSearcher("\\\\.\\root\\default", "SELECT SequenceNumber, Description FROM SystemRestore");
				try
				{
					bool flag = false;
					foreach (ManagementObject item in managementObjectSearcher.Get())
					{
						using (item)
						{
							if (item["SequenceNumber"] == null)
							{
								continue;
							}
							uint num2 = Convert.ToUInt32(item["SequenceNumber"]);
							object obj = item["Description"];
							string text;
							if (obj != null)
							{
								text = obj.ToString();
								if (text != null)
								{
									goto IL_00b2;
								}
							}
							text = string.Empty;
							goto IL_00b2;
							IL_00b2:
							string a = text;
							if (num == num2)
							{
								flag = true;
							}
							if (!num.HasValue && !set.Contains(num2) && string.Equals(a, value, StringComparison.OrdinalIgnoreCase))
							{
								num = num2;
								flag = true;
								dateTime2 = DateTime.UtcNow.AddSeconds(12.0);
								AppLogger.Info($"[BackUp] Windows restore point {value} appeared as sequence {num2}; waiting for VSS completion");
							}
						}
					}
					if (num.HasValue)
					{
						if (!flag)
						{
							return false;
						}
						if (DateTime.UtcNow >= dateTime2)
						{
							return true;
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
				AppLogger.WarnString("[BackUp] Failed to verify the Windows restore point", exception);
			}
			Thread.Sleep(500);
		}
		return false;
	}

	private static bool ReadRegistryValue()
	{
		try
		{
			if (ReadRegistryValueString("VSS") || ReadRegistryValueString("swprv"))
			{
				return false;
			}
			string text = Path.GetPathRoot(Environment.SystemDirectory)?.TrimEnd('\\');
			if (string.IsNullOrEmpty(text))
			{
				return false;
			}
			string value = $"({char.ToUpperInvariant(text[0])}%3A)";
			using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\Windows NT\\CurrentVersion\\SPP\\Clients", writable: false);
			if (registryKey == null)
			{
				return false;
			}
			string[] valueNames = registryKey.GetValueNames();
			foreach (string name in valueNames)
			{
				object value2 = registryKey.GetValue(name);
				if (!(value2 is string text2) || text2.IndexOf(value, StringComparison.OrdinalIgnoreCase) < 0)
				{
					if (!(value2 is string[] array))
					{
						continue;
					}
					string[] array2 = array;
					foreach (string text3 in array2)
					{
						if (text3 != null && text3.IndexOf(value, StringComparison.OrdinalIgnoreCase) >= 0)
						{
							return true;
						}
					}
					continue;
				}
				return true;
			}
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[BackUp] Failed to check Windows System Restore state", exception);
		}
		return false;
	}

	private static bool ReadRegistryValueString(string value)
	{
		using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SYSTEM\\CurrentControlSet\\Services\\" + value, writable: false);
		return registryKey == null || Convert.ToInt32(registryKey.GetValue("Start", 4)) == 4;
	}

	internal static async Task<DateTimeManager3> GetDateTimeManager3Async()
	{
		List<TypeDto2> list = new List<TypeDto2>();
		try
		{
			List<TypeDto2>[] array = await Task.WhenAll<List<TypeDto2>>(Task.Run(() => TweaksResourceLoader.GetListAsync2()), BackupService3.GetListAsync2(), Task.Run(() => AutoRunsControllerService.GetListAsync2()), Task.Run(() => DeviceViewModelsModelHandler.GetListAsync()), Task.Run(() => SvchostService.ConfigureWindowsService2()), Task.Run(() => GetListAsync()));
			foreach (List<TypeDto2> list2 in array)
			{
				if (list2 != null)
				{
					list.AddRange(list2);
				}
			}
		}
		catch (Exception exception)
		{
			AppLogger.Error("[BackUp] Failed to collect restore profile data", exception);
			return null;
		}
		try
		{
			byte[] array2 = RegistryHelper2.ReadFile2();
			if (array2 != null)
			{
				GuidModel2 value = new GuidModel2
				{
					Name = RegistryHelper2.GetText(),
					Guid = RegistryHelper2.ReadRegistryValue(),
					Data = array2
				};
				list.Add(new TypeDto2
				{
					Type = AutorunsMode.Power,
					Name = "CurrentProfile",
					State = JsonConvert.SerializeObject2(value)
				});
			}
		}
		catch (Exception exception2)
		{
			AppLogger.LogError(exception2);
		}
		try
		{
			list.AddRange(CreateTypeDto2(await WmiQueryHelper5.CreateListAsync()));
		}
		catch (Exception exception3)
		{
			AppLogger.LogError(exception3);
		}
		try
		{
			foreach (AudioEndpointInfo item in (await AudioService3.GetInstance().ResolveReadOnlyListAsync(enabled: false)).Where((AudioEndpointInfo audioEndpointI19) => !string.IsNullOrWhiteSpace(audioEndpointI19.Id)))
			{
				EndpointIdModel value2 = EndpointIdModel.Create(item);
				list.Add(new TypeDto2
				{
					Type = AutorunsMode.Audio,
					Name = item.Id,
					State = JsonConvert.SerializeObject2(value2)
				});
			}
		}
		catch (Exception exception4)
		{
			AppLogger.WarnString("[BackUp] Failed to collect Core Audio endpoint state", exception4);
		}
		list.Add(new TypeDto2
		{
			Type = AutorunsMode.Affinity,
			Name = "ThreadsCount",
			State = AppSettings.Stored.GetTotalThreads().ToString()
		});
		DateTimeManager3 obj = new DateTimeManager3
		{
			Timestamp = DateTime.Now
		};
		Version version = Assembly.GetExecutingAssembly().GetName().Version;
		string text;
		if ((object)version != null)
		{
			text = version.ToString();
			if (text != null)
			{
				goto IL_03f0;
			}
		}
		text = string.Empty;
		goto IL_03f0;
		IL_03f0:
		obj.Name = text;
		obj.TweakingMode = TweakingModeControllerService.GetInstance().GetTweakingMode();
		obj.Items = list;
		return obj;
	}

	internal static async Task<byte[]> LoadAsync()
	{
		try
		{
			if (!BackEndService.IsEnabled19)
			{
				return null;
			}
			await VersionModelExtensions.UpdateAsync();
			ProfilesRecord profilesRecord = await VersionModelExtensions.GetProfilesRecordAsync();
			List<BoosterX.Modules.Tweaking.Modules.Nvidia.VersionModel> list = new List<BoosterX.Modules.Tweaking.Modules.Nvidia.VersionModel>();
			if (profilesRecord.GetVersionModel() != null)
			{
				list.Add(profilesRecord.GetVersionModel());
			}
			list.AddRange(VersionModelExtensions.GetVersionModel().Where((BoosterX.Modules.Tweaking.Modules.Nvidia.VersionModel versionModel21) => versionModel21 != null && list.All((BoosterX.Modules.Tweaking.Modules.Nvidia.VersionModel versionModel4) => !string.Equals(versionModel4.ProfileName, versionModel21.ProfileName, StringComparison.OrdinalIgnoreCase))));
			return (list.Count == 0) ? null : list.ResolveByte(flag: true);
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[BackUp] Failed to capture NVIDIA profile", exception);
			return null;
		}
	}

	internal static async Task<CapturedAtModel> ResolveCapturedAtModelAsync(IProgress<TotalRecord> progress, CancellationToken cancellationToken)
	{
		Task<DateTimeManager3> dateTimeManager3Async = GetDateTimeManager3Async();
		Task<byte[]> task = LoadAsync();
		Task<SchemaVersionDto2> task2 = HistoryHelper.ResolveSchemaVersionDto2Async(progress, cancellationToken);
		await Task.WhenAll(dateTimeManager3Async, task, task2);
		cancellationToken.ThrowIfCancellationRequested();
		DateTimeManager3 profileMeta = await dateTimeManager3Async;
		SchemaVersionDto2 systemSnapshot = await task2;
		CapturedAtModel capturedAtModel = new CapturedAtModel
		{
			Name = "Current",
			CapturedAt = DateTime.Now,
			IsCurrent = true,
			ProfileMeta = profileMeta
		};
		CapturedAtModel capturedAtModel2 = capturedAtModel;
		capturedAtModel2.NvidiaProfile = await task;
		capturedAtModel.SystemSnapshot = systemSnapshot;
		return capturedAtModel;
	}

	internal static async Task<CapturedAtModel> ResolveCapturedAtModelAsyncCancellationToken(CancellationToken cancellationToken)
	{
		Task<DateTimeManager3> dateTimeManager3Async = GetDateTimeManager3Async();
		Task<byte[]> task = LoadAsync();
		await Task.WhenAll(dateTimeManager3Async, task);
		cancellationToken.ThrowIfCancellationRequested();
		CapturedAtModel capturedAtModel = new CapturedAtModel
		{
			Name = "Current",
			CapturedAt = DateTime.Now,
			IsCurrent = true,
			IsBaseline = true
		};
		CapturedAtModel capturedAtModel2 = capturedAtModel;
		capturedAtModel2.ProfileMeta = await dateTimeManager3Async;
		CapturedAtModel capturedAtModel3 = capturedAtModel;
		capturedAtModel3.NvidiaProfile = await task;
		return capturedAtModel;
	}

	public static async Task<bool> EnsureDirectoryAsync(string value)
	{
		Task<DateTimeManager3> dateTimeManager3Async = GetDateTimeManager3Async();
		Task<byte[]> task = LoadAsync();
		Task<SchemaVersionDto2> task2 = HistoryHelper.ResolveSchemaVersionDto2Async(null, CancellationToken.None);
		DateTimeManager3 dateTimeManager = await dateTimeManager3Async;
		if (dateTimeManager == null)
		{
			return false;
		}
		byte[] array = BackupService.ResolveByte(dateTimeManager);
		List<(string, byte[])> list = new List<(string, byte[])> { ("BOOSTER.bux", array) };
		byte[] array2 = await task;
		if (array2 != null && array2.Length != 0)
		{
			list.Add(("NVIDIA.nvx", array2));
		}
		byte[] bytes = null;
		try
		{
			SchemaVersionDto2 schemaVersionDto = await task2;
			if (schemaVersionDto != null)
			{
				bytes = ByteHelper4.ResolveByte(schemaVersionDto);
			}
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[BackUp] Failed to serialize the local comparison snapshot; restore profile will still be saved", exception);
		}
		int num = 0;
		try
		{
			Directory.CreateDirectory(DisabledDevicesService.Text20);
			string text;
			do
			{
				text = Path.Combine(DisabledDevicesService.Text20, $"{value}_{num++}.buxz");
			}
			while (File.Exists(text) || File.Exists(ByteHelper2.FormatText(text)));
			using ZipArchiveEntry zipArchiveEntry = new ZipArchiveEntry(text);
			zipArchiveEntry.CleanupResources(list);
			try
			{
				ByteHelper2.DeletePath(text, array, array2, bytes);
			}
			catch (Exception exception2)
			{
				AppLogger.WarnString("[BackUp] Failed to save the local comparison sidecar", exception2);
			}
			return true;
		}
		catch (Exception exception3)
		{
			AppLogger.Error("[BackUp] Failed to save restore profile", exception3);
			return false;
		}
	}

	private static async Task<List<TypeDto2>> GetListAsync()
	{
		List<TypeDto2> list = new List<TypeDto2>();
		try
		{
			MsiSupportedDevicesModel msiSupportedDevicesModel = MsiSupportedDevicesModelHandler.ResolveMsiSupportedDevicesModel(enabled: false);
			await MsiSupportedDevicesModelHandler.UpdateAsync();
			foreach (DeviceVMService msiSupportedDevice in msiSupportedDevicesModel.MsiSupportedDevices)
			{
				list.Add(new TypeDto2
				{
					Type = AutorunsMode.DevicesMSI,
					Name = msiSupportedDevice.Name,
					State = msiSupportedDevice.MsiCurrentStatus.ToString()
				});
			}
			foreach (DeviceVMService item in msiSupportedDevicesModel.CanBeDisabled)
			{
				list.Add(new TypeDto2
				{
					Type = AutorunsMode.DevicesDisabled,
					Name = item.Name,
					State = item.CurrentStatus.ToString()
				});
			}
			foreach (IconModel3 customDisableDevice in msiSupportedDevicesModel.CustomDisableDevices)
			{
				if (customDisableDevice.CurrentIsDisabled.HasValue)
				{
					list.Add(new TypeDto2
					{
						Type = AutorunsMode.DevicesGroupDisabled,
						Name = customDisableDevice.Name,
						State = customDisableDevice.CurrentIsDisabled.Value.ToString()
					});
				}
			}
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[BackUp] Failed to collect device profile models", exception);
		}
		return list;
	}
}
