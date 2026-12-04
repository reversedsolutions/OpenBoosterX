using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;
using BoosterX.Modules.Common.Utils.UI;
using BoosterX.Modules.ExpApplying;
using Material.Icons;

namespace BoosterX.Core;

public sealed class WhatWillBrakeModel : ObservableViewModelBase
{
	private ExpApplyingPage _expApplyingPage;

	private RelayCommand _cancel;

	private double _opacity = 1.0;

	private Visibility _visibility;

	private string _statusText = string.Empty;

	private SolidColorBrush _statusColor = VisualUtils.mainColor;

	private double _statusOpacity;

	public string WhatWillBrake { get; set; }

	public string WhatWillBrakeEng { get; set; }

	public List<string> ServicesNames { get; set; } = new List<string>();


	public List<string> TweaksNames { get; set; } = new List<string>();


	public List<string> DevicesNames { get; set; } = new List<string>();


	public Dictionary<Type, List<string>> BackgroundActivityTweaks { get; } = new Dictionary<Type, List<string>>();


	public string WarningDescription { get; set; } = string.Empty;


	public Visibility ReasonPrefixVisibility
	{
		get
		{
			if (!string.IsNullOrWhiteSpace(WarningDescription))
			{
				return Visibility.Collapsed;
			}
			return Visibility.Visible;
		}
	}

	public string DisablingServicesName
	{
		get
		{
			if (!string.IsNullOrWhiteSpace(WarningDescription))
			{
				return WarningDescription;
			}
			List<string> list = new List<string>();
			foreach (string servicesName in ServicesNames)
			{
				list.Add(LocalizationService.GetString("Service") + " " + WindowsServiceHelper.ConfigureWindowsService(servicesName));
			}
			foreach (string tweaksName in TweaksNames)
			{
				list.Add(LocalizationService.GetString("Setting") + " " + LocalizationService.GetString(tweaksName));
			}
			foreach (string devicesName in DevicesNames)
			{
				list.Add(LocalizationService.GetString("Device") + " " + devicesName);
			}
			return string.Join("\n", list);
		}
	}

	public RelayCommand Cancel => _cancel ?? (_cancel = new RelayCommand(ExecuteCancel));

	public SolidColorBrush Color
	{
		get
		{
			if (!string.IsNullOrWhiteSpace(WarningDescription))
			{
				return VisualUtils.yellowColor;
			}
			if (CoreItem19.CategoriesItem2.TryGetValueString(WhatWillBrakeEng, out var brush))
			{
				return brush;
			}
			return VisualUtils.mainColor;
		}
	}

	public int Sort
	{
		get
		{
			if (Color == VisualUtils.redColor)
			{
				return 1;
			}
			if (Color == VisualUtils.yellowColor)
			{
				return 2;
			}
			if (Color == VisualUtils.mainColor)
			{
				return 3;
			}
			return 4;
		}
	}

	public MaterialIconKind Icon => GetMaterialIconKind();

	public double Opacity
	{
		get
		{
			return _opacity;
		}
		set
		{
			_opacity = value;
			OnPropertyChanged("Opacity");
		}
	}

	public Visibility Visibility
	{
		get
		{
			return _visibility;
		}
		set
		{
			_visibility = value;
			OnPropertyChanged("Visibility");
		}
	}

	public string StatusText
	{
		get
		{
			return _statusText;
		}
		set
		{
			_statusText = value;
			OnPropertyChanged("StatusText");
		}
	}

	public SolidColorBrush StatusColor
	{
		get
		{
			return _statusColor;
		}
		set
		{
			_statusColor = value;
			OnPropertyChanged("StatusColor");
		}
	}

	public double StatusOpacity
	{
		get
		{
			return _statusOpacity;
		}
		set
		{
			_statusOpacity = value;
			OnPropertyChanged("StatusOpacity");
		}
	}

	public WhatWillBrakeModel(ExpApplyingPage expApplyingPage)
	{
		_expApplyingPage = expApplyingPage;
	}

	public void AddEntry()
	{
		if (Visibility == Visibility.Collapsed)
		{
			return;
		}
		List<string> list = new List<string>();
		Dictionary<Type, Dictionary<string, TweakQueueManager.RequiresProEntry>> cache = TweakQueueManager.GetInstance().GetDictionary();
		foreach (string servicesName in ServicesNames)
		{
			if (cache.Count == 0)
			{
				list.Add(servicesName);
			}
			foreach (KeyValuePair<Type, Dictionary<string, TweakQueueManager.RequiresProEntry>> item in cache)
			{
				if (!(item.Key == null) && !(item.Key != typeof(ServiceNameModel2)) && !item.Value.ContainsKey(servicesName))
				{
					list.Add(servicesName);
				}
			}
		}
		list.ForEach(delegate(string value8)
		{
			ServicesNames.Remove(value8);
		});
		foreach (KeyValuePair<Type, List<string>> keyValuePair12 in BackgroundActivityTweaks)
		{
			keyValuePair12.Value.RemoveAll((string value6) => !cache.TryGetValue(keyValuePair12.Key, out var value9) || !value9.ContainsKey(value6));
		}
		OnPropertyChanged("DisablingServicesName");
		if (ServicesNames.Count == 0 && TweaksNames.Count == 0 && DevicesNames.Count == 0 && !BackgroundActivityTweaks.Any((KeyValuePair<Type, List<string>> keyValuePair11) => keyValuePair11.Value.Count > 0))
		{
			RunAction2();
		}
	}

	public void AddEntryType(Type type, string text)
	{
		if (!(type == null) && !string.IsNullOrWhiteSpace(text))
		{
			if (!BackgroundActivityTweaks.TryGetValue(type, out var value))
			{
				value = new List<string>();
				BackgroundActivityTweaks[type] = value;
			}
			if (!value.Contains(text))
			{
				value.Add(text);
			}
		}
	}

	private MaterialIconKind GetMaterialIconKind()
	{
		if (!string.IsNullOrWhiteSpace(WarningDescription))
		{
			return MaterialIconKind.AlertBox;
		}
		MaterialIconKind materialIconKind = MicrosoftXboxService.ResolveMaterialIconKind(WhatWillBrakeEng);
		if (materialIconKind == MaterialIconKind.Abacus)
		{
			return MaterialIconKind.Cogs;
		}
		return materialIconKind;
	}

	private async Task UpdateAsync3()
	{
		while (Opacity != 0.0)
		{
			Opacity -= 0.1;
			if (Opacity < 0.05)
			{
				Opacity = 0.0;
			}
			await Task.Delay(10);
		}
		Visibility = Visibility.Collapsed;
	}

	private void RunAction2()
	{
		UpdateAsync3().ApplyTask(flag: false);
	}

	private async Task UpdateAsyncString(string value, SolidColorBrush brush)
	{
		while (StatusOpacity != 0.0)
		{
			StatusOpacity -= 0.1;
			if (StatusOpacity < 0.05)
			{
				StatusOpacity = 0.0;
			}
			await Task.Delay(10);
		}
		StatusColor = brush;
		StatusText = value;
		while (StatusOpacity != 1.0)
		{
			StatusOpacity += 2.0 / 15.0;
			if (StatusOpacity > 0.95)
			{
				StatusOpacity = 1.0;
			}
			await Task.Delay(10);
		}
	}

	private void RunActionString(string value, SolidColorBrush brush)
	{
		UpdateAsyncString(value, brush).ApplyTask(flag: false);
	}

	private async void ExecuteCancel(object value)
	{
		RunActionString(LocalizationService.GetString("Removing"), VisualUtils.mainColor3);
		foreach (string servicesName in ServicesNames)
		{
			TweakQueueManager.GetInstance().ContainsItemType(typeof(ServiceNameModel2), servicesName);
			foreach (WinServiceWrapperViewModelService allService in WinServicesTotalControllerService.ResolveGroupServicesModel(enabled: false).AllServices)
			{
				if (servicesName == allService.ServiceName)
				{
					allService.DependOn.ForEach(delegate(ServiceModel serviceModel12)
					{
						TweakQueueManager.GetInstance().ContainsItemType(typeof(ServiceNameModel2), serviceModel12.ServiceName);
					});
					break;
				}
			}
		}
		foreach (string tweaksName in TweaksNames)
		{
			TweakQueueManager.GetInstance().CalculateValue(tweaksName);
		}
		foreach (string devicesName in DevicesNames)
		{
			TweakQueueManager.GetInstance().ContainsItemType(typeof(ChangingMsiService), devicesName);
		}
		foreach (KeyValuePair<Type, List<string>> backgroundActivityTweak in BackgroundActivityTweaks)
		{
			foreach (string item in backgroundActivityTweak.Value)
			{
				TweakQueueManager.GetInstance().ContainsItemType(backgroundActivityTweak.Key, item);
			}
		}
		foreach (WhatWillBrakeModel item2 in _expApplyingPage.List)
		{
			item2.AddEntry();
		}
		await Task.Delay(1000);
		RunActionString(LocalizationService.GetString("success"), VisualUtils.mainColor);
		await Task.Delay(500);
		RunAction2();
	}
}
