using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using BoosterX.Core;
using BoosterX.Domain.Tweaks;
using BoosterX.Modules.MainPage.Modules.BeginOptimization.Questionare;
using BoosterX.Modules.Tweaking.Modules;
using BoosterX.Modules.Tweaking.Modules.Bios;

namespace BoosterX.Modules.Tweaking;

internal sealed class TweakingStateViewModel2
{
	public static bool IsEnabled;

	public static bool IsEnabled2;

	public static QuestionViewModel QuestionViewModel;

	internal static int CalculateValue(TweakingMode tweakingMode)
	{
		int num = TweaksResourceLoader.CalculateValueTweakingMode(tweakingMode);
		if (tweakingMode != 0)
		{
			return num;
		}
		Dictionary<Type, Dictionary<string, TweakQueueManager.RequiresProEntry>> dictionary = TweakQueueManager.GetInstance().GetDictionary();
		if (dictionary.TryGetValue(typeof(ServiceNameModel2), out var value))
		{
			num += value.Count;
			WinServicesTotalControllerService.ResolveGroupServicesModel(enabled: true);
		}
		if (dictionary.TryGetValue(typeof(WmiQueryService3), out var value2))
		{
			num += value2.Count;
			NetworkAdapterControllerService.ResolveNetworkAdaptersVMService(enabled: true);
		}
		if (dictionary.TryGetValue(typeof(ChangingAffinityService), out var value3))
		{
			num += value3.Count;
			DeviceViewModelsModelHandler.ResolveDeviceViewModelsModel(enabled: true);
		}
		if (BackupService3.WinFeaturesService != null)
		{
			List<NameBModel> list = BackupService3.WinFeaturesService.Tweaks.Where((NameBModel nameBModel23) => nameBModel23.HasChanges).ToList();
			foreach (NameBModel item in list)
			{
				item.RunAction14();
			}
			num += list.Count;
		}
		return num;
	}

	private static async Task AddEntryAsync(bool enabled)
	{
		List<Task> list = new List<Task>(3)
		{
			enabled ? TweaksResourceLoader.ApplyTypeAsync(typeof(BasicSettings)) : TweaksResourceLoader.ApplyTypeAsyncType(typeof(BasicSettings)),
			TweaksResourceLoader.ApplyTypeAsyncType(typeof(TelemetryPage)),
			enabled ? TweaksResourceLoader.ApplyTypeAsync(typeof(CustomizationPage)) : TweaksResourceLoader.ApplyTypeAsyncType(typeof(CustomizationPage))
		};
		foreach (Task item in list)
		{
			await item;
		}
	}

	public static async Task UpdateAsync(bool enabled)
	{
		await Task.Run(async delegate
		{
			if (IsEnabled2)
			{
				return;
			}
			IsEnabled2 = true;
			try
			{
				Dictionary<Type, Dictionary<string, TweakQueueManager.RequiresProEntry>> dictionary = TweakQueueManager.GetInstance().GetDictionary();
				TweakingStateResult tweakingStateResult = ResolveTweakingStateResultDictionary(dictionary);
				HashSet<Type> hashSet = ResolveType(dictionary, ref tweakingStateResult);
				if (enabled)
				{
					tweakingStateResult |= (TweakingStateResult)8192;
				}
				if (BackEndService.List6.Count > 0)
				{
					tweakingStateResult |= (TweakingStateResult)4096;
				}
				if (BackEndService.Count != 0)
				{
					tweakingStateResult |= (TweakingStateResult)512;
				}
				if (!string.IsNullOrEmpty(BackEndService.Text2) || BackEndService.List3.Count > 0)
				{
					hashSet.Add(typeof(PowerSettings));
				}
				TweakQueueManager.GetInstance().RunAction3();
				await TweakingStateViewModel3.UpdateUiAsync();
				if ((tweakingStateResult & (TweakingStateResult)8192) == (TweakingStateResult)8192)
				{
					TweakingStateResult tweakingStateResult2 = tweakingStateResult & (TweakingStateResult)5120;
					tweakingStateResult = (TweakingStateResult)3070 | tweakingStateResult2;
					hashSet = TweaksResourceLoader.List2.Select((TweaksResourceLoader.DataContextItem dataContextIte24) => dataContextIte24.Type).ToHashSet();
				}
				await AddEntryAsyncTweakingStateResult(tweakingStateResult, hashSet);
			}
			catch (Exception exception)
			{
				AppLogger.WarnString("[TweakingVMsManager] Failed to revert all tweaks during settings reset", exception);
			}
			finally
			{
				IsEnabled2 = false;
			}
		});
	}

	internal static TweakingStateResult ResolveTweakingStateResult(Type type, string text)
	{
		if (type == typeof(JsonTweakService))
		{
			return (TweakingStateResult)1;
		}
		if (type == typeof(ChangingMsiService))
		{
			return (TweakingStateResult)2;
		}
		if (type == typeof(CleanUpService2))
		{
			return (TweakingStateResult)4;
		}
		if (type == typeof(AppxService))
		{
			return (TweakingStateResult)8;
		}
		if (type == typeof(WmiQueryService3))
		{
			return (TweakingStateResult)16;
		}
		if (type == typeof(ServiceNameModel2))
		{
			return (TweakingStateResult)32;
		}
		if (type == typeof(ChangingAffinityService))
		{
			return (TweakingStateResult)64;
		}
		if (type == typeof(AutorunsTweakService))
		{
			if (!text.StartsWith("BackgroundProcessesSource:", StringComparison.Ordinal))
			{
				return (TweakingStateResult)128;
			}
			return (TweakingStateResult)256;
		}
		if (!(type == typeof(ProcessService2)) && !(type == typeof(BackgroundServiceDeleteTweakService)) && !(type == typeof(CustomNameModel2)))
		{
			if (type == typeof(CustomNameModel))
			{
				return (TweakingStateResult)512;
			}
			if (type == typeof(BiosServiceNameModel))
			{
				return (TweakingStateResult)1024;
			}
			return (TweakingStateResult)8192;
		}
		return (TweakingStateResult)256;
	}

	private static TweakingStateResult ResolveTweakingStateResultDictionary(Dictionary<Type, Dictionary<string, TweakQueueManager.RequiresProEntry>> map)
	{
		TweakingStateResult tweakingStateResult = (TweakingStateResult)0;
		foreach (KeyValuePair<Type, Dictionary<string, TweakQueueManager.RequiresProEntry>> item in map)
		{
			foreach (string key in item.Value.Keys)
			{
				tweakingStateResult |= ResolveTweakingStateResult(item.Key, key);
			}
		}
		return tweakingStateResult;
	}

	private static HashSet<Type> ResolveType(Dictionary<Type, Dictionary<string, TweakQueueManager.RequiresProEntry>> map, ref TweakingStateResult tweakingStateResult)
	{
		HashSet<Type> hashSet = new HashSet<Type>();
		if (!map.TryGetValue(typeof(JsonTweakService), out var value))
		{
			return hashSet;
		}
		HashSet<string> hashSet2 = value.Keys.ToHashSet(StringComparer.Ordinal);
		foreach (TweaksResourceLoader.DataContextItem item in TweaksResourceLoader.List2)
		{
			bool flag = false;
			foreach (string item2 in TweaksResourceLoader.ResolveString(item.Type))
			{
				flag |= hashSet2.Remove(item2);
			}
			if (flag)
			{
				hashSet.Add(item.Type);
			}
		}
		if (BackupService3.GetString().Any(hashSet2.Remove))
		{
			tweakingStateResult |= (TweakingStateResult)2048;
		}
		if (hashSet2.Count > 0)
		{
			tweakingStateResult |= (TweakingStateResult)12288;
		}
		return hashSet;
	}

	private static async Task AddEntryAsyncTweakingStateResult(TweakingStateResult tweakingStateResult, HashSet<Type> set)
	{
		List<Task> list = ((IEnumerable<Type>)set).Select((Func<Type, Task>)((Type type25) => TweaksResourceLoader.UpdateUiAsync(type25, flag: true))).ToList();
		if ((tweakingStateResult & (TweakingStateResult)2) == (TweakingStateResult)2)
		{
			MsiSupportedDevicesModelHandler.ResolveMsiSupportedDevicesModel(enabled: true);
			list.Add(MsiSupportedDevicesModelHandler.UpdateAsync());
		}
		if ((tweakingStateResult & (TweakingStateResult)4) == (TweakingStateResult)4)
		{
			AnimationOpacityModelHandler.ResolveAnimationOpacityModel(enabled: true);
			list.Add(AnimationOpacityModelHandler.UpdateAsync());
		}
		if ((tweakingStateResult & (TweakingStateResult)8) == (TweakingStateResult)8)
		{
			WinUwpAppsModelsModelHandler.ResolveWinUwpAppsModelsModel(enabled: true);
			list.Add(WinUwpAppsModelsModelHandler.UpdateAsync());
		}
		if ((tweakingStateResult & (TweakingStateResult)16) == (TweakingStateResult)16)
		{
			NetworkAdapterControllerService.ResolveNetworkAdaptersVMService(enabled: true);
			list.Add(NetworkAdapterControllerService.UpdateAsync2());
		}
		if ((tweakingStateResult & (TweakingStateResult)32) == (TweakingStateResult)32)
		{
			WinServicesTotalControllerService.ResolveGroupServicesModel(enabled: true);
			list.Add(WinServicesTotalControllerService.UpdateAsync());
		}
		if ((tweakingStateResult & (TweakingStateResult)64) == (TweakingStateResult)64)
		{
			DeviceViewModelsModelHandler.ResolveDeviceViewModelsModel(enabled: true);
			list.Add(DeviceViewModelsModelHandler.UpdateAsync2());
		}
		if ((tweakingStateResult & (TweakingStateResult)128) == (TweakingStateResult)128)
		{
			AutoRunsControllerService.ResolveAllAutorunsItem(enabled: true);
			list.Add(AutoRunsControllerService.UpdateAsync());
		}
		if ((tweakingStateResult & (TweakingStateResult)256) == (TweakingStateResult)256)
		{
			list.Add(TweakingStateViewModel4.UpdateAsync3());
		}
		if ((tweakingStateResult & (TweakingStateResult)512) == (TweakingStateResult)512 && BackEndService.IsEnabled19)
		{
			list.Add(NVIDIAPageVMServiceHandler.UpdateUi(enabled: false).RefreshAsync());
		}
		if ((tweakingStateResult & (TweakingStateResult)1024) == (TweakingStateResult)1024)
		{
			list.Add(BiosTweakingPage.UpdateAsync());
		}
		if ((tweakingStateResult & (TweakingStateResult)2048) == (TweakingStateResult)2048 && BackupService3.WinFeaturesService != null && !WinFeaturesService2.GetBoolean())
		{
			list.Add(UpdateAsync2());
		}
		if ((tweakingStateResult & (TweakingStateResult)4096) == (TweakingStateResult)4096)
		{
			list.Add(UpdateUiAsync());
		}
		await Task.WhenAll(list);
		await TweaksResourceLoader.IsValidTypeAsync(set);
	}

	private static async Task UpdateAsync2()
	{
		await BackupService3.RunSynchronizedAsync(enabled: true);
		await BackupService3.UpdateAsync();
	}

	private static async Task UpdateUiAsync()
	{
		Task task = null;
		await Application.Current.Dispatcher.InvokeAsync(() => task = MyTweaksControllerService.UpdateAsync());
		await task;
	}

	public static async Task UpdateAsync3()
	{
		await UpdateAsync(enabled: false);
		if (!TweakingModeControllerService.GetInstance().Validate())
		{
			await Task.Run(() => AddEntryAsync(enabled: false));
			return;
		}
		await Task.Run(async delegate
		{
			List<Task> list = new List<Task>
			{
				TweaksResourceLoader.ApplyTypeAsyncType(typeof(BasicSettings)),
				TweaksResourceLoader.ApplyTypeAsyncType(typeof(TelemetryPage)),
				TweaksResourceLoader.ApplyTypeAsyncType(typeof(PowerSettings)),
				TweaksResourceLoader.ApplyTypeAsyncType(typeof(CustomizationPage)),
				TweaksResourceLoader.ApplyTypeAsyncType(typeof(SecurityPage)),
				MsiSupportedDevicesModelHandler.CleanupResourcesAsync(),
				AnimationOpacityModelHandler.CleanupResourcesAsync2(),
				WinUwpAppsModelsModelHandler.CleanupResourcesAsync()
			};
			foreach (Task item in list)
			{
				await item;
			}
			try
			{
				if (BackEndService.IsEnabled19)
				{
					NVIDIAPageVMService nVIDIAPageVMService = NVIDIAPageVMServiceHandler.UpdateUi(enabled: false);
					int num = 0;
					while (nVIDIAPageVMService.IsEnabled && num++ <= 500)
					{
						Task.Delay(20).Wait();
					}
					nVIDIAPageVMService.OptimalClickCommand.Execute(null);
				}
			}
			catch
			{
			}
		});
	}

	public static async Task UpdateAsync4()
	{
		await UpdateAsync(enabled: false);
		if (!TweakingModeControllerService.GetInstance().Validate())
		{
			await Task.Run(() => AddEntryAsync(enabled: false));
			return;
		}
		await Task.Run(async delegate
		{
			List<Task> list = new List<Task>
			{
				TweaksResourceLoader.ApplyTypeAsyncType(typeof(BasicSettings)),
				TweaksResourceLoader.ApplyTypeAsyncType(typeof(TelemetryPage)),
				TweaksResourceLoader.ApplyTypeAsyncType(typeof(PowerSettings)),
				TweaksResourceLoader.ApplyTypeAsyncType(typeof(RegistryTweaksPage)),
				TweaksResourceLoader.ApplyTypeAsyncType(typeof(CustomizationPage)),
				TweaksResourceLoader.ApplyTypeAsyncType(typeof(SecurityPage)),
				MsiSupportedDevicesModelHandler.CleanupResourcesAsync(),
				AnimationOpacityModelHandler.CleanupResourcesAsync3(),
				WinUwpAppsModelsModelHandler.CleanupResourcesAsync()
			};
			if (AppSettings.Stored.GetShowServicesPage().GetValueOrDefault())
			{
				list.Add(WinServicesTotalControllerService.CleanupResourcesAsync());
			}
			foreach (Task item in list)
			{
				await item;
			}
			try
			{
				if (BackEndService.IsEnabled19)
				{
					NVIDIAPageVMService nVIDIAPageVMService = NVIDIAPageVMServiceHandler.UpdateUi(enabled: false);
					int num = 0;
					while (nVIDIAPageVMService.IsEnabled && num++ <= 500)
					{
						Task.Delay(20).Wait();
					}
					nVIDIAPageVMService.OptimalClickCommand.Execute(null);
				}
			}
			catch
			{
			}
		});
	}

	public static async Task UpdateAsync5()
	{
		await UpdateAsync(enabled: false);
		if (!TweakingModeControllerService.GetInstance().Validate())
		{
			await Task.Run(() => AddEntryAsync(enabled: true));
			return;
		}
		await Task.Run(async delegate
		{
			List<Task> list = new List<Task>
			{
				TweaksResourceLoader.ApplyTypeAsync(typeof(BasicSettings)),
				TweaksResourceLoader.ApplyTypeAsyncType(typeof(TelemetryPage)),
				TweaksResourceLoader.ApplyTypeAsyncType(typeof(TasksPage)),
				TweaksResourceLoader.ApplyTypeAsync(typeof(PowerSettings)),
				TweaksResourceLoader.ApplyTypeAsync(typeof(RegistryTweaksPage)),
				TweaksResourceLoader.ApplyTypeAsync(typeof(CustomizationPage)),
				TweaksResourceLoader.ApplyTypeAsyncType(typeof(SecurityPage)),
				MsiSupportedDevicesModelHandler.CleanupResourcesAsync(),
				AnimationOpacityModelHandler.CleanupResourcesAsync2(),
				WinUwpAppsModelsModelHandler.CleanupResourcesAsync(),
				DeviceViewModelsModelHandler.CleanupResourcesAsync(),
				AutoRunsControllerService.CleanupResourcesAsync2()
			};
			if (AppSettings.Stored.GetShowServicesPage().GetValueOrDefault())
			{
				list.Add(WinServicesTotalControllerService.CleanupResourcesAsync());
			}
			foreach (Task item in list)
			{
				await item;
			}
			try
			{
				if (BackEndService.IsEnabled19)
				{
					NVIDIAPageVMService nVIDIAPageVMService = NVIDIAPageVMServiceHandler.UpdateUi(enabled: false);
					int num = 0;
					while (nVIDIAPageVMService.IsEnabled && num++ <= 500)
					{
						Task.Delay(20).Wait();
					}
					nVIDIAPageVMService.OptimalClickCommand.Execute(null);
				}
			}
			catch
			{
			}
		});
	}

	public static async Task UpdateAsync6()
	{
		if (!TweakingModeControllerService.GetInstance().Validate())
		{
			return;
		}
		await UpdateAsync(enabled: false);
		await Task.Run(async delegate
		{
			List<Task> list = new List<Task>
			{
				TweaksResourceLoader.ApplyTypeAsync(typeof(BasicSettings)),
				TweaksResourceLoader.ApplyTypeAsync(typeof(TelemetryPage)),
				TweaksResourceLoader.ApplyTypeAsync(typeof(TasksPage)),
				TweaksResourceLoader.ApplyTypeAsync(typeof(PowerSettings)),
				TweaksResourceLoader.ApplyTypeAsync(typeof(RegistryTweaksPage)),
				TweaksResourceLoader.ApplyTypeAsync(typeof(CustomizationPage)),
				TweaksResourceLoader.ApplyTypeAsync(typeof(SecurityPage)),
				MsiSupportedDevicesModelHandler.CleanupResourcesAsync2(),
				AnimationOpacityModelHandler.CleanupResourcesAsync3(),
				WinUwpAppsModelsModelHandler.CleanupResourcesAsync(),
				NetworkAdapterControllerService.UpdateAsync(),
				DeviceViewModelsModelHandler.CleanupResourcesAsync(),
				AutoRunsControllerService.CleanupResourcesAsync2()
			};
			if (AppSettings.Stored.GetShowServicesPage().GetValueOrDefault())
			{
				list.Add(WinServicesTotalControllerService.CleanupResourcesAsyncRoutedEventArgs(null));
			}
			foreach (Task item in list)
			{
				await item;
			}
			try
			{
				if (BackEndService.IsEnabled19)
				{
					NVIDIAPageVMService nVIDIAPageVMService = NVIDIAPageVMServiceHandler.UpdateUi(enabled: false);
					int num = 0;
					while (nVIDIAPageVMService.IsEnabled && num++ <= 500)
					{
						Task.Delay(20).Wait();
					}
					nVIDIAPageVMService.OptimalClickCommand.Execute(null);
				}
			}
			catch
			{
			}
		});
	}

	public static async Task UpdateAsync7()
	{
		if (!TweakingModeControllerService.GetInstance().Validate())
		{
			return;
		}
		await UpdateAsync(enabled: false);
		await Task.Run(async delegate
		{
			List<Task> list = new List<Task>
			{
				TweaksResourceLoader.ApplyTypeAsync(typeof(BasicSettings)),
				TweaksResourceLoader.ApplyTypeAsync(typeof(TelemetryPage)),
				TweaksResourceLoader.ApplyTypeAsync(typeof(TasksPage)),
				TweaksResourceLoader.ApplyTypeAsync(typeof(PowerSettings)),
				TweaksResourceLoader.ApplyTypeAsync(typeof(RegistryTweaksPage)),
				TweaksResourceLoader.ApplyTypeAsync(typeof(CustomizationPage)),
				TweaksResourceLoader.ApplyTypeAsync(typeof(SecurityPage)),
				BackupService3.CleanupResourcesAsync2(),
				MsiSupportedDevicesModelHandler.CleanupResourcesAsync2(),
				AnimationOpacityModelHandler.CleanupResourcesAsync2(),
				WinUwpAppsModelsModelHandler.CleanupResourcesAsync(),
				NetworkAdapterControllerService.UpdateAsync(),
				DeviceViewModelsModelHandler.CleanupResourcesAsync(),
				AutoRunsControllerService.CleanupResourcesAsync2()
			};
			if (AppSettings.Stored.GetShowServicesPage().GetValueOrDefault())
			{
				list.Add(WinServicesTotalControllerService.CleanupResourcesAsyncRoutedEventArgs(null));
			}
			foreach (Task item in list)
			{
				await item;
			}
			try
			{
				if (BackEndService.IsEnabled19)
				{
					NVIDIAPageVMService nVIDIAPageVMService = NVIDIAPageVMServiceHandler.UpdateUi(enabled: false);
					int num = 0;
					while (nVIDIAPageVMService.IsEnabled && num++ <= 500)
					{
						Task.Delay(20).Wait();
					}
					nVIDIAPageVMService.OptimalClickCommand.Execute(null);
				}
			}
			catch
			{
			}
		});
	}

	public static async Task UpdateAsync8()
	{
		if (QuestionViewModel == null)
		{
			return;
		}
		await Task.Run(async delegate
		{
			try
			{
				await UpdateAsync(enabled: false);
				if (!TweakingModeControllerService.GetInstance().Validate())
				{
					await AddEntryAsync(enabled: false);
				}
				else
				{
					List<Task> list = new List<Task>
					{
						TweaksResourceLoader.ApplyTypeAsyncType(typeof(BasicSettings)),
						TweaksResourceLoader.ApplyTypeAsyncType(typeof(TelemetryPage)),
						TweaksResourceLoader.ApplyTypeAsyncType(typeof(TasksPage)),
						TweaksResourceLoader.ApplyTypeAsyncType(typeof(PowerSettings)),
						TweaksResourceLoader.ApplyTypeAsync(typeof(RegistryTweaksPage)),
						TweaksResourceLoader.ApplyTypeAsyncType(typeof(CustomizationPage)),
						TweaksResourceLoader.ApplyTypeAsyncType(typeof(SecurityPage)),
						AnimationOpacityModelHandler.CleanupResourcesAsync2(),
						WinUwpAppsModelsModelHandler.CleanupResourcesAsync(),
						MsiSupportedDevicesModelHandler.CleanupResourcesAsync(),
						AutoRunsControllerService.CleanupResourcesAsync2()
					};
					foreach (Task item in list)
					{
						await item;
					}
					if (BackEndService.IsEnabled19 && QuestionViewModel.CreateQuestionModel("QNvidia2").IsChecked)
					{
						NVIDIAPageVMService nVIDIAPageVMService = NVIDIAPageVMServiceHandler.UpdateUi(enabled: false);
						int num = 0;
						while (nVIDIAPageVMService.IsEnabled && num++ <= 500)
						{
							await Task.Delay(20);
						}
						nVIDIAPageVMService.OptimalClickCommand.Execute(null);
					}
					if (QuestionViewModel.CreateQuestionModel("QGameBar").IsChecked)
					{
						(await TweaksResourceLoader.UpdateUiAsync(typeof(BasicSettings), flag: false)).FirstOrDefault((NameBModel nameBModel35) => nameBModel35.GetText4() == "GameBar")?.RunAction10();
					}
					if (QuestionViewModel.CreateQuestionModel("QAlttab").IsChecked)
					{
						(await TweaksResourceLoader.UpdateUiAsync(typeof(BasicSettings), flag: false)).FirstOrDefault((NameBModel nameBModel36) => nameBModel36.GetText4() == "FSO2")?.RunAction10();
					}
					if (QuestionViewModel.CreateQuestionModel("QXBOX").IsChecked)
					{
						(await TweaksResourceLoader.UpdateUiAsync(typeof(SecurityPage), flag: false)).FirstOrDefault((NameBModel nameBModel37) => nameBModel37.GetText4() == "setsfirewall")?.RunAction10();
						(await TweaksResourceLoader.UpdateUiAsync(typeof(TasksPage), flag: false)).FirstOrDefault((NameBModel nameBModel38) => nameBModel38.GetText4() == "TaskXBOX")?.RunAction10();
					}
					else
					{
						(await TweaksResourceLoader.UpdateUiAsync(typeof(SecurityPage), flag: false)).FirstOrDefault((NameBModel nameBModel39) => nameBModel39.GetText4() == "setsfirewall")?.RunAction12();
						(await TweaksResourceLoader.UpdateUiAsync(typeof(TasksPage), flag: false)).FirstOrDefault((NameBModel nameBModel40) => nameBModel40.GetText4() == "TaskXBOX")?.RunAction12();
					}
					if (QuestionViewModel.CreateQuestionModel("QVisuals2").IsChecked)
					{
						(await TweaksResourceLoader.UpdateUiAsync(typeof(CustomizationPage), flag: false)).FirstOrDefault((NameBModel nameBModel41) => nameBModel41.GetText4() == "ReduceVisuals")?.RunAction10();
					}
					else
					{
						(await TweaksResourceLoader.UpdateUiAsync(typeof(CustomizationPage), flag: false)).FirstOrDefault((NameBModel nameBModel42) => nameBModel42.GetText4() == "ReduceVisuals")?.RunAction12();
					}
					if (QuestionViewModel.CreateQuestionModel("QUpdates2").IsChecked)
					{
						(await TweaksResourceLoader.UpdateUiAsync(typeof(BasicSettings), flag: false)).FirstOrDefault((NameBModel nameBModel43) => nameBModel43.GetText4() == "PauseWindowsUpdates")?.RunAction13();
					}
					if (QuestionViewModel.CreateQuestionModel("QBluetooth").IsChecked)
					{
						MsiSupportedDevicesModel msiSupportedDevicesModel = MsiSupportedDevicesModelHandler.ResolveMsiSupportedDevicesModel(enabled: false);
						await MsiSupportedDevicesModelHandler.UpdateAsync();
						IconModel3 iconModel346 = msiSupportedDevicesModel.CustomDisableDevices.FirstOrDefault((IconModel3 iconModel344) => iconModel344.Name == "Bluetooth");
						if (iconModel346 != null)
						{
							iconModel346.IsDisabled = true;
						}
					}
					if (!QuestionViewModel.CreateQuestionModel("QPrinter").IsChecked)
					{
						MsiSupportedDevicesModel msiSupportedDevicesModel = MsiSupportedDevicesModelHandler.ResolveMsiSupportedDevicesModel(enabled: false);
						await MsiSupportedDevicesModelHandler.UpdateAsync();
						IconModel3 iconModel347 = msiSupportedDevicesModel.CustomDisableDevices.FirstOrDefault((IconModel3 iconModel345) => iconModel345.Name == "Print");
						if (iconModel347 != null)
						{
							iconModel347.IsDisabled = true;
						}
					}
				}
			}
			catch (Exception exception)
			{
				AppLogger.WarnString("Failed to apply survey addon tweaks", exception);
			}
		});
	}
}
