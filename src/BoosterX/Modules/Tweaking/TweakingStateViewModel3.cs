using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using BoosterX.Core;
using BoosterX.Modules.Tweaking.Modules;
using BoosterX.Modules.Tweaking.Modules.Debloat;
using BoosterX.Modules.Tweaking.Modules.Interrupts;
using BoosterX.Modules.Tweaking.Modules.Nvidia;

namespace BoosterX.Modules.Tweaking;

internal sealed class TweakingStateViewModel3
{
	public static EverythingModel EverythingModel = new EverythingModel();

	private static readonly SemaphoreSlim _semaphore = new SemaphoreSlim(1, 1);

	internal static async Task UpdateUiAsync()
	{
		await _semaphore.WaitAsync();
		try
		{
			await Application.Current.Dispatcher.InvokeAsync(delegate
			{
				EverythingModel.RunAction2();
				EverythingModel.Everything = Visibility.Collapsed;
				BackEndService.Count4 = 0;
			});
		}
		finally
		{
			_semaphore.Release();
		}
	}

	public static async void RunAction()
	{
		await _semaphore.WaitAsync();
		try
		{
			await Application.Current.Dispatcher.InvokeAsync(delegate
			{
				lock (TweakQueueManager.GetInstance().State)
				{
					EverythingModel.RunAction2();
					EverythingModel.NvidiaSettings = BackEndService.Count.ToString();
					Dictionary<Type, Dictionary<string, TweakQueueManager.RequiresProEntry>> dictionary = TweakQueueManager.GetInstance().GetDictionary();
					EverythingModel.Devices = (dictionary.Any((KeyValuePair<Type, Dictionary<string, TweakQueueManager.RequiresProEntry>> keyValuePair27) => keyValuePair27.Key == typeof(ChangingMsiService)) ? dictionary[typeof(ChangingMsiService)].Count().ToString() : "0");
					int num = (dictionary.Any((KeyValuePair<Type, Dictionary<string, TweakQueueManager.RequiresProEntry>> keyValuePair28) => keyValuePair28.Key == typeof(AutorunsTweakService)) ? dictionary[typeof(AutorunsTweakService)].Count((KeyValuePair<string, TweakQueueManager.RequiresProEntry> keyValuePair29) => keyValuePair29.Key.StartsWith("BackgroundProcessesSource:", StringComparison.Ordinal)) : 0);
					int num2 = (dictionary.Any((KeyValuePair<Type, Dictionary<string, TweakQueueManager.RequiresProEntry>> keyValuePair30) => keyValuePair30.Key == typeof(AutorunsTweakService)) ? dictionary[typeof(AutorunsTweakService)].Count((KeyValuePair<string, TweakQueueManager.RequiresProEntry> keyValuePair31) => !keyValuePair31.Key.StartsWith("BackgroundProcessesSource:", StringComparison.Ordinal)) : 0);
					int num3 = (dictionary.Any((KeyValuePair<Type, Dictionary<string, TweakQueueManager.RequiresProEntry>> keyValuePair32) => keyValuePair32.Key == typeof(ProcessService2)) ? dictionary[typeof(ProcessService2)].Count() : 0);
					int num4 = (dictionary.Any((KeyValuePair<Type, Dictionary<string, TweakQueueManager.RequiresProEntry>> keyValuePair33) => keyValuePair33.Key == typeof(BackgroundServiceDeleteTweakService)) ? dictionary[typeof(BackgroundServiceDeleteTweakService)].Count() : 0);
					EverythingModel.Autoruns = num2.ToString();
					EverythingModel.BackgroundProcesses = (num3 + num + num4).ToString();
					EverythingModel.NetworkAdapter = (dictionary.Any((KeyValuePair<Type, Dictionary<string, TweakQueueManager.RequiresProEntry>> keyValuePair34) => keyValuePair34.Key == typeof(WmiQueryService3)) ? dictionary[typeof(WmiQueryService3)].Count().ToString() : "0");
					EverythingModel.Audio = (dictionary.Any((KeyValuePair<Type, Dictionary<string, TweakQueueManager.RequiresProEntry>> keyValuePair35) => keyValuePair35.Key == typeof(AudioService)) ? dictionary[typeof(AudioService)].Count().ToString() : "0");
					if (dictionary.Any((KeyValuePair<Type, Dictionary<string, TweakQueueManager.RequiresProEntry>> keyValuePair36) => keyValuePair36.Key == typeof(JsonTweakService)))
					{
						EverythingModel.MyTweaks = dictionary[typeof(JsonTweakService)]?.Where((KeyValuePair<string, TweakQueueManager.RequiresProEntry> keyValuePair37) => MyTweaksControllerService.GetString().Any((string value10) => value10 == keyValuePair37.Key)).Count().ToString();
						EverythingModel.BasicSettings = dictionary[typeof(JsonTweakService)]?.Where((KeyValuePair<string, TweakQueueManager.RequiresProEntry> keyValuePair38) => TweaksResourceLoader.ResolveString(typeof(BasicSettings)).Any((string value60) => value60 == keyValuePair38.Key)).Count().ToString();
						EverythingModel.Customization = dictionary[typeof(JsonTweakService)]?.Where((KeyValuePair<string, TweakQueueManager.RequiresProEntry> keyValuePair39) => TweaksResourceLoader.ResolveString(typeof(CustomizationPage)).Any((string value8) => value8 == keyValuePair39.Key)).Count().ToString();
						EverythingModel.RegistryTweaks = dictionary[typeof(JsonTweakService)]?.Where((KeyValuePair<string, TweakQueueManager.RequiresProEntry> keyValuePair40) => TweaksResourceLoader.ResolveString(typeof(RegistryTweaksPage)).Any((string value62) => value62 == keyValuePair40.Key)).Count().ToString();
						EverythingModel.Privacy = dictionary[typeof(JsonTweakService)]?.Where((KeyValuePair<string, TweakQueueManager.RequiresProEntry> keyValuePair41) => TweaksResourceLoader.ResolveString(typeof(TelemetryPage)).Any((string value16) => value16 == keyValuePair41.Key)).Count().ToString();
						EverythingModel.Tasks = dictionary[typeof(JsonTweakService)]?.Where((KeyValuePair<string, TweakQueueManager.RequiresProEntry> keyValuePair42) => TweaksResourceLoader.ResolveString(typeof(TasksPage)).Any((string value58) => value58 == keyValuePair42.Key)).Count().ToString();
						EverythingModel.Features = dictionary[typeof(JsonTweakService)]?.Where((KeyValuePair<string, TweakQueueManager.RequiresProEntry> keyValuePair43) => BackupService3.GetString().Any((string value22) => value22 == keyValuePair43.Key)).Count().ToString();
						EverythingModel.Security = dictionary[typeof(JsonTweakService)]?.Where((KeyValuePair<string, TweakQueueManager.RequiresProEntry> keyValuePair44) => TweaksResourceLoader.ResolveString(typeof(SecurityPage)).Any((string value4) => value4 == keyValuePair44.Key)).Count().ToString();
						EverythingModel.Depreciated = dictionary[typeof(JsonTweakService)]?.Where((KeyValuePair<string, TweakQueueManager.RequiresProEntry> keyValuePair45) => TweaksResourceLoader.ResolveString(typeof(PlaceboPage)).Any((string value12) => value12 == keyValuePair45.Key)).Count().ToString();
					}
					else
					{
						EverythingModel.BasicSettings = "0";
						EverythingModel.Customization = "0";
						EverythingModel.RegistryTweaks = "0";
						EverythingModel.Privacy = "0";
						EverythingModel.Tasks = "0";
						EverythingModel.MyTweaks = "0";
						EverythingModel.Features = "0";
						EverythingModel.Security = "0";
						EverythingModel.Depreciated = "0";
					}
					int num5 = 0;
					num5 = 0 + (dictionary.Any((KeyValuePair<Type, Dictionary<string, TweakQueueManager.RequiresProEntry>> keyValuePair46) => keyValuePair46.Key == typeof(AppxService)) ? dictionary[typeof(AppxService)].Count() : 0);
					int num6 = num5;
					int num7 = (dictionary.Any((KeyValuePair<Type, Dictionary<string, TweakQueueManager.RequiresProEntry>> keyValuePair47) => keyValuePair47.Key == typeof(JsonTweakService)) ? dictionary[typeof(JsonTweakService)].Where((KeyValuePair<string, TweakQueueManager.RequiresProEntry> keyValuePair48) => TweaksResourceLoader.ResolveString(typeof(DebloatPage)).Any((string value2) => value2 == keyValuePair48.Key)).Count() : 0);
					EverythingModel.Debloat = (num6 + num7).ToString();
					int num8 = 0;
					num8 = 0 + (dictionary.Any((KeyValuePair<Type, Dictionary<string, TweakQueueManager.RequiresProEntry>> keyValuePair49) => keyValuePair49.Key == typeof(ChangingAffinityService)) ? dictionary[typeof(ChangingAffinityService)].Count() : 0);
					int num9 = num8;
					int num10 = (dictionary.Any((KeyValuePair<Type, Dictionary<string, TweakQueueManager.RequiresProEntry>> keyValuePair50) => keyValuePair50.Key == typeof(JsonTweakService)) ? dictionary[typeof(JsonTweakService)].Where((KeyValuePair<string, TweakQueueManager.RequiresProEntry> keyValuePair51) => TweaksResourceLoader.ResolveString(typeof(InterruptsPage)).Any((string value14) => value14 == keyValuePair51.Key)).Count() : 0);
					EverythingModel.Affinity = (num9 + num10).ToString();
					int num11 = 0;
					foreach (ServicesViewGroupModelsModel groupService in WinServicesTotalControllerService.GroupServicesModel.GroupServices)
					{
						foreach (ServicesViewGroupNameViewModel servicesViewGroupModel in groupService.ServicesViewGroupModels)
						{
							num11 += (servicesViewGroupModel.HasChanges ? 1 : 0);
						}
					}
					EverythingModel.Services = num11.ToString();
					EverythingModel.ServicesManager = (dictionary.Any((KeyValuePair<Type, Dictionary<string, TweakQueueManager.RequiresProEntry>> keyValuePair52) => keyValuePair52.Key == typeof(ServiceNameModel2)) ? dictionary[typeof(ServiceNameModel2)].Count().ToString() : "0");
					EverythingModel.Bios = (dictionary.Any((KeyValuePair<Type, Dictionary<string, TweakQueueManager.RequiresProEntry>> keyValuePair53) => keyValuePair53.Key == typeof(BiosServiceNameModel)) ? dictionary[typeof(BiosServiceNameModel)].Count().ToString() : "0");
					int num12 = 0;
					num12 = (dictionary.Any((KeyValuePair<Type, Dictionary<string, TweakQueueManager.RequiresProEntry>> keyValuePair54) => keyValuePair54.Key == typeof(JsonTweakService)) ? dictionary[typeof(JsonTweakService)].Where((KeyValuePair<string, TweakQueueManager.RequiresProEntry> keyValuePair55) => TweaksResourceLoader.ResolveString(typeof(PowerSettings)).Any((string value20) => value20 == keyValuePair55.Key)).Count() : 0);
					num12 += ((BackEndService.Text2 != string.Empty) ? 1 : 0);
					num12 += BackEndService.List3.Count();
					EverythingModel.PowerSettings = num12.ToString();
					EverythingModel.CleanUp = (dictionary.Any((KeyValuePair<Type, Dictionary<string, TweakQueueManager.RequiresProEntry>> keyValuePair56) => keyValuePair56.Key == typeof(CleanUpService2)) ? dictionary[typeof(CleanUpService2)].Count().ToString() : "0");
					BackEndService.Count4 = Convert.ToInt32(EverythingModel.MyTweaks) + Convert.ToInt32(EverythingModel.BasicSettings) + Convert.ToInt32(EverythingModel.Customization) + Convert.ToInt32(EverythingModel.NvidiaSettings) + Convert.ToInt32(EverythingModel.PowerSettings) + Convert.ToInt32(EverythingModel.Debloat) + Convert.ToInt32(EverythingModel.Services) + Convert.ToInt32(EverythingModel.ServicesManager) + Convert.ToInt32(EverythingModel.CleanUp) + Convert.ToInt32(EverythingModel.Privacy) + Convert.ToInt32(EverythingModel.RegistryTweaks) + Convert.ToInt32(EverythingModel.Autoruns) + Convert.ToInt32(EverythingModel.BackgroundProcesses) + Convert.ToInt32(EverythingModel.Affinity) + Convert.ToInt32(EverythingModel.Security) + Convert.ToInt32(EverythingModel.Devices) + Convert.ToInt32(EverythingModel.Depreciated) + Convert.ToInt32(EverythingModel.NetworkAdapter) + Convert.ToInt32(EverythingModel.Audio) + Convert.ToInt32(EverythingModel.Tasks) + Convert.ToInt32(EverythingModel.Features) + Convert.ToInt32(EverythingModel.Bios);
					EverythingModel.Everything = ((BackEndService.Count4 <= 0) ? Visibility.Collapsed : Visibility.Visible);
				}
			});
		}
		catch (Exception exception)
		{
			AppLogger.Error("[TweakingPageController] Failed to update optimization tweak counters", exception);
		}
		finally
		{
			_semaphore.Release();
		}
	}
}
