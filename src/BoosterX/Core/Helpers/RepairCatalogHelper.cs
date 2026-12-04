using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.ServiceProcess;
using System.Threading;
using System.Threading.Tasks;
using BoosterX.Internal.Json;
using BoosterX.Modules.AppFeatures.Modules.AmdPboTuner;
using BoosterX.Modules.AppFeatures.Modules.StoreX;
using BoosterX.RemoteRepairContract;
using Microsoft.Win32;

namespace BoosterX.Core;

internal static class RepairCatalogHelper
{
	private static readonly SemaphoreSlim _semaphore = new SemaphoreSlim(1, 1);

	private static readonly Lazy<CryptoService3> _lazy = new Lazy<CryptoService3>(() => new CryptoService3(Path.Combine(DisabledDevicesService.Text24, "remote-repair-restart-v1"), AmdPboRecoveryHelper.QueryWmi));

	internal static RepairRule[] ResolveRepairRule(string value)
	{
		try
		{
			JArray jArray = ClientConfigManifestService.GetInstance().Compute<JArray>(value);
			object obj;
			if (jArray != null)
			{
				obj = jArray.ToString();
				if (obj != null)
				{
					goto IL_0021;
				}
			}
			obj = "[]";
			goto IL_0021;
			IL_0021:
			if (!SchemaVersionHelper.MatchPattern((string)obj, out var repairRuleArray, out var text))
			{
				throw new InvalidDataException(text);
			}
			return repairRuleArray;
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[RepairCatalog] Catalog " + value + " was not loaded; built-in checks remain available.", exception);
			return Array.Empty<RepairRule>();
		}
	}

	internal static RepairCatalogResult ResolveRepairCatalogResult(RepairRule repairRule)
	{
		try
		{
			string text = RuntimeInformation.OSArchitecture.ToString().ToLowerInvariant();
			if (!ContainsItem(repairRule, (int)WmiQueryHelper7.ReadRegistryValue(), text, ClientConfigManifestService.GetVersion()))
			{
				return (RepairCatalogResult)2;
			}
			RepairCatalogResult repairCatalogResult = ResolveRepairCatalogResultRepairCondition(repairRule.Check, ReadRegistryValue);
			return (repairCatalogResult == (RepairCatalogResult)3 || !repairRule.RequiresRestart || !_lazy.Value.IsValidRepairRule(repairRule)) ? repairCatalogResult : ((RepairCatalogResult)4);
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[RepairCatalog] Check " + repairRule.Id + " failed.", exception);
			return (RepairCatalogResult)3;
		}
	}

	internal static bool ContainsItem(RepairRule repairRule, int count, string text2, Version version)
	{
		if (repairRule.Enabled && count >= repairRule.MinWindowsBuild && (repairRule.MaxWindowsBuild == 0 || count <= repairRule.MaxWindowsBuild) && repairRule.Architectures.Contains(text2))
		{
			return version >= Version.Parse(repairRule.MinAppVersion);
		}
		return false;
	}

	internal static RepairCatalogResult ResolveRepairCatalogResultRepairCondition(RepairCondition repairCondition, Func<RepairCondition, string> selector)
	{
		try
		{
			RepairCondition[] array = repairCondition.All ?? repairCondition.Any;
			if (array != null)
			{
				RepairCatalogResult[] source = array.Select((RepairCondition repairConditio10) => ResolveRepairCatalogResultRepairCondition(repairConditio10, selector)).ToArray();
				bool flag;
				if ((flag = repairCondition.All != null) && source.Contains((RepairCatalogResult)0))
				{
					return (RepairCatalogResult)0;
				}
				if (!flag && source.Contains((RepairCatalogResult)1))
				{
					return (RepairCatalogResult)1;
				}
				if (source.Contains((RepairCatalogResult)3))
				{
					return (RepairCatalogResult)3;
				}
				return flag ? ((RepairCatalogResult)1) : ((RepairCatalogResult)0);
			}
			string text = selector(repairCondition);
			bool flag2;
			if (repairCondition.Operator == "exists")
			{
				flag2 = text != null;
			}
			else if (repairCondition.Operator == "missing")
			{
				flag2 = text == null;
			}
			else
			{
				if (text == null)
				{
					return (RepairCatalogResult)0;
				}
				if (repairCondition.Kind == "file-version")
				{
					if (!Version.TryParse(text, out var result))
					{
						return (RepairCatalogResult)3;
					}
					int num = result.CompareTo(Version.Parse(repairCondition.Value));
					flag2 = repairCondition.Operator switch
					{
						"greater-than" => num > 0, 
						"less-than" => num < 0, 
						"not-equals" => num != 0, 
						"equals" => num == 0, 
						_ => throw new InvalidDataException("Unsupported version comparison."), 
					};
				}
				else
				{
					bool flag3 = string.Equals(text, repairCondition.Value, StringComparison.OrdinalIgnoreCase);
					flag2 = ((repairCondition.Operator == "equals") ? flag3 : (!flag3));
				}
			}
			return flag2 ? ((RepairCatalogResult)1) : ((RepairCatalogResult)0);
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[RepairCatalog] Condition could not be evaluated.", exception);
			return (RepairCatalogResult)3;
		}
	}

	internal static async Task<string> RunSynchronizedAsync(string value, RepairRule repairRule)
	{
		await _semaphore.WaitAsync().ConfigureAwait(continueOnCapturedContext: false);
		try
		{
			return await Task.Run(delegate
			{
				RepairRule repairRule6 = ResolveRepairRule(value).FirstOrDefault((RepairRule repairRule5) => repairRule5.Id == repairRule.Id);
				if (repairRule6 != null && !(JsonConvert.SerializeObject2(repairRule6) != JsonConvert.SerializeObject2(repairRule)))
				{
					switch (ResolveRepairCatalogResult(repairRule6))
					{
					case (RepairCatalogResult)0:
						return "RemoteRepairHealthy";
					default:
						throw new InvalidOperationException(LocalizationService.GetString("RemoteRepairUnavailable"));
					case (RepairCatalogResult)1:
						if (repairRule6.RequiresRestart)
						{
							_lazy.Value.SerializeJson2();
						}
						switch (ResolveRepairCatalogResultRepairRule(repairRule6, () => ResolveRepairCatalogResultRepairCondition(repairRule6.Check, ReadRegistryValue), WriteRegistryValue))
						{
						case (RepairCatalogResult)0:
							return "RemoteRepairHealthy";
						default:
							throw new InvalidOperationException(LocalizationService.GetString("RemoteRepairVerificationFailed"));
						case (RepairCatalogResult)4:
							_lazy.Value.SerializeJsonRepairRule(repairRule6);
							return "RemoteRepairRestart";
						}
					}
				}
				throw new InvalidOperationException(LocalizationService.GetString("RemoteRepairChanged"));
			}).ConfigureAwait(continueOnCapturedContext: false);
		}
		finally
		{
			_semaphore.Release();
		}
	}

	internal static RepairCatalogResult ResolveRepairCatalogResultRepairRule(RepairRule repairRule, Func<RepairCatalogResult> selector, Action<RepairAction> callback)
	{
		RepairCatalogResult repairCatalogResult = selector();
		switch (repairCatalogResult)
		{
		case (RepairCatalogResult)0:
			return repairCatalogResult;
		default:
			throw new InvalidOperationException("Repair check is unavailable.");
		case (RepairCatalogResult)1:
		{
			RepairAction[] actions = repairRule.Actions;
			foreach (RepairAction obj in actions)
			{
				callback(obj);
			}
			RepairCatalogResult repairCatalogResult2 = selector();
			if (repairCatalogResult2 == (RepairCatalogResult)3)
			{
				throw new InvalidOperationException("Repair postcondition is unavailable.");
			}
			if (repairRule.RequiresRestart && (repairCatalogResult2 == (RepairCatalogResult)0 || repairCatalogResult2 == (RepairCatalogResult)1))
			{
				return (RepairCatalogResult)4;
			}
			if (repairCatalogResult2 != 0)
			{
				throw new InvalidOperationException("Repair postcondition was not confirmed.");
			}
			return repairCatalogResult2;
		}
		}
	}

	internal static string FormatText(RepairCatalogResult repairCatalogResult)
	{
		return repairCatalogResult switch
		{
			(RepairCatalogResult)0 => "RemoteRepairHealthy", 
			(RepairCatalogResult)1 => "AttentionNeeded", 
			(RepairCatalogResult)2 => "RemoteRepairNotApplicable", 
			(RepairCatalogResult)4 => "RemoteRepairRestart", 
			_ => "RemoteRepairUnavailable", 
		};
	}

	private static RegistryKey ResolveRegistryKey(string value, string text)
	{
		return RegistryKey.OpenBaseKey(value.StartsWith("HKLM\\", StringComparison.Ordinal) ? RegistryHive.LocalMachine : RegistryHive.CurrentUser, (text == "Registry64") ? RegistryView.Registry64 : RegistryView.Registry32);
	}

	private static string ReadRegistryValue(RepairCondition repairCondition)
	{
		if (repairCondition.Kind.StartsWith("registry-", StringComparison.Ordinal))
		{
			using (RegistryKey registryKey = ResolveRegistryKey(repairCondition.Path, repairCondition.View))
			{
				using RegistryKey registryKey2 = registryKey.OpenSubKey(repairCondition.Path.Substring(5), writable: false);
				if (repairCondition.Kind == "registry-key")
				{
					return (registryKey2 == null) ? null : "exists";
				}
				object obj = registryKey2?.GetValue(repairCondition.Name, null, RegistryValueOptions.DoNotExpandEnvironmentNames);
				if (obj is int num)
				{
					uint num2 = (uint)num;
					return num2.ToString(CultureInfo.InvariantCulture);
				}
				if (obj is long num3)
				{
					ulong num4 = (ulong)num3;
					return num4.ToString(CultureInfo.InvariantCulture);
				}
				if (obj != null && !(obj is string))
				{
					throw new InvalidDataException("Unsupported registry value kind.");
				}
				return (string)obj;
			}
		}
		if (repairCondition.Kind.StartsWith("service-", StringComparison.Ordinal))
		{
			ServiceController serviceController = new ServiceController(repairCondition.Path);
			try
			{
				ServiceControllerStatus status = serviceController.Status;
				return (repairCondition.Kind == "service-status") ? status.ToString() : serviceController.StartType.ToString();
			}
			catch (InvalidOperationException ex) when (ex.InnerException is Win32Exception ex2 && ex2.NativeErrorCode == 1060)
			{
				return null;
			}
			finally
			{
				((IDisposable)serviceController).Dispose();
			}
		}
		string text = Environment.ExpandEnvironmentVariables(repairCondition.Path);
		FileAttributes attributes;
		try
		{
			attributes = File.GetAttributes(text);
		}
		catch (FileNotFoundException)
		{
			return null;
		}
		catch (DirectoryNotFoundException)
		{
			return null;
		}
		if ((attributes & FileAttributes.Directory) != 0)
		{
			return null;
		}
		if (repairCondition.Kind == "file")
		{
			return "exists";
		}
		FileVersionInfo versionInfo = FileVersionInfo.GetVersionInfo(text);
		return new Version(versionInfo.FileMajorPart, versionInfo.FileMinorPart, versionInfo.FileBuildPart, versionInfo.FilePrivatePart).ToString();
	}

	private static void WriteRegistryValue(RepairAction repairAction)
	{
		if (repairAction.Kind.StartsWith("registry-", StringComparison.Ordinal))
		{
			using (RegistryKey registryKey = ResolveRegistryKey(repairAction.Path, repairAction.View))
			{
				if (repairAction.Kind == "registry-delete-value")
				{
					using (RegistryKey registryKey2 = registryKey.OpenSubKey(repairAction.Path.Substring(5), writable: true))
					{
						registryKey2?.DeleteValue(repairAction.Name, throwOnMissingValue: false);
						return;
					}
				}
				using RegistryKey registryKey3 = registryKey.CreateSubKey(repairAction.Path.Substring(5), writable: true) ?? throw new IOException("Cannot open registry key for repair.");
				RegistryValueKind valueKind = (RegistryValueKind)Enum.Parse(typeof(RegistryValueKind), repairAction.ValueType);
				object value = ((repairAction.ValueType == "DWord") ? ((object)(int)uint.Parse(repairAction.Value, CultureInfo.InvariantCulture)) : ((repairAction.ValueType == "QWord") ? ((object)(long)ulong.Parse(repairAction.Value, CultureInfo.InvariantCulture)) : repairAction.Value));
				registryKey3.SetValue(repairAction.Name, value, valueKind);
				return;
			}
		}
		ServiceController serviceController = new ServiceController(repairAction.Path);
		try
		{
			if (repairAction.Kind == "service-start-mode")
			{
				string text = ((repairAction.Value == "Automatic") ? "auto" : ((repairAction.Value == "Manual") ? "demand" : "disabled"));
				ProcessUtilsHelper.LaunchProcess3("sc.exe config \"" + repairAction.Path + "\" start= " + text);
				if (serviceController.StartType.ToString() != repairAction.Value)
				{
					throw new IOException("Service start mode did not change.");
				}
				return;
			}
			if ((repairAction.Kind == "service-stop" || repairAction.Kind == "service-restart") && serviceController.Status != ServiceControllerStatus.Stopped)
			{
				serviceController.Stop();
				serviceController.WaitForStatus(ServiceControllerStatus.Stopped, TimeSpan.FromSeconds(30.0));
			}
			if ((repairAction.Kind == "service-start" || repairAction.Kind == "service-restart") && serviceController.Status != ServiceControllerStatus.Running)
			{
				serviceController.Start();
				serviceController.WaitForStatus(ServiceControllerStatus.Running, TimeSpan.FromSeconds(30.0));
			}
		}
		finally
		{
			((IDisposable)serviceController).Dispose();
		}
	}
}
