using System.Collections.ObjectModel;
using System.Linq;
using BoosterX.Core;
using BoosterX.Modules.AppFeatures.Modules.AmdPboTuner;
using BoosterX.Modules.AppFeatures.Modules.Bios;
using BoosterX.Modules.AppFeatures.Modules.BottleneckChecker;
using BoosterX.Modules.AppFeatures.Modules.ContextMenuEditor;
using BoosterX.Modules.AppFeatures.Modules.CpuPerformanceStack;
using BoosterX.Modules.AppFeatures.Modules.EventX;
using BoosterX.Modules.AppFeatures.Modules.GameModeX;
using BoosterX.Modules.AppFeatures.Modules.GameReadyX;
using BoosterX.Modules.AppFeatures.Modules.HardwareMonitor;
using BoosterX.Modules.AppFeatures.Modules.Ifeo;
using BoosterX.Modules.AppFeatures.Modules.InternetTest;
using BoosterX.Modules.AppFeatures.Modules.Msi;
using BoosterX.Modules.AppFeatures.Modules.ProcessX;
using BoosterX.Modules.AppFeatures.Modules.Steam;
using BoosterX.Modules.AppFeatures.Modules.TrustedRun;
using BoosterX.Modules.MainWindow;

namespace BoosterX.Modules.AppFeatures.Modules.StoreX;

public sealed class InternetTestService
{
	public sealed class AppFeatureVMsItem : ObservableViewModelBase
	{
		private ObservableCollection<IsPolicyEnabledModel> _appFeatureVMs = new ObservableCollection<IsPolicyEnabledModel>();

		public ObservableCollection<IsPolicyEnabledModel> AppFeatureVMs
		{
			get
			{
				return _appFeatureVMs;
			}
			set
			{
				_appFeatureVMs = value;
				OnPropertyChanged("AppFeatureVMs");
			}
		}
	}

	private static AppFeatureVMsItem _appFeatureVMsItem;

	public static AppFeatureVMsItem GetAppFeatureVMsItem()
	{
		if (_appFeatureVMsItem == null)
		{
			_appFeatureVMsItem = new AppFeatureVMsItem();
		}
		_appFeatureVMsItem.AppFeatureVMs.Clear();
		_appFeatureVMsItem.AppFeatureVMs.Add(new IsPolicyEnabledModel
		{
			BackgroundMain = "/Resources/Assets/Images/Apps/StoreMain.jpg",
			Text = "StoreX",
			NavigateTo = new RelayCommand(delegate
			{
				AppSettings.Stored.SetLastOpenedApp("StoreX");
				RunAction3();
				if (!AppSettings.Stored.GetDoNotShowStoreXFirstPage().GetValueOrDefault() && !StoreXPage.Validate())
				{
					NavigationService.GetInstance().Navigate<StoreXWelcomePage>(NavigationService.GetInstance().GetFrame(), flag: false);
				}
				else
				{
					NavigationService.GetInstance().Navigate<StoreXPage>(NavigationService.GetInstance().GetFrame(), flag: false);
				}
			})
		});
		_appFeatureVMsItem.AppFeatureVMs.Add(new IsPolicyEnabledModel
		{
			BackgroundMain = "/Resources/Assets/Images/Apps/GMXMain.jpg",
			Text = "GMX",
			NavigateTo = new RelayCommand(delegate
			{
				AppSettings.Stored.SetLastOpenedApp("GMX");
				RunAction3();
				NavigationService.GetInstance().Navigate<BoosterX.Modules.AppFeatures.Modules.GameModeX.GameModeX>(NavigationService.GetInstance().GetFrame(), flag: false);
			})
		});
		_appFeatureVMsItem.AppFeatureVMs.Add(new IsPolicyEnabledModel
		{
			BackgroundMain = "/Resources/Assets/Images/Apps/ProcessXMain.jpg",
			Text = "ProcessX",
			NavigateTo = new RelayCommand(delegate
			{
				AppSettings.Stored.SetLastOpenedApp("ProcessX");
				RunAction3();
				NavigationService.GetInstance().Navigate<BoosterX.Modules.AppFeatures.Modules.ProcessX.ProcessX>(NavigationService.GetInstance().GetFrame(), flag: false);
			})
		});
		_appFeatureVMsItem.AppFeatureVMs.Add(new IsPolicyEnabledModel
		{
			BackgroundMain = "/Resources/Assets/Images/Apps/TrustedRunMain.jpg",
			Text = "Trusted Run",
			NavigateTo = new RelayCommand(delegate
			{
				AppSettings.Stored.SetLastOpenedApp("Trusted Run");
				RunAction3();
				NavigationService.GetInstance().Navigate<TrustedRunPage>(NavigationService.GetInstance().GetFrame(), flag: false);
			})
		});
		_appFeatureVMsItem.AppFeatureVMs.Add(new IsPolicyEnabledModel
		{
			BackgroundMain = "/Resources/Assets/Images/Apps/InternetTestMain.jpg",
			Text = "InternetTest",
			NavigateTo = new RelayCommand(delegate
			{
				AppSettings.Stored.SetLastOpenedApp("InternetTest");
				RunAction3();
				NavigationService.GetInstance().Navigate<InternetTestPage>(NavigationService.GetInstance().GetFrame(), flag: false);
			})
		});
		_appFeatureVMsItem.AppFeatureVMs.Add(new IsPolicyEnabledModel
		{
			BackgroundMain = "/Resources/Assets/Images/Apps/GRXMain.jpg",
			Text = "GameReadyX",
			NavigateTo = new RelayCommand(delegate
			{
				AppSettings.Stored.SetLastOpenedApp("GameReadyX");
				RunAction3();
				NavigationService.GetInstance().Navigate<SAPage>(NavigationService.GetInstance().GetFrame(), flag: false);
			})
		});
		_appFeatureVMsItem.AppFeatureVMs.Add(new IsPolicyEnabledModel
		{
			BackgroundMain = "/Resources/Assets/Images/Launchers/SteamMain.jpg",
			Text = "Steam",
			NavigateTo = new RelayCommand(delegate
			{
				AppSettings.Stored.SetLastOpenedApp("Steam");
				RunAction3();
				NavigationService.GetInstance().Navigate<SteamOptimizationPage>(NavigationService.GetInstance().GetFrame(), flag: false);
			})
		});
		_appFeatureVMsItem.AppFeatureVMs.Add(new IsPolicyEnabledModel
		{
			BackgroundMain = "/Resources/Assets/Images/Apps/Bottleneck.jpg",
			Text = "BottleneckChecker",
			NavigateTo = new RelayCommand(delegate
			{
				AppSettings.Stored.SetLastOpenedApp("BottleneckChecker");
				RunAction3();
				NavigationService.GetInstance().Navigate<BottleneckCheckerPage>(NavigationService.GetInstance().GetFrame(), flag: false);
			})
		});
		_appFeatureVMsItem.AppFeatureVMs.Add(new IsPolicyEnabledModel
		{
			BackgroundMain = "/Resources/Assets/Images/Apps/CPUStack.jpg",
			Text = "CPU Performance Stack",
			NavigateTo = new RelayCommand(delegate
			{
				AppSettings.Stored.SetLastOpenedApp("CPU Performance Stack");
				RunAction3();
				NavigationService.GetInstance().Navigate<CpuPerformanceStackPage>(NavigationService.GetInstance().GetFrame(), flag: false);
			})
		});
		_appFeatureVMsItem.AppFeatureVMs.Add(new IsPolicyEnabledModel
		{
			BackgroundMain = "/Resources/Assets/Images/Apps/EventX.jpg",
			Text = "EventX",
			NavigateTo = new RelayCommand(delegate
			{
				AppSettings.Stored.SetLastOpenedApp("EventX");
				RunAction3();
				NavigationService.GetInstance().Navigate<EventXPage>(NavigationService.GetInstance().GetFrame(), flag: false);
			})
		});
		_appFeatureVMsItem.AppFeatureVMs.Add(new IsPolicyEnabledModel
		{
			BackgroundMain = "/Resources/Assets/Images/Apps/AMDPBOTuner.jpg",
			Text = "AMD PBO Tuner",
			NavigateTo = new RelayCommand(delegate
			{
				AppSettings.Stored.SetLastOpenedApp("AMD PBO Tuner");
				RunAction3();
				if (AppSettings.Stored.GetDoNotShowAmdPboFirstPage().GetValueOrDefault())
				{
					NavigationService.GetInstance().Navigate<AmdPboTunerPage>(NavigationService.GetInstance().GetFrame(), flag: false);
				}
				else
				{
					NavigationService.GetInstance().Navigate<AmdPboWelcomePage>(NavigationService.GetInstance().GetFrame(), flag: false);
				}
			})
		});
		_appFeatureVMsItem.AppFeatureVMs.Add(new IsPolicyEnabledModel
		{
			BackgroundMain = "/Resources/Assets/Images/Apps/Monitoring.jpg",
			Text = "Hardware Monitor",
			NavigateTo = new RelayCommand(delegate
			{
				AppSettings.Stored.SetLastOpenedApp("Hardware Monitor");
				RunAction3();
				NavigationService.GetInstance().Navigate<HardwareMonitorPage>(NavigationService.GetInstance().GetFrame(), flag: false);
			})
		});
		_appFeatureVMsItem.AppFeatureVMs.Add(new IsPolicyEnabledModel
		{
			BackgroundMain = "/Resources/Assets/Images/Apps/ContextMenu.jpg",
			Text = "Context Menu Editor",
			NavigateTo = new RelayCommand(delegate
			{
				AppSettings.Stored.SetLastOpenedApp("Context Menu Editor");
				RunAction3();
				NavigationService.GetInstance().Navigate<ContextMenuEditorPage>(NavigationService.GetInstance().GetFrame(), flag: false);
			})
		});
		AddEntry();
		RemoveEntry();
		return _appFeatureVMsItem;
	}

	private static void AddEntry()
	{
		_appFeatureVMsItem.AppFeatureVMs.Add(new IsPolicyEnabledModel
		{
			BackgroundMain = "/Resources/Assets/Images/Apps/DeviceControlMain.jpg",
			Text = "MSI Mode Tool",
			NavigateTo = new RelayCommand(delegate
			{
				AppSettings.Stored.SetLastOpenedApp("MSI");
				RunAction3();
				NavigationService.GetInstance().Navigate<MsiPage>(NavigationService.GetInstance().GetFrame(), flag: false);
			})
		});
		if (AppSettings.Stored.GetShowIFEOPage().GetValueOrDefault())
		{
			_appFeatureVMsItem.AppFeatureVMs.Add(new IsPolicyEnabledModel
			{
				BackgroundMain = "/Resources/Assets/Images/Apps/IFEOMain.jpg",
				Text = "IFEO Manager",
				NavigateTo = new RelayCommand(delegate
				{
					AppSettings.Stored.SetLastOpenedApp("IFEO");
					RunAction3();
					NavigationService.GetInstance().Navigate<IfeoPage>(NavigationService.GetInstance().GetFrame(), flag: false);
				})
			});
		}
		_appFeatureVMsItem.AppFeatureVMs.Add(new IsPolicyEnabledModel
		{
			BackgroundMain = "/Resources/Assets/Images/Apps/BIOS.jpg",
			Text = "BIOS",
			NavigateTo = new RelayCommand(delegate
			{
				AppSettings.Stored.SetLastOpenedApp("BIOS");
				RunAction3();
				NavigationService.GetInstance().Navigate<BiosModulePage>(NavigationService.GetInstance().GetFrame(), flag: false);
			})
		});
	}

	private static void RunAction(string value)
	{
		if (_appFeatureVMsItem == null)
		{
			return;
		}
		for (int num = _appFeatureVMsItem.AppFeatureVMs.Count - 1; num >= 0; num--)
		{
			if (_appFeatureVMsItem.AppFeatureVMs[num].Text == value)
			{
				_appFeatureVMsItem.AppFeatureVMs.RemoveAt(num);
			}
		}
	}

	public static void RunAction2()
	{
		if (_appFeatureVMsItem != null)
		{
			GetAppFeatureVMsItem();
		}
	}

	private static void RemoveEntry()
	{
		foreach (IsPolicyEnabledModel item in _appFeatureVMsItem.AppFeatureVMs.ToList())
		{
			if (!ClientConfigManifestService.GetInstance().Validate("app-feature", item.Text))
			{
				_appFeatureVMsItem.AppFeatureVMs.Remove(item);
				continue;
			}
			item.IsPolicyEnabled = ClientConfigManifestService.GetInstance().ValidateString("app-feature", item.Text);
			item.PolicyReason = ClientConfigManifestService.GetInstance().FormatText("app-feature", item.Text);
		}
	}

	public static void RunAction3()
	{
		BoosterX.Modules.MainWindow.MainWindow mainWindow = NavigationService.GetInstance().UpdateUi2();
		if (mainWindow.AppsButton.IsChecked == false)
		{
			BackEndService.IsEnabled23 = true;
			mainWindow.AppsButton.IsChecked = true;
			BackEndService.IsEnabled23 = false;
		}
	}
}
