using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Management;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;
using BoosterX.Modules.AppFeatures.Modules.AmdPboTuner;
using BoosterX.Modules.AppFeatures.Modules.Cs2;
using BoosterX.Modules.Tweaking;
using BoosterX.Modules.Tweaking.Modules.Interrupts;
using BoosterX.UI;

namespace BoosterX.Core;

internal sealed class DeviceViewModelsModelHandler
{
	private static DeviceViewModelsModel _deviceViewModelsModel = new DeviceViewModelsModel();

	private static bool _isEnabled = false;

	private static bool _isEnabled2 = false;

	private static bool _isEnabled3 = false;

	public static DeviceViewModelsModel ResolveDeviceViewModelsModel(bool enabled)
	{
		if (!_isEnabled || enabled)
		{
			TweakQueueManager.GetInstance().RemoveEntry2<ChangingAffinityService>();
			_isEnabled2 = false;
			_isEnabled = true;
			RunAction();
		}
		return _deviceViewModelsModel;
	}

	public static void RunAction()
	{
		UpdateAsync().ApplyTask(flag: false);
	}

	private static async Task UpdateAsync()
	{
		if (_isEnabled3)
		{
			return;
		}
		_isEnabled3 = true;
		while (!BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.WmiQueryService.IsEnabled2)
		{
			await Task.Delay(200);
		}
		bool isEnabled = false;
		await Task.Run(async delegate
		{
			ObservableCollection<NameBModel> items = await TweaksResourceLoader.UpdateUiAsync(typeof(InterruptsPage), flag: true);
			List<AffinityModelModel> list = new List<AffinityModelModel>();
			AffinityModelModel affinityModelModel = null;
			try
			{
				ManagementObjectSearcher managementObjectSearcher = new ManagementObjectSearcher("SELECT * FROM Win32_VideoController");
				foreach (ManagementObject item in managementObjectSearcher.Get())
				{
					string text7 = item.GetPropertyValue("Description").ToString();
					if (text7.ToLower().Contains("intel") || text7.ToLower().Contains("amd") || text7.ToLower().Contains("nvidia") || text7.ToLower().Contains("radeon"))
					{
						string deviceTypeName = "GPU";
						DrawingImage drawingImage = LocalizationService.GetDrawingImage("GPUSvg");
						string path = item.GetPropertyValue("PNPDeviceID").ToString();
						string newAffinity = WmiQueryService4.ReadRegistryValue(item.GetPropertyValue("PNPDeviceID").ToString());
						list.Add(new AffinityModelModel(_deviceViewModelsModel)
						{
							Name = text7,
							DeviceTypeName = deviceTypeName,
							Icon = drawingImage,
							Path = path,
							NewAffinity = newAffinity
						});
					}
				}
				affinityModelModel = new AffinityModelModel(_deviceViewModelsModel)
				{
					Name = LocalizationService.GetString("Searching"),
					DeviceTypeName = "Mouse",
					Icon = LocalizationService.GetDrawingImage("MouseSvg")
				};
				list.Add(affinityModelModel);
				await Application.Current.Dispatcher.InvokeAsync(delegate
				{
					_deviceViewModelsModel.JsonTweaks = items;
					_deviceViewModelsModel.DeviceViewModels = new ObservableCollection<AffinityModelModel>(list);
					AffinityModelModel affinityModelModel2 = _deviceViewModelsModel.DeviceViewModels.FirstOrDefault((AffinityModelModel affinityModelM15) => affinityModelM15.NewAffinity != null);
					if (affinityModelModel2 != null)
					{
						affinityModelModel2.IsChecked = true;
					}
				});
				int num = 0;
				managementObjectSearcher = new ManagementObjectSearcher("SELECT * FROM Win32_USBController");
				foreach (ManagementObject item2 in managementObjectSearcher.Get().Cast<ManagementObject>())
				{
					string value = item2["Description"].ToString();
					if (value.Validate("host") || value.Validate("хост"))
					{
						num++;
					}
				}
				if (num == 1)
				{
					foreach (ManagementObject item3 in managementObjectSearcher.Get().Cast<ManagementObject>())
					{
						string value2 = item3["Description"].ToString();
						if (value2.Validate("host") || value2.Validate("хост"))
						{
							string text2 = LocalizationService.GetString("mousehostcontroller");
							string text4 = item3.GetPropertyValue("PNPDeviceID").ToString();
							string text6 = WmiQueryService4.ReadRegistryValue(item3.GetPropertyValue("PNPDeviceID").ToString());
							await Application.Current.Dispatcher.InvokeAsync(delegate
							{
								affinityModelModel.Name = text2;
								affinityModelModel.Path = text4;
								affinityModelModel.NewAffinity = text6;
							});
							isEnabled = true;
							break;
						}
					}
				}
				managementObjectSearcher = new ManagementObjectSearcher("SELECT * FROM win32_pointingdevice");
				foreach (ManagementObject item4 in managementObjectSearcher.Get().Cast<ManagementObject>())
				{
					if (isEnabled)
					{
						break;
					}
					ManagementObject managementObject2 = item4;
					try
					{
						while (!isEnabled)
						{
							string value3 = WmiQueryService4.QueryWmi(managementObject2);
							managementObject2 = WmiQueryService4.QueryWmiString(value3);
							if (managementObject2.GetPropertyValue("Description").ToString().Validate("I2C"))
							{
								break;
							}
							foreach (string item5 in BoosterXService.List9)
							{
								if (isEnabled)
								{
									break;
								}
								if (managementObject2.GetPropertyValue("Description").ToString().Validate(item5))
								{
									string text = LocalizationService.GetString("mousehostcontroller");
									string text3 = managementObject2.GetPropertyValue("PNPDeviceID").ToString();
									string text5 = WmiQueryService4.ReadRegistryValue(managementObject2.GetPropertyValue("PNPDeviceID").ToString());
									await Application.Current.Dispatcher.InvokeAsync(delegate
									{
										affinityModelModel.Name = text;
										affinityModelModel.Path = text3;
										affinityModelModel.NewAffinity = text5;
									});
									isEnabled = true;
								}
							}
						}
					}
					catch (Exception exception)
					{
						AppLogger.WarnString("Failed to traverse mouse device parent hierarchy", exception);
					}
				}
			}
			catch (Exception exception2)
			{
				AppLogger.WarnString("Failed to build interrupts page device view models", exception2);
			}
			try
			{
				if (!isEnabled && affinityModelModel != null)
				{
					list.Remove(affinityModelModel);
				}
				await Application.Current.Dispatcher.InvokeAsync(delegate
				{
					_deviceViewModelsModel.JsonTweaks = items;
					_deviceViewModelsModel.DeviceViewModels = new ObservableCollection<AffinityModelModel>(list);
				});
			}
			catch (Exception exception3)
			{
				AppLogger.WarnString("Failed to finalize interrupts page view model loading", exception3);
			}
			finally
			{
				_isEnabled2 = true;
				_isEnabled3 = false;
			}
		});
	}

	internal static bool Validate()
	{
		return LicenseStateStore.IsProActive();
	}

	public static async Task CleanupResourcesAsync()
	{
		if (!Validate() || !AppSettings.Stored.GetShowAffinityPage().GetValueOrDefault())
		{
			return;
		}
		ResolveDeviceViewModelsModel(enabled: false);
		await UpdateAsync2();
		if (BackEndService.IsEnabled4)
		{
			try
			{
				_deviceViewModelsModel.JsonTweaks.Where((NameBModel nameBModel16) => nameBModel16.GetText4() == "LockInterruptRouting").First().RunAction10();
			}
			catch (Exception exception)
			{
				AppLogger.WarnString("Failed to apply LockInterruptRouting tweak", exception);
			}
		}
		bool isEnabled = BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.WmiQueryService.IsEnabled;
		int count2 = BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.WmiQueryService.Count;
		List<CoreModel4> list = BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.WmiQueryService.List.GroupBy((CoreModel4 coreModel417) => coreModel417.Core).Select((IGrouping<int, CoreModel4> grouping18) => grouping18.OrderBy((CoreModel4 coreModel419) => coreModel419.Thread).First()).OrderBy((CoreModel4 coreModel420) => coreModel420.Core)
			.ToList();
		int? count = list.Select((CoreModel4 coreModel421) => coreModel421.GetNullable()).FirstOrDefault((int? value22) => value22.HasValue);
		if (count.HasValue)
		{
			list = list.Where((CoreModel4 coreModel429) => coreModel429.GetNullable() == count).ToList();
		}
		if (count2 == 2 && isEnabled)
		{
			foreach (AffinityModelModel deviceViewModel in _deviceViewModelsModel.DeviceViewModels)
			{
				deviceViewModel.IsEnabled2 = false;
				AffinityModelModel affinityModelModel2 = deviceViewModel;
				string newAffinity = ((!(deviceViewModel.DeviceTypeName == "Mouse")) ? "default" : "2");
				affinityModelModel2.NewAffinity = newAffinity;
			}
			return;
		}
		if (count2 == 2 && !isEnabled)
		{
			foreach (AffinityModelModel deviceViewModel2 in _deviceViewModelsModel.DeviceViewModels)
			{
				deviceViewModel2.IsEnabled2 = false;
				AffinityModelModel affinityModelModel2 = deviceViewModel2;
				string newAffinity = ((!(deviceViewModel2.DeviceTypeName == "Mouse")) ? "default" : "1");
				affinityModelModel2.NewAffinity = newAffinity;
			}
			return;
		}
		int num = 0;
		foreach (AffinityModelModel affinityModelModel in _deviceViewModelsModel.DeviceViewModels)
		{
			if (!BoosterXService.List4.Any((string value12) => affinityModelModel.Name.ToLower().Contains(value12)))
			{
				string newAffinity = affinityModelModel.DeviceTypeName;
				int num2 = ((newAffinity == "GPU") ? (list.Skip(1).FirstOrDefault()?.Thread ?? list.First().Thread) : ((newAffinity == "Mouse") ? (list.Skip(2).FirstOrDefault()?.Thread ?? list.Last().Thread) : list[num++ % list.Count].Thread));
				int num3 = num2;
				affinityModelModel.IsEnabled2 = false;
				affinityModelModel.NewAffinity = num3.ToString();
			}
		}
	}

	public static async Task CleanupResourcesAsync2()
	{
		await UpdateAsync2();
		if (BackEndService.IsEnabled4)
		{
			try
			{
				_deviceViewModelsModel.JsonTweaks.Where((NameBModel nameBModel23) => nameBModel23.GetText4() == "LockInterruptRouting").First().RunAction12();
			}
			catch (Exception exception)
			{
				AppLogger.WarnString("Failed to reset LockInterruptRouting tweak", exception);
			}
		}
		foreach (AffinityModelModel deviceViewModel in _deviceViewModelsModel.DeviceViewModels)
		{
			deviceViewModel.IsEnabled2 = false;
			deviceViewModel.NewAffinity = "default";
		}
	}

	public static async Task UpdateAsync2()
	{
		int num = 0;
		while (!_isEnabled2)
		{
			await Task.Delay(40);
			if (num > 1000)
			{
				break;
			}
			num++;
		}
	}

	public static async Task<List<TypeDto2>> GetListAsync()
	{
		List<TypeDto2> list = new List<TypeDto2>();
		try
		{
			ResolveDeviceViewModelsModel(enabled: false);
			await UpdateAsync2();
			foreach (AffinityModelModel deviceViewModel in _deviceViewModelsModel.DeviceViewModels)
			{
				list.Add(new TypeDto2
				{
					Type = AutorunsMode.Affinity,
					Name = deviceViewModel.Name,
					State = deviceViewModel.Affinity
				});
			}
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("Failed to get interrupt affinity profile models", exception);
		}
		return list;
	}
}
