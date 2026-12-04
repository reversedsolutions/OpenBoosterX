using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.ServiceProcess;
using System.Threading;
using BoosterX.Modules.AppFeatures.Modules.StoreX;
using Microsoft.Win32;

namespace BoosterX.Core;

internal sealed class CleanUpService2 : NameModel16
{
	internal sealed class NameItem
	{
		private readonly int _number;

		private readonly ServiceControllerStatus _serviceControllerStatus;

		internal string Name { get; }

		internal NameItem(string value, int count, ServiceControllerStatus serviceControllerStatus)
		{
			Name = value;
			_number = count;
			_serviceControllerStatus = serviceControllerStatus;
		}

		internal int GetNumber()
		{
			return _number;
		}

		internal ServiceControllerStatus GetServiceControllerStatus()
		{
			return _serviceControllerStatus;
		}
	}

	private static readonly object _syncRoot = new object();

	internal static readonly TimeSpan _duration = TimeSpan.FromSeconds(10.0);

	private long _number;

	internal long GetNumber()
	{
		return _number;
	}

	private void SetNumber(long value)
	{
		_number = value;
	}

	internal void RunAction4()
	{
		SetNumber(0L);
	}

	internal static void ReadFile(IEnumerable<string> items)
	{
		if (items == null)
		{
			AppLogger.Warn("[CleanUp][UWP] skipped: paths=null");
			return;
		}
		string text = $"{DisabledDevicesService.Text11}\\UWP-{Guid.NewGuid():N}.bat";
		List<string> list = items.Where(ValidateString).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
		if (list.Count == 0)
		{
			AppLogger.Warn("[CleanUp][UWP] skipped: no safe paths");
			return;
		}
		AppLogger.Info("[CleanUp][UWP] start; paths=" + string.Join(" | ", list));
		try
		{
			foreach (string item in list)
			{
				FileUtilsService.RunSynchronized(text, "rmdir /s /q \"" + item + "\"", null);
			}
			TweakScriptHelper.LaunchProcess(File.ReadAllText(text), flag: true, flag2: false, null);
			foreach (string item2 in list)
			{
				AppLogger.Info($"[CleanUp][UWP] result; path={item2}; exists_after={Directory.Exists(item2)}");
			}
			if (list.Any(Directory.Exists))
			{
				throw new IOException("Some UWP leftovers could not be removed.");
			}
		}
		finally
		{
			try
			{
				File.Delete(text);
			}
			catch (Exception exception)
			{
				AppLogger.WarnString("Failed to delete temporary UWP cleanup script", exception);
			}
		}
	}

	internal static bool ValidateString(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return false;
		}
		try
		{
			string text = Path.GetFullPath(value).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
			string[] source = new string[2]
			{
				Path.GetFullPath("C:\\Program Files\\WindowsApps").TrimEnd('\\'),
				Path.GetFullPath("C:\\Windows\\SystemApps").TrimEnd('\\')
			};
			return !string.IsNullOrWhiteSpace(Path.GetFileName(text)) && source.Any((string value5) => string.Equals(Path.GetDirectoryName(text), value5, StringComparison.OrdinalIgnoreCase));
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("Failed to validate UWP cleanup path: " + value, exception);
			return false;
		}
	}

	protected override void DeletePath(object value)
	{
		SetNumber(0L);
		if (value is string text && text == "RegistryClean")
		{
			AppLogger.Info("[CleanUp][Registry] start");
			ReadRegistryValueRegistryKey(Registry.CurrentUser, CoreItem15.Entries);
			ReadRegistryValueRegistryKey(Registry.LocalMachine, CoreItem15.Entries2);
			AppLogger.Info("[CleanUp][Registry] finished");
			return;
		}
		if (value is SizeModel sizeModel)
		{
			AppLogger.Info("[CleanUp][UWP] item start; name=" + sizeModel.Name);
			RunAction2(LocalizationService.GetString("Deleting") + " " + sizeModel.Name, (ProcessOption)0);
			ReadFile(sizeModel.InstallLocations);
			SetNumber((long)(sizeModel.Size * 1024.0 * 1024.0));
			AppLogger.Info("[CleanUp][UWP] item finished; name=" + sizeModel.Name);
			return;
		}
		if (value is IconModel4 iconModel)
		{
			AppLogger.Info("[CleanUp][Device] start; id=" + iconModel.Id + "; name=" + iconModel.Name);
			RunAction2(LocalizationService.GetString("Deleting") + " " + iconModel.Name, (ProcessOption)0);
			try
			{
				PnpUtilsService.RunAction(iconModel.Id);
				AppLogger.Info("[CleanUp][Device] remove call completed; id=" + iconModel.Id);
				return;
			}
			catch (Exception exception)
			{
				AppLogger.WarnString("Failed to remove disconnected device: " + iconModel.Id, exception);
				return;
			}
		}
		if (!(value is NameDto2 nameDto))
		{
			return;
		}
		if (!NameDtoHelper.IsValidNameDto2(nameDto))
		{
			AppLogger.Warn("Cleanup rule is not supported on this Windows build: " + nameDto.Name);
			return;
		}
		List<string> list = (nameDto.RequiredProcessesClosed ?? new List<string>()).Where((string value8) => !string.IsNullOrWhiteSpace(value8)).Where(ProcessUtilsHelper.Validate3).Distinct(StringComparer.OrdinalIgnoreCase)
			.ToList();
		if (list.Count > 0)
		{
			AppLogger.Warn("Cleanup rule skipped because processes are running: " + nameDto.Name + "; " + string.Join(", ", list));
			return;
		}
		lock (_syncRoot)
		{
			RunAction2(LocalizationService.GetString("Deleting") + " " + LocalizationService.GetString(nameDto.Name), (ProcessOption)0);
			ApplyNameDto2(nameDto);
		}
	}

	private void ApplyNameDto2(NameDto2 nameDto2)
	{
		AppLogger.Info("[CleanUp][Rule] start; name=" + nameDto2.Name + "; operation=" + nameDto2.Operation + "; service_mode=" + nameDto2.ServiceMode + "; required_services=" + string.Join(",", nameDto2.RequiredServices ?? new List<string>()));
		((Action)delegate
		{
			if (string.Equals(nameDto2.Operation, "WindowsComponentCleanup", StringComparison.OrdinalIgnoreCase))
			{
				WinFeaturesService2.ApplyAction(delegate
				{
					LaunchProcess(ProcessUtilsHelper.FormatText("dism.exe"), "/Online /Cleanup-Image /StartComponentCleanup", nameDto2.Name);
				});
			}
			else if (string.Equals(nameDto2.Operation, "DeliveryOptimizationCache", StringComparison.OrdinalIgnoreCase))
			{
				LaunchProcess(ProcessUtilsHelper.FormatText(Path.Combine("WindowsPowerShell", "v1.0", "powershell.exe")), "-NoProfile -NonInteractive -ExecutionPolicy Bypass -Command \"Delete-DeliveryOptimizationCache -Force -ErrorAction Stop\"", nameDto2.Name);
			}
			CleanupResources(nameDto2);
		})();
		AppLogger.Info("[CleanUp][Rule] finished; name=" + nameDto2.Name);
	}

	private void CleanupResources(NameDto2 nameDto2)
	{
		IReadOnlyList<FileInfo> readOnlyList = NameDtoHelper.ResolveFileInfo(nameDto2, CancellationToken.None);
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		Stopwatch stopwatch = Stopwatch.StartNew();
		string arg = LocalizationService.GetString("Deleting") + " " + LocalizationService.GetString(nameDto2.Name);
		AppLogger.Info($"[CleanUp][Files] scan; rule={nameDto2.Name}; candidates={readOnlyList.Count}");
		foreach (FileInfo item in readOnlyList)
		{
			string fullName = item.FullName;
			try
			{
				long num4 = (item.Exists ? item.Length : 0L);
				DeletePathString(fullName);
				num++;
				SetNumber(GetNumber() + num4);
			}
			catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
			{
				num2++;
			}
			catch (Exception exception)
			{
				if (File.Exists(fullName))
				{
					num3++;
					if (num3 <= 5)
					{
						AppLogger.WarnString("[CleanUp][Files] Failed to delete " + fullName, exception);
					}
				}
			}
			finally
			{
				if (stopwatch.ElapsedMilliseconds >= 500L)
				{
					RunAction2($"{arg} ({num + num2 + num3}/{readOnlyList.Count})", (ProcessOption)0);
					stopwatch.Restart();
				}
			}
		}
		NameDtoHelper.DeletePath(nameDto2);
		AppLogger.Info($"[CleanUp][Files] result; rule={nameDto2.Name}; deleted={num}; skipped={num2}; failed={num3}");
		if (num3 > 0)
		{
			throw new IOException($"Cleanup {nameDto2.Name}: {num3} files could not be deleted.");
		}
	}

	internal static void DeletePathString(string value)
	{
		try
		{
			File.Delete(value);
		}
		catch (UnauthorizedAccessException)
		{
			FileAttributes attributes = File.GetAttributes(value);
			if ((attributes & FileAttributes.ReadOnly) == 0)
			{
				throw;
			}
			File.SetAttributes(value, attributes & ~FileAttributes.ReadOnly);
			File.Delete(value);
		}
	}

	private static void CleanupResourcesNameDto2(NameDto2 nameDto2, Action callback)
	{
		List<string> list = (nameDto2.RequiredServices ?? new List<string>()).Where((string value9) => !string.IsNullOrWhiteSpace(value9)).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
		List<NameItem> list2 = list.Select(ReadRegistryValue).Where((NameItem nameItem10) => nameItem10 != null).ToList();
		bool flag = string.Equals(nameDto2.ServiceMode, "Running", StringComparison.OrdinalIgnoreCase);
		bool flag2 = string.Equals(nameDto2.ServiceMode, "Stopped", StringComparison.OrdinalIgnoreCase);
		if (list2.Count != list.Count)
		{
			AppLogger.Warn("Cleanup rule skipped because a required service is unavailable: " + nameDto2.Name);
			return;
		}
		try
		{
			foreach (NameItem item in list2)
			{
				if (flag)
				{
					if (item.GetNumber() == 4)
					{
						AppLogger.Warn("Cleanup rule skipped because required service is disabled: " + nameDto2.Name + "; " + item.Name);
						return;
					}
					if (!ConfigureWindowsServiceString(item.Name, flag: true))
					{
						AppLogger.Warn("Cleanup rule skipped because required service could not be started: " + nameDto2.Name + "; " + item.Name);
						return;
					}
				}
				else if (flag2 && item.GetServiceControllerStatus() != ServiceControllerStatus.Stopped && !ConfigureWindowsServiceString(item.Name, flag: false))
				{
					AppLogger.Warn("Cleanup rule skipped because required service could not be stopped: " + nameDto2.Name + "; " + item.Name);
					return;
				}
			}
			callback();
		}
		finally
		{
			foreach (NameItem item2 in list2)
			{
				ConfigureWindowsServiceNameItem(item2);
			}
		}
	}

	private static NameItem ReadRegistryValue(string value)
	{
		try
		{
			using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SYSTEM\\CurrentControlSet\\Services\\" + value);
			if (registryKey == null)
			{
				AppLogger.Warn("Cleanup service does not exist: " + value);
				return null;
			}
			return new NameItem(value, Convert.ToInt32(registryKey.GetValue("Start", 4)), ConfigureWindowsService(value));
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("Failed to capture cleanup service state: " + value, exception);
			return null;
		}
	}

	private static ServiceControllerStatus ConfigureWindowsService(string value)
	{
		try
		{
			ServiceController serviceController = new ServiceController(value);
			try
			{
				return serviceController.Status;
			}
			finally
			{
				((IDisposable)serviceController).Dispose();
			}
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("Failed to read cleanup service state: " + value, exception);
			return ServiceControllerStatus.Stopped;
		}
	}

	private static bool ConfigureWindowsServiceString(string value, bool flag)
	{
		try
		{
			ServiceController serviceController = new ServiceController(value);
			try
			{
				serviceController.Refresh();
				if (flag)
				{
					if (serviceController.Status == ServiceControllerStatus.Running)
					{
						return true;
					}
					if (serviceController.Status != ServiceControllerStatus.StartPending && serviceController.Status != ServiceControllerStatus.ContinuePending)
					{
						if (serviceController.Status == ServiceControllerStatus.StopPending)
						{
							serviceController.WaitForStatus(ServiceControllerStatus.Stopped, _duration);
							serviceController.Refresh();
						}
						else if (serviceController.Status == ServiceControllerStatus.PausePending)
						{
							serviceController.WaitForStatus(ServiceControllerStatus.Paused, _duration);
							serviceController.Refresh();
						}
						if (serviceController.Status == ServiceControllerStatus.Paused)
						{
							serviceController.Continue();
						}
						else
						{
							serviceController.Start();
						}
						serviceController.WaitForStatus(ServiceControllerStatus.Running, _duration);
						return true;
					}
					serviceController.WaitForStatus(ServiceControllerStatus.Running, _duration);
					return true;
				}
				if (serviceController.Status == ServiceControllerStatus.Stopped)
				{
					return true;
				}
				if (serviceController.Status == ServiceControllerStatus.StopPending)
				{
					serviceController.WaitForStatus(ServiceControllerStatus.Stopped, _duration);
					return true;
				}
				if (serviceController.Status != ServiceControllerStatus.StartPending && serviceController.Status != ServiceControllerStatus.ContinuePending)
				{
					if (serviceController.Status == ServiceControllerStatus.PausePending)
					{
						serviceController.WaitForStatus(ServiceControllerStatus.Paused, _duration);
						serviceController.Refresh();
					}
				}
				else
				{
					serviceController.WaitForStatus(ServiceControllerStatus.Running, _duration);
					serviceController.Refresh();
				}
				serviceController.Stop();
				serviceController.WaitForStatus(ServiceControllerStatus.Stopped, _duration);
				return true;
			}
			finally
			{
				((IDisposable)serviceController).Dispose();
			}
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("Failed to " + (flag ? "start" : "stop") + " cleanup service: " + value, exception);
			return false;
		}
	}

	private static void ConfigureWindowsServiceNameItem(NameItem nameItem)
	{
		if (nameItem.GetServiceControllerStatus() == ServiceControllerStatus.Running)
		{
			if (nameItem.GetNumber() == 4)
			{
				AppLogger.Warn("Service was running with Start=4 and was not restarted: " + nameItem.Name);
			}
			else
			{
				ConfigureWindowsServiceString(nameItem.Name, flag: true);
			}
		}
		else if (nameItem.GetServiceControllerStatus() == ServiceControllerStatus.Paused)
		{
			if (nameItem.GetNumber() != 4 && ConfigureWindowsServiceString(nameItem.Name, flag: true))
			{
				try
				{
					ServiceController serviceController = new ServiceController(nameItem.Name);
					try
					{
						serviceController.Pause();
						serviceController.WaitForStatus(ServiceControllerStatus.Paused, _duration);
						return;
					}
					finally
					{
						((IDisposable)serviceController).Dispose();
					}
				}
				catch (Exception exception)
				{
					AppLogger.WarnString("Failed to restore paused cleanup service: " + nameItem.Name, exception);
					return;
				}
			}
			AppLogger.Warn("Paused cleanup service could not be restored: " + nameItem.Name);
		}
		else
		{
			ConfigureWindowsServiceString(nameItem.Name, flag: false);
		}
	}

	private static void LaunchProcess(string value, string text, string text2)
	{
		AppLogger.Info("[CleanUp][Process] start; rule=" + text2 + "; file=" + value + "; arguments=" + text);
		try
		{
			using Process process = Process.Start(new ProcessStartInfo
			{
				FileName = value,
				Arguments = text,
				UseShellExecute = true,
				Verb = "runas",
				WindowStyle = ProcessWindowStyle.Hidden
			});
			if (process == null)
			{
				throw new InvalidOperationException("Cleanup operation did not start: " + text2);
			}
			process.WaitForExit();
			AppLogger.Info($"[CleanUp][Process] finished; rule={text2}; exit_code={process.ExitCode}");
			if (process.ExitCode != 0 && process.ExitCode != 3010)
			{
				throw new InvalidOperationException($"Cleanup operation failed with exit code {process.ExitCode}: {text2}");
			}
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("Cleanup operation failed: " + text2, exception);
			throw;
		}
	}

	private static void ReadRegistryValueRegistryKey(RegistryKey registryKey, IEnumerable<string> items)
	{
		foreach (string item in items)
		{
			try
			{
				using RegistryKey registryKey2 = registryKey.OpenSubKey(item, writable: true);
				if (registryKey2 == null)
				{
					AppLogger.Info("[CleanUp][Registry] missing; path=" + registryKey.Name + "\\" + item);
					continue;
				}
				string[] valueNames = registryKey2.GetValueNames();
				string[] valueNames2 = registryKey2.GetValueNames();
				foreach (string text in valueNames2)
				{
					registryKey2.DeleteValue(text, throwOnMissingValue: false);
					AppLogger.Info("[CleanUp][Registry] deleted; path=" + registryKey.Name + "\\" + item + "; value=" + text);
				}
				AppLogger.Info($"[CleanUp][Registry] result; path={registryKey.Name}\\{item}; values={valueNames.Length}");
			}
			catch (Exception exception)
			{
				AppLogger.WarnString("Failed to delete privacy trace values: " + registryKey.Name + "\\" + item, exception);
			}
		}
	}
}
