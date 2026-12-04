using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Management;
using System.Management.Automation;
using System.ServiceProcess;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using BoosterX.Core;
using BoosterX.Modules.Backup.Views;
using BoosterX.Modules.Common.Utils.UI;
using BoosterX.Modules.MainPage.Modules.BeginOptimization.Questionare;
using BoosterX.Modules.MainWindow;
using BoosterX.Modules.Proadvantages;
using BoosterX.Modules.Tweaking;
using Microsoft.Win32.TaskScheduler;
using XamlAnimatedGif;

namespace BoosterX.Modules.ExpApplying;

public sealed partial class ExpApplyingPage : Page
{
	public List<WhatWillBrakeModel> List = new List<WhatWillBrakeModel>();

	public List<string> List2 = new List<string>();

	private readonly List<CleanUpService2> _list = new List<CleanUpService2>();

	public int Count;

	public long Length;

	public int Count2;

	public string Text = string.Empty;

	public string Text2 = string.Empty;

	public string Text3 = string.Empty;

	private int _count;

	private int _count2;

	private int _count3;

	private bool _isEnabled;

	private bool _isEnabled2;

	private bool _isEnabled3;

	private bool _isEnabled4;

	public ExpApplyingPage()
	{
		InitializeComponent();
		base.Loaded += OnRoutedEvent;
		base.Loaded += StartAnalize;
		base.Unloaded += OnRoutedEvent2;
	}

	private void RunAction()
	{
		OptScroll.ScrollToEnd();
	}

	private void ResetState()
	{
		_list.Clear();
		WillBrakeItemControl.Items.Clear();
		List.Clear();
		List2.Clear();
		_isEnabled2 = false;
		_isEnabled = false;
		Length = 0L;
		Count = 0;
		AnalizeGrid.Opacity = 0.0;
		AnalizeGrid.Visibility = Visibility.Collapsed;
		AnalizeResultsGrid.Opacity = 0.0;
		AnalizeResultsGrid.Visibility = Visibility.Collapsed;
		OptimizationGrid.Opacity = 0.0;
		OptimizationGrid.Visibility = Visibility.Collapsed;
		OptimizationResultsGrid.Opacity = 0.0;
		OptimizationResultsGrid.Visibility = Visibility.Collapsed;
		TamperForAV.Visibility = Visibility.Collapsed;
		ProPaywallGrid.Opacity = 0.0;
		ProPaywallGrid.Visibility = Visibility.Collapsed;
		ProPaywallDescription.Text = string.Empty;
		RestartForAV.Visibility = Visibility.Collapsed;
		AVDisabled.Visibility = Visibility.Collapsed;
		ProAppliedBlock.Text = "0";
		ProUpsellBorder.Visibility = Visibility.Collapsed;
		ProUpsellTextBlock.Text = string.Empty;
		Count2 = 0;
		Text = "0";
		Text2 = "0";
		Text3 = "0";
		BackEndService.Count4 = 0;
		_count = 0;
		_count2 = 0;
		_count3 = 0;
	}

	private async void StartAnalize(object sender, RoutedEventArgs e)
	{
		if (_isEnabled3)
		{
			return;
		}
		_isEnabled3 = true;
		try
		{
			if (!BackEndService.IsEnabled)
			{
				return;
			}
			ResetState();
			if (AppSettings.Stored.GetDisableAV1().GetValueOrDefault() && AppSettings.Stored.GetDisableAV2().GetValueOrDefault())
			{
				BackEndService.Count4++;
				await base.Dispatcher.InvokeAsync(RunAction5);
				RunAction2();
				return;
			}
			await base.Dispatcher.InvokeAsync(RunAction6);
			if (TweakingStateViewModel2.IsEnabled)
			{
				await TweakingStateViewModel2.UpdateAsync8();
			}
			Dictionary<Type, Dictionary<string, TweakQueueManager.RequiresProEntry>> dictionary = TweakQueueManager.GetInstance().GetDictionary();
			Dictionary<Type, Dictionary<string, TweakQueueManager.RequiresProEntry>> dictionary2 = new Dictionary<Type, Dictionary<string, TweakQueueManager.RequiresProEntry>>();
			foreach (KeyValuePair<Type, Dictionary<string, TweakQueueManager.RequiresProEntry>> item in dictionary)
			{
				Dictionary<string, TweakQueueManager.RequiresProEntry> dictionary3 = item.Value.Where((KeyValuePair<string, TweakQueueManager.RequiresProEntry> keyValuePair17) => keyValuePair17.Value.GetFlag()).ToDictionary((KeyValuePair<string, TweakQueueManager.RequiresProEntry> keyValuePair18) => keyValuePair18.Key, (KeyValuePair<string, TweakQueueManager.RequiresProEntry> keyValuePair19) => keyValuePair19.Value);
				if (dictionary3.Count > 0)
				{
					dictionary2[item.Key] = dictionary3;
				}
			}
			List<TweakQueueManager.RequiresProEntry> source = dictionary.SelectMany((KeyValuePair<Type, Dictionary<string, TweakQueueManager.RequiresProEntry>> keyValuePair20) => keyValuePair20.Value.Values).ToList();
			List<TweakQueueManager.RequiresProEntry> list = dictionary2.SelectMany((KeyValuePair<Type, Dictionary<string, TweakQueueManager.RequiresProEntry>> keyValuePair21) => keyValuePair21.Value.Values).ToList();
			_count = source.Count((TweakQueueManager.RequiresProEntry requiresProEnt22) => requiresProEnt22.RequiresPro);
			_count2 = list.Count((TweakQueueManager.RequiresProEntry requiresProEnt23) => requiresProEnt23.RequiresPro);
			_count3 = Math.Max(0, _count - _count2);
			if (list.Count != 0 || _count <= 0)
			{
				foreach (KeyValuePair<Type, Dictionary<string, TweakQueueManager.RequiresProEntry>> item2 in dictionary2)
				{
					BackEndService.Count4 += item2.Value.Count;
				}
				await ApplyDictionaryAsync(dictionary2);
				if (dictionary2.TryGetValue(typeof(CleanUpService2), out var value))
				{
					_list.AddRange(value.Values.Select((TweakQueueManager.RequiresProEntry requiresProEnt24) => requiresProEnt24.GetBoosterXService4()).OfType<CleanUpService2>().Distinct());
				}
				int num = 0;
				while (BackEndService.IsEnabled22 && num++ <= 1000)
				{
					await System.Threading.Tasks.Task.Delay(20);
				}
				Count2 = (int)BackEndService.Amount;
				Text = (dictionary2.TryGetValue(typeof(AppxService), out var value2) ? value2.Count.ToString() : "0");
				Dictionary<string, TweakQueueManager.RequiresProEntry> value3;
				int num2 = 0 + (dictionary2.TryGetValue(typeof(JsonTweakService), out value3) ? value3.Count : 0);
				Text2 = (num2 + (dictionary2.TryGetValue(typeof(ChangingAffinityService), out var value4) ? value4.Count : 0)).ToString();
				Text3 = (dictionary2.TryGetValue(typeof(AutorunsTweakService), out var value5) ? value5.Where((KeyValuePair<string, TweakQueueManager.RequiresProEntry> keyValuePair25) => keyValuePair25.Value.GetValue().ToString() != "Enable").Count().ToString() : "0");
				bool isEnabled = false;
				if (dictionary2.TryGetValue(typeof(JsonTweakService), out var value6))
				{
					isEnabled = value6.Values.Any((TweakQueueManager.RequiresProEntry requiresProEnt26) => requiresProEnt26.GetBoosterXService4() is JsonTweakService jsonTweakService2 && jsonTweakService2.GetIsEditableDto()?.Name == "DefenderAndSmartScreenDebloat");
					TweakQueueManager.RequiresProEntry requiresProEntry = value6.Values.FirstOrDefault((TweakQueueManager.RequiresProEntry requiresProEnt27) => requiresProEnt27.GetBoosterXService4() is JsonTweakService jsonTweakService && jsonTweakService.GetIsEditableDto()?.Name == "DefenderName");
					if (requiresProEntry.GetBoosterXService4() != null && ((CustomValueModel2)requiresProEntry.GetValue()).GetText() == "BEST" && !AppSettings.Stored.GetDisableAV1().HasValue && !AppSettings.Stored.GetDisableAV2().HasValue && TweakCheckerService.FormatTextString("DEFENDER") != "BEST")
					{
						isEnabled = true;
						_isEnabled = true;
						AppSettings.Stored.SetDisableAV1(true);
						AppSettings.Stored.SetDisableAV2(false);
					}
				}
				await base.Dispatcher.InvokeAsync(RunAction8);
				await VisualUtils.GoDark(AnalizeGrid, 300);
				VisualUtils.MakeCollapsed(AnalizeGrid);
				if (!(List.Count > 0 || isEnabled))
				{
					RunAction2();
					return;
				}
				await base.Dispatcher.InvokeAsync(delegate
				{
					if (isEnabled)
					{
						AnimationBehavior.SetSourceUri(DefenderGif, new Uri("pack://application:,,,/BoosterX;component/Resources/Assets/Images/Apply/DisableTamper" + LocalizationService.GetString("CurrentLocalization") + ".gif"));
						DefenderGrid.Visibility = Visibility.Visible;
					}
					else
					{
						DefenderGrid.Visibility = Visibility.Collapsed;
					}
					ServicesAnalizeText.Visibility = ((List.Count <= 0) ? Visibility.Collapsed : Visibility.Visible);
				});
				VisualUtils.MakeVisible(AnalizeResultsGrid);
				VisualUtils.GoVisibleNoWait(AnalizeResultsGrid, 300);
			}
			else
			{
				await base.Dispatcher.InvokeAsync(RunAction7);
			}
		}
		catch (Exception exception)
		{
			AppLogger.Error("[ExpApplyingPage] StartAnalize failed during optimization analysis", exception);
		}
		finally
		{
			_isEnabled3 = false;
		}
	}

	private void RunAction2()
	{
		UpdateUiAsync().ApplyTask(flag: false);
	}

	private async System.Threading.Tasks.Task UpdateUiAsync()
	{
		await base.Dispatcher.InvokeAsync(ResetState2);
		if (_isEnabled && QueryWmi())
		{
			_isEnabled = false;
			_isEnabled2 = true;
			AppSettings.Stored.SetDisableAV1(null);
			AppSettings.Stored.SetDisableAV2(null);
			TweakQueueManager.GetInstance().CalculateValue("DefenderName");
		}
		TweakingStateViewModel2.IsEnabled = false;
		VisualUtils.MakeVisible(OptimizationGrid);
		VisualUtils.GoVisibleNoWait(OptimizationGrid, 300);
		foreach (CleanUpService2 item in _list)
		{
			item.RunAction4();
		}
		await BackEndService.UpdateAsync2();
		BackEndService.Text = string.Empty;
		await base.Dispatcher.InvokeAsync(AddEntry4);
		Length = _list.Sum((CleanUpService2 cleanUpService28) => cleanUpService28.GetNumber());
		try
		{
			TrashSizeBlock.Text = $"{(double)Math.Max(0L, Length) / 1024.0 / 1024.0:0.## MB}";
		}
		catch
		{
			TrashSizeBlock.Text = "0 MB";
		}
		System.Threading.Tasks.Task task = TweakingStateViewModel2.UpdateAsync(enabled: true);
		System.Threading.Tasks.Task task2 = System.Threading.Tasks.Task.Delay(TimeSpan.FromSeconds(10.0));
		await System.Threading.Tasks.Task.WhenAny(task, task2);
		await VisualUtils.GoDark(OptimizationGrid, 300);
		VisualUtils.MakeCollapsed(OptimizationGrid);
		BackEndService.IsEnabled = false;
		BackEndService.RunAction6();
	}

	private void RunAction3()
	{
		VisualUtils.GoVisibleVisNoWait(OptimizationResultsGrid);
	}

	private void RunAction4()
	{
		UpdateUiAsync2().ApplyTask(flag: false);
	}

	private async System.Threading.Tasks.Task UpdateUiAsync2()
	{
		bool isEnabled = false;
		await base.Dispatcher.InvokeAsync(delegate
		{
			isEnabled = base.IsVisible;
		});
		if (!isEnabled)
		{
			return;
		}
		int count = DoubleExtensions.CalculateValueInt32(1, 26);
		await base.Dispatcher.InvokeAsync(delegate
		{
			GLHFTB.Text = LocalizationService.GetString($"GLHFNEW{count}");
		});
		int count2 = (int)BackEndService.Amount - Count2;
		string text = ((count2 > 0) ? "+" : ((count2 < 0) ? "—" : string.Empty));
		await base.Dispatcher.InvokeAsync(delegate
		{
			BoostPercentBlock.Text = text + Math.Abs(count2) + "%";
		});
		try
		{
			((await BoosterX.Core.NavigationService.GetInstance().UpdateUiAsyncType(typeof(TweakingPage))) as TweakingPage).UpdateUi3();
		}
		catch
		{
		}
	}

	private async System.Threading.Tasks.Task ApplyDictionaryAsync(Dictionary<Type, Dictionary<string, TweakQueueManager.RequiresProEntry>> map)
	{
		await System.Threading.Tasks.Task.Run(delegate
		{
			try
			{
				if (map.Any((KeyValuePair<Type, Dictionary<string, TweakQueueManager.RequiresProEntry>> keyValuePair29) => keyValuePair29.Key == typeof(ServiceNameModel2) || keyValuePair29.Key == typeof(JsonTweakService) || keyValuePair29.Key == typeof(ChangingMsiService) || keyValuePair29.Key == typeof(ProcessService2) || keyValuePair29.Key == typeof(CustomNameModel2)))
				{
					AddEntry(map);
					AddEntryDictionary(map);
					AddEntry2(map);
					CleanupResources(map);
					AddEntry3();
					List = List.OrderBy((WhatWillBrakeModel whatWillBrakeM30) => whatWillBrakeM30.Sort).ToList();
					base.Dispatcher.Invoke(delegate
					{
						foreach (WhatWillBrakeModel item in List)
						{
							WillBrakeItemControl.Items.Add(item);
						}
					});
				}
			}
			catch
			{
			}
		});
	}

	private void AddEntry(Dictionary<Type, Dictionary<string, TweakQueueManager.RequiresProEntry>> map)
	{
		if (!map.TryGetValue(typeof(ServiceNameModel2), out var value))
		{
			return;
		}
		foreach (KeyValuePair<string, TweakQueueManager.RequiresProEntry> item in value)
		{
			try
			{
				if (item.Key != null && item.Value.GetBoosterXService4() is ServiceNameModel2 serviceNameModel)
				{
					serviceNameModel.RunActionString(item.Value.GetValue()?.ToString());
					if (serviceNameModel.NewStartMode.GetValueOrDefault() == ServiceStartMode.Disabled)
					{
						List2.Add(serviceNameModel.ServiceName);
						Count++;
					}
				}
			}
			catch
			{
			}
		}
	}

	private void OnClick(object sender, RoutedEventArgs e)
	{
		BoosterX.Core.NavigationService.GetInstance().Navigate<ProadvantagesPage>(BoosterX.Core.NavigationService.GetInstance().GetFrame(), flag: false);
	}

	private void AddEntryDictionary(Dictionary<Type, Dictionary<string, TweakQueueManager.RequiresProEntry>> map)
	{
		if (!map.TryGetValue(typeof(JsonTweakService), out var value))
		{
			return;
		}
		foreach (KeyValuePair<string, TweakQueueManager.RequiresProEntry> item in value)
		{
			if (item.Key == null)
			{
				continue;
			}
			CustomValueModel2 customValueModel = item.Value.GetValue() as CustomValueModel2;
			JsonTweakService jsonTweakService = item.Value.GetBoosterXService4() as JsonTweakService;
			if (customValueModel == null || jsonTweakService == null || !(customValueModel.GetText() == "BEST"))
			{
				continue;
			}
			IsEditableDto isEditableDto = jsonTweakService.GetIsEditableDto();
			if (isEditableDto == null)
			{
				continue;
			}
			List<string> willBrake = isEditableDto.WillBrake;
			if (!((willBrake != null) ? new bool?(ByteHelper.CreateBoolean(willBrake)) : null).GetValueOrDefault())
			{
				continue;
			}
			foreach (string item2 in jsonTweakService.GetIsEditableDto().WillBrake)
			{
				WhatWillBrakeModel whatWillBrakeModel = ResolveWhatWillBrakeModel(item2);
				if (!whatWillBrakeModel.TweaksNames.Contains(jsonTweakService.GetIsEditableDto().Name))
				{
					whatWillBrakeModel.TweaksNames.Add(jsonTweakService.GetIsEditableDto().Name);
				}
			}
		}
	}

	private void AddEntry2(Dictionary<Type, Dictionary<string, TweakQueueManager.RequiresProEntry>> map)
	{
		if (!map.TryGetValue(typeof(ChangingMsiService), out var value41))
		{
			return;
		}
		foreach (KeyValuePair<string, TweakQueueManager.RequiresProEntry> item in value41)
		{
			if (item.Key == null)
			{
				continue;
			}
			ChangingMsiService changingMsiService = item.Value.GetBoosterXService4() as ChangingMsiService;
			if (changingMsiService == null || changingMsiService.GetDeviceVMService().IsEnabled)
			{
				continue;
			}
			string value42 = string.Empty;
			if (changingMsiService.GetDeviceVMService().ClassName == "Bluetooth")
			{
				value42 = "WBBluetooth";
			}
			else if (changingMsiService.GetDeviceVMService().ClassName == "PrintQueue")
			{
				value42 = "WBPrinter";
			}
			else if (changingMsiService.GetDeviceVMService().ClassName == "WAN Miniport")
			{
				value42 = "WBADSL";
			}
			else if (changingMsiService.GetDeviceVMService().Id.ToLower().StartsWith("root\\umbus"))
			{
				value42 = "WBRDPWrapper";
			}
			else if (changingMsiService.GetDeviceVMService().Id.ToLower().StartsWith("root\\vdrvroot"))
			{
				value42 = "WBISOMounting";
			}
			else if (CoreUtility12.List2.Any((string value40) => changingMsiService.GetDeviceVMService().Id.StartsWith(value40, StringComparison.OrdinalIgnoreCase)))
			{
				value42 = "WBWSL3";
			}
			if (!string.IsNullOrEmpty(value42))
			{
				WhatWillBrakeModel whatWillBrakeModel = ResolveWhatWillBrakeModel(value42);
				if (!whatWillBrakeModel.DevicesNames.Contains(changingMsiService.GetDeviceVMService().Id))
				{
					whatWillBrakeModel.DevicesNames.Add(changingMsiService.GetDeviceVMService().Id);
				}
			}
		}
	}

	private void CleanupResources(Dictionary<Type, Dictionary<string, TweakQueueManager.RequiresProEntry>> map)
	{
		if (!map.TryGetValue(typeof(ProcessService2), out var value))
		{
			return;
		}
		foreach (KeyValuePair<string, TweakQueueManager.RequiresProEntry> item in value)
		{
			if (string.IsNullOrWhiteSpace(item.Key) || !(item.Value.GetValue() is DisplayNameModel displayNameModel))
			{
				continue;
			}
			foreach (string item2 in displayNameModel.GetList4() ?? new List<string>())
			{
				if (!string.IsNullOrWhiteSpace(item2))
				{
					WhatWillBrakeModel whatWillBrakeModel = ResolveWhatWillBrakeModel(item2);
					whatWillBrakeModel.WarningDescription = LocalizationService.GetString(StableIdModelManagerHelper.FormatText(item2));
					whatWillBrakeModel.AddEntryType(typeof(ProcessService2), item.Key);
				}
			}
		}
		if (!map.TryGetValue(typeof(CustomNameModel2), out var value2))
		{
			return;
		}
		foreach (KeyValuePair<string, TweakQueueManager.RequiresProEntry> item3 in value2)
		{
			if (string.IsNullOrWhiteSpace(item3.Key) || !(item3.Value.GetValue() is StableIdModelManagerEntry stableIdModelManagerEntry) || !stableIdModelManagerEntry.GetFlag() || stableIdModelManagerEntry.GetStableIdModelManager()?.GetStableIdModel() == null)
			{
				continue;
			}
			foreach (string item4 in StableIdModelManagerHelper.ResolveString(stableIdModelManagerEntry.GetStableIdModelManager()))
			{
				WhatWillBrakeModel whatWillBrakeModel2 = ResolveWhatWillBrakeModel(item4);
				whatWillBrakeModel2.WarningDescription = LocalizationService.GetString(StableIdModelManagerHelper.FormatText(item4));
				whatWillBrakeModel2.AddEntryType(typeof(CustomNameModel2), item3.Key);
				foreach (KeyModel4 item5 in stableIdModelManagerEntry.GetStableIdModelManager().GetList3().Where((KeyModel4 keyModel431) => keyModel431?.IsEnabled ?? false))
				{
					whatWillBrakeModel2.AddEntryType(typeof(AutorunsTweakService), "BackgroundProcessesSource:" + item5.Key);
				}
			}
		}
	}

	private void AddEntry3()
	{
		ObservableCollection<WinServiceWrapperViewModelService> allServices = WinServicesTotalControllerService.ResolveGroupServicesModel(enabled: false).AllServices;
		foreach (string item in List2)
		{
			foreach (WinServiceWrapperViewModelService item2 in allServices)
			{
				if (string.IsNullOrEmpty(item2.ServiceName) || !item2.ServiceName.Equals(item, StringComparison.OrdinalIgnoreCase) || item2.WinServiceViewModel.WillBrake == null)
				{
					continue;
				}
				foreach (string item3 in item2.WinServiceViewModel.WillBrake)
				{
					if (!string.IsNullOrEmpty(item3))
					{
						WhatWillBrakeModel whatWillBrakeModel = ResolveWhatWillBrakeModel(item3);
						if (!whatWillBrakeModel.ServicesNames.Contains(item))
						{
							whatWillBrakeModel.ServicesNames.Add(item);
						}
					}
				}
			}
		}
	}

	private WhatWillBrakeModel ResolveWhatWillBrakeModel(string value)
	{
		string text = LocalizationService.GetString(value);
		WhatWillBrakeModel whatWillBrakeModel = List.FirstOrDefault((WhatWillBrakeModel whatWillBrakeM14) => whatWillBrakeM14.WhatWillBrake == text);
		if (whatWillBrakeModel == null)
		{
			whatWillBrakeModel = new WhatWillBrakeModel(this)
			{
				WhatWillBrakeEng = value,
				WhatWillBrake = text,
				TweaksNames = new List<string>(),
				ServicesNames = new List<string>(),
				DevicesNames = new List<string>()
			};
			List.Add(whatWillBrakeModel);
		}
		return whatWillBrakeModel;
	}

	private void ContinueButton_Click(object sender, RoutedEventArgs e)
	{
		BoosterX.Modules.MainWindow.MainWindow mainWindow = (BoosterX.Modules.MainWindow.MainWindow)Window.GetWindow(this);
		if (mainWindow.TweakingButton.IsChecked.GetValueOrDefault())
		{
			BoosterX.Core.NavigationService.GetInstance().Navigate<TweakingPage>(BoosterX.Core.NavigationService.GetInstance().GetFrame(), flag: false);
		}
		else
		{
			mainWindow.TweakingButton.IsChecked = true;
		}
	}

	private async void ContinueButtonAnal_Click(object sender, RoutedEventArgs e)
	{
		try
		{
			await VisualUtils.GoDark(AnalizeResultsGrid, 300);
			VisualUtils.MakeCollapsed(AnalizeResultsGrid);
			RunAction2();
		}
		catch (Exception exception)
		{
			AppLogger.Error("[ExpApplyingPage] ContinueButtonAnal_Click failed to proceed with optimization", exception);
		}
	}

	private void DefenderButton_Click(object sender, RoutedEventArgs e)
	{
		ProcessUtilsHelper.LaunchProcess6("explorer windowsdefender://ThreatSettings");
	}

	private void OnClick_2(object sender, RoutedEventArgs e)
	{
		ResetState();
		if (CoreItem42.IsEnabled)
		{
			CoreItem42.IsEnabled = false;
			BoosterX.Core.NavigationService.GetInstance().Navigate<BackupchoosePage>(BoosterX.Core.NavigationService.GetInstance().GetFrame(), flag: false);
		}
		else if (TweakingStateViewModel2.IsEnabled)
		{
			BoosterX.Core.NavigationService.GetInstance().Navigate<QuestionPage>(BoosterX.Core.NavigationService.GetInstance().GetFrame(), flag: false);
		}
		else
		{
			BoosterX.Core.NavigationService.GetInstance().Navigate<TweakingPage>(BoosterX.Core.NavigationService.GetInstance().GetFrame(), flag: false);
		}
	}

	private void RestartButton_Click(object sender, RoutedEventArgs e)
	{
		Process.Start("shutdown.exe", "-r -t 0");
		Application.Current.Shutdown();
	}

	public static bool QueryWmi()
	{
		try
		{
			using PowerShell powerShell = PowerShell.Create();
			powerShell.AddScript("Get-MpComputerStatus | Select-Object -ExpandProperty IsTamperProtected");
			Collection<PSObject> collection = powerShell.Invoke();
			if (collection.Count > 0 && bool.TryParse(collection[0]?.ToString(), out var result))
			{
				return result;
			}
		}
		catch
		{
		}
		try
		{
			ManagementScope managementScope = new ManagementScope("\\\\.\\root\\Microsoft\\Windows\\Defender");
			managementScope.Connect();
			ObjectQuery query = new ObjectQuery("SELECT IsTamperProtected FROM MSFT_MpComputerStatus");
			ManagementObjectSearcher managementObjectSearcher = new ManagementObjectSearcher(managementScope, query);
			try
			{
				foreach (ManagementObject item in managementObjectSearcher.Get())
				{
					if (item["IsTamperProtected"] is bool result2)
					{
						return result2;
					}
				}
			}
			finally
			{
				((IDisposable)managementObjectSearcher).Dispose();
			}
		}
		catch
		{
		}
		return false;
	}

	private void OnRoutedEvent(object sender, RoutedEventArgs e)
	{
		BackEndService.Unsubscribe(RunAction);
		BackEndService.UnsubscribeEventCallback2(RunAction3);
		BackEndService.UnsubscribeEventCallback3(RunAction4);
		BackEndService.Subscribe(RunAction);
		BackEndService.SubscribeEventCallback2(RunAction3);
		BackEndService.SubscribeEventCallback3(RunAction4);
	}

	private void OnRoutedEvent2(object sender, RoutedEventArgs e)
	{
		BackEndService.Unsubscribe(RunAction);
		BackEndService.UnsubscribeEventCallback2(RunAction3);
		BackEndService.UnsubscribeEventCallback3(RunAction4);
	}

	private void RunAction5()
	{
		OverallTB.Text = BackEndService.Count4.ToString();
	}

	private void RunAction6()
	{
		AnalizeGrid.Visibility = Visibility.Visible;
		AnalizeGrid.Opacity = 1.0;
	}

	private void RunAction7()
	{
		AnalizeGrid.Opacity = 0.0;
		AnalizeGrid.Visibility = Visibility.Collapsed;
		AnalizeResultsGrid.Visibility = Visibility.Collapsed;
		OptimizationGrid.Visibility = Visibility.Collapsed;
		OptimizationResultsGrid.Visibility = Visibility.Collapsed;
		ProPaywallDescription.Text = string.Format(LocalizationService.GetString("ProOnlyTweaksDescription"), _count);
		ProPaywallGrid.Visibility = Visibility.Visible;
		ProPaywallGrid.Opacity = 1.0;
	}

	private void RunAction8()
	{
		OverallTB.Text = BackEndService.Count4.ToString();
	}

	private void ResetState2()
	{
		BackEndService.Items.Clear();
		OptItems.ItemsSource = null;
		OptItems.ItemsSource = BackEndService.Items;
	}

	private void AddEntry4()
	{
		RestartForFeatures.Visibility = ((!WinFeaturesService2.GetBoolean2()) ? Visibility.Collapsed : Visibility.Visible);
		FeatureApplyFailure.Visibility = ((!WinFeaturesService2.GetBoolean3()) ? Visibility.Collapsed : Visibility.Visible);
		if (AppSettings.Stored.GetDisableAV1().GetValueOrDefault() && AppSettings.Stored.GetDisableAV2().GetValueOrDefault())
		{
			AppSettings.Stored.SetDisableAV1(null);
			AppSettings.Stored.SetDisableAV2(null);
			AVDisabled.Visibility = Visibility.Visible;
		}
		else if (AppSettings.Stored.GetDisableAV1().GetValueOrDefault() && AppSettings.Stored.GetDisableAV2() == false)
		{
			TaskService taskService = new TaskService();
			try
			{
				string path = "BoosterXStartupTask";
				TaskDefinition taskDefinition = taskService.NewTask();
				taskDefinition.RegistrationInfo.Description = "Runs BoosterX.exe at system startup with admin rights for av disable";
				taskDefinition.Principal.RunLevel = TaskRunLevel.Highest;
				taskDefinition.Triggers.Add(new LogonTrigger());
				taskDefinition.Actions.Add(new ExecAction(AppSettings.Stored.GetLastLaunchLocation(), "-DisableAV"));
				taskService.RootFolder.RegisterTaskDefinition(path, taskDefinition);
			}
			finally
			{
				((IDisposable)taskService).Dispose();
			}
			RestartForAV.Visibility = Visibility.Visible;
		}
		if (_isEnabled2)
		{
			TamperForAV.Visibility = Visibility.Visible;
		}
		ServicesDisabledBlock.Text = Count.ToString();
		TweakAppliedBlock.Text = Text2;
		AutorunsRemovedBlock.Text = Text3;
		AppsDeletedBlock.Text = Text;
		if (_count > 0)
		{
			ProAppliedBlock.Text = _count2.ToString();
		}
		else
		{
			ProAppliedBlock.Text = "0";
		}
		if (_count3 > 0)
		{
			ProUpsellBorder.Visibility = Visibility.Visible;
			ProUpsellTextBlock.Text = string.Format(LocalizationService.GetString("ProUpsellMessage"), _count3);
		}
		else
		{
			ProUpsellBorder.Visibility = Visibility.Collapsed;
			ProUpsellTextBlock.Text = string.Empty;
		}
	}
}
