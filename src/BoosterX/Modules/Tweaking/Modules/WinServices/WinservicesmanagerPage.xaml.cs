using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Threading;
using BoosterX.Core;
using BoosterX.Modules.Common.UserControls.Loading;
using BoosterX.Modules.Common.Utils.UI;
using Microsoft.Win32;

namespace BoosterX.Modules.Tweaking.Modules.WinServices;

public partial class WinservicesmanagerPage : Page
{
	internal enum Kind
	{
		AllServices,
		WindowsServices,
		OtherServices,
		AllDrivers,
		WindowsDrivers,
		OtherDrivers,
		All
	}

	private enum Kind2
	{

	}

	private string _text = string.Empty;

	private Kind _kind;

	private readonly ShowDisplayNameModel _showDisplayNameModel = new ShowDisplayNameModel
	{
		ShowDisplayName = true
	};

	private DispatcherTimer _timer;

	private string _text2;

	private List<WinServiceWrapperViewModelService> _list = new List<WinServiceWrapperViewModelService>();

	private bool _flag;

	private bool _isEnabled = true;

	private SemaphoreSlim _semaphore = new SemaphoreSlim(1, 1);

	private bool _isEnabled2 = true;

	private Kind2 _kind2;

	private PropertyChangedEventHandler __value;





























	private bool _isEnabled3;

	public WinservicesmanagerPage()
	{
		InitializeComponent();
		ServicesItemForHiding.Opacity = 0.0;
		base.DataContext = _showDisplayNameModel;
		_timer = new DispatcherTimer
		{
			Interval = TimeSpan.FromMilliseconds(500.0)
		};
		_timer.Tick += OnTick;
		RunActionBoolean(enabled: false);
	}

	private void OnTick(object sender, EventArgs e)
	{
		_timer.Stop();
		_text = _text2;
		RunAction2();
	}

	private bool GetFlag()
	{
		return _flag;
	}

	private void SetFlag(bool enabled)
	{
		_flag = enabled;
	}

	public async void RunActionBoolean(bool enabled)
	{
		_isEnabled = true;
		RefreshButton.IsEnabled = false;
		await VisualUtils.GoDarkCollapsed(ServicesItemForHiding);
		VisualUtils.GoVisibleVisNoWait(AnimationGif);
		GroupServicesModel groupServicesModel = WinServicesTotalControllerService.ResolveGroupServicesModel(enabled);
		await WinServicesTotalControllerService.UpdateAsync();
		ObservableCollection<WinServiceWrapperViewModelService> allServices = groupServicesModel.AllServices;
		_list.Clear();
		_list.AddRange(allServices);
		ApplyKind2((Kind2)1, flag: true);
		await VisualUtils.GoDarkCollapsed(AnimationGif);
		VisualUtils.GoVisibleVisNoWait(ServicesItemForHiding);
		RefreshButton.IsEnabled = true;
		_isEnabled = false;
	}

	public async void RunAction2()
	{
		await Task.Run((Func<Task>)UpdateUiAsync);
	}

	private async void RefreshButton_Click(object sender, RoutedEventArgs e)
	{
		RefreshButton.IsEnabled = false;
		ShowChangesCB.IsChecked = false;
		RunActionBoolean(enabled: true);
		await Task.Delay(1000);
		RefreshButton.IsEnabled = true;
	}

	private void ApplyKind2(Kind2 kind2, bool flag)
	{
		Func<WinServiceWrapperViewModelService, string> keySelector = (WinServiceWrapperViewModelService input11) => input11.DisplayName;
		switch (kind2)
		{
		case (Kind2)1:
			keySelector = (WinServiceWrapperViewModelService input12) => input12.DisplayName;
			break;
		case (Kind2)0:
			keySelector = (WinServiceWrapperViewModelService input13) => input13.Service.ServiceName;
			break;
		case (Kind2)2:
			keySelector = (WinServiceWrapperViewModelService input14) => input14.Service.CurrentStartMode.ToString();
			break;
		case (Kind2)3:
			keySelector = (WinServiceWrapperViewModelService input15) => input15.Service.Status.ToString();
			break;
		}
		if (flag)
		{
			_list = _list.OrderBy(keySelector).ToList();
		}
		else
		{
			_list = _list.OrderByDescending(keySelector).ToList();
		}
		RunAction2();
	}

	private void SortingCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		ComboBoxItem comboBoxItem = (ComboBoxItem)((ComboBox)sender).SelectedItem;
		string name = comboBoxItem.Name;
		SortText1.Text = comboBoxItem.Content.ToString();
		if (name == "SortingComboItemName")
		{
			_kind2 = (Kind2)0;
		}
		if (name == "SortingComboItemDisplayName")
		{
			_kind2 = (Kind2)1;
		}
		if (name == "SortingComboItemStartUp")
		{
			_kind2 = (Kind2)2;
		}
		if (name == "SortingComboItemStatus")
		{
			_kind2 = (Kind2)3;
		}
		RunAction3();
	}

	private void SortingComboAsc_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		ComboBoxItem comboBoxItem = (ComboBoxItem)((ComboBox)sender).SelectedItem;
		string name = comboBoxItem.Name;
		SortText2.Text = comboBoxItem.Content.ToString();
		_isEnabled2 = name == "SortingComboAscending";
		RunAction3();
	}

	private void RunAction3()
	{
		if (!_isEnabled)
		{
			if (_kind2 == (Kind2)0 && _showDisplayNameModel.ShowDisplayName)
			{
				_showDisplayNameModel.ShowDisplayName = false;
			}
			if (_kind2 == (Kind2)1 && !_showDisplayNameModel.ShowDisplayName)
			{
				_showDisplayNameModel.ShowDisplayName = true;
			}
			ApplyKind2(_kind2, _isEnabled2);
		}
	}

	public void Subscribe(PropertyChangedEventHandler input)
	{
		PropertyChangedEventHandler propertyChangedEventHandler = __value;
		PropertyChangedEventHandler propertyChangedEventHandler2;
		do
		{
			propertyChangedEventHandler2 = propertyChangedEventHandler;
			PropertyChangedEventHandler value = (PropertyChangedEventHandler)Delegate.Combine(propertyChangedEventHandler2, input);
			propertyChangedEventHandler = Interlocked.CompareExchange(ref __value, value, propertyChangedEventHandler2);
		}
		while ((object)propertyChangedEventHandler != propertyChangedEventHandler2);
	}

	public void Unsubscribe(PropertyChangedEventHandler input)
	{
		PropertyChangedEventHandler propertyChangedEventHandler = __value;
		PropertyChangedEventHandler propertyChangedEventHandler2;
		do
		{
			propertyChangedEventHandler2 = propertyChangedEventHandler;
			PropertyChangedEventHandler value = (PropertyChangedEventHandler)Delegate.Remove(propertyChangedEventHandler2, input);
			propertyChangedEventHandler = Interlocked.CompareExchange(ref __value, value, propertyChangedEventHandler2);
		}
		while ((object)propertyChangedEventHandler != propertyChangedEventHandler2);
	}

	protected virtual void RunAction([CallerMemberName] string value = null)
	{
		__value?.Invoke(this, new PropertyChangedEventArgs(value));
	}

	protected bool SetProperty<T>(ref T item, T item2, [CallerMemberName] string text2 = null)
	{
		if (EqualityComparer<T>.Default.Equals(item, item2))
		{
			return false;
		}
		item = item2;
		RunAction(text2);
		return true;
	}

	private void SearchTextBox_GotFocus(object sender, RoutedEventArgs e)
	{
		if (SearchTextBox.Text == LocalizationService.GetString("Search"))
		{
			SearchTextBox.Text = string.Empty;
		}
	}

	private void SearchTextBox_LostFocus(object sender, RoutedEventArgs e)
	{
		if (SearchTextBox.Text == string.Empty)
		{
			SearchTextBox.Text = LocalizationService.GetString("Search");
		}
	}

	private void SearchTextBox_KeyUp(object sender, KeyEventArgs e)
	{
		if (e.Key == Key.Escape)
		{
			SearchTextBox.Text = string.Empty;
			_text = string.Empty;
			_text2 = string.Empty;
			_timer.Stop();
			RunAction2();
		}
		else
		{
			_text2 = SearchTextBox.Text;
			_timer.Stop();
			_timer.Start();
		}
	}

	private void OnClick(object sender, RoutedEventArgs e)
	{
		RunAction4();
		RunAction2();
	}

	private void FilterByTypeCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		string name = ((ComboBoxItem)((ComboBox)sender).SelectedItem).Name;
		ComboBoxItem comboBoxItem = (ComboBoxItem)((ComboBox)sender).SelectedItem;
		SortText3.Text = comboBoxItem.Content.ToString();
		if (Enum.TryParse<Kind>(name, out var result))
		{
			_kind = result;
			if (!_isEnabled)
			{
				RunAction2();
			}
		}
	}

	private void RunAction4()
	{
		SearchTextBox.Text = LocalizationService.GetString("Search");
		_text = string.Empty;
	}

	private void ShowChangesCB_Checked(object sender, RoutedEventArgs e)
	{
		if (!GetFlag())
		{
			SetFlag(enabled: true);
			RunAction4();
			if (!_isEnabled)
			{
				RunAction2();
			}
		}
	}

	private void ShowChangesCB_Unchecked(object sender, RoutedEventArgs e)
	{
		if (GetFlag())
		{
			SetFlag(enabled: false);
			RunAction4();
			if (!_isEnabled)
			{
				RunAction2();
			}
		}
	}

	private void RevertServicesButton_Click(object sender, RoutedEventArgs e)
	{
		_list.ForEach(delegate(WinServiceWrapperViewModelService input16)
		{
			if (input16.WinServiceViewModel.IsService)
			{
				input16.WinServiceViewModel.SetNewStartMode2();
			}
		});
	}

	private void RevertDriversButton_Click(object sender, RoutedEventArgs e)
	{
		_list.ForEach(delegate(WinServiceWrapperViewModelService input17)
		{
			if (!input17.WinServiceViewModel.IsService)
			{
				input17.WinServiceViewModel.SetNewStartMode2();
			}
		});
	}

	private void OnRoutedEvent(object sender, RoutedEventArgs e)
	{
		OpenFileDialog openFileDialog = new OpenFileDialog
		{
			Filter = "All files (*.*)|*.*",
			InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
			Title = LocalizationService.GetString("ChooseFile")
		};
		if (!openFileDialog.ShowDialog().GetValueOrDefault())
		{
			return;
		}
		List<NameModel25> list = new List<NameModel25>();
		if (openFileDialog.FileName.EndsWith(".reg"))
		{
			list = WindowsServiceHelper.ResolveNameModel25(openFileDialog.FileName);
		}
		else
		{
			openFileDialog.FileName.EndsWith(".bat");
		}
		if (list.Count <= 0)
		{
			return;
		}
		_list.ForEach(delegate(WinServiceWrapperViewModelService input8)
		{
			list.ForEach(delegate(NameModel25 nameModel252)
			{
				if (input8.ServiceName.ToLower() == nameModel252.Name.ToLower())
				{
					input8.WinServiceViewModel.NewStartMode = nameModel252.Status;
				}
			});
		});
	}

	private async Task UpdateUiAsync()
	{
		await _semaphore.WaitAsync();
		List<WinServiceWrapperViewModelService> list = _list.Where(ContainsItem).Where(IsValidWinServiceWrapperViewModelService).Where(IsValidWinServiceWrapperViewModelService2)
			.ToList();
		base.Dispatcher.Invoke(delegate
		{
			_showDisplayNameModel.SingleServiceInfoViews = new ObservableCollection<WinServiceWrapperViewModelService>(list);
			_list.ForEach(ApplyWinServiceWrapperViewModelService);
		});
		_semaphore.Release();
	}

	private bool ContainsItem(WinServiceWrapperViewModelService input)
	{
		if (!input.Service.ServiceName.ToLower().Contains(_text.ToLower()) && !input.Service.ContainsItem(_text.ToLower()) && !input.DisplayName.ToLower().Contains(_text.ToLower()) && !input.WillBrake.ToLower().Contains(_text.ToLower()))
		{
			if (input.Description != null)
			{
				return input.Description.ToLower().Contains(_text.ToLower());
			}
			return false;
		}
		return true;
	}

	private bool IsValidWinServiceWrapperViewModelService(WinServiceWrapperViewModelService input)
	{
		if (GetFlag())
		{
			return TweakQueueManager.GetInstance().Compute4<ServiceNameModel2>(input.Service.ServiceName) != null;
		}
		return true;
	}

	private bool IsValidWinServiceWrapperViewModelService2(WinServiceWrapperViewModelService input)
	{
		return _kind switch
		{
			Kind.AllServices => input.Service.Validate2(), 
			Kind.WindowsServices => input.Service.Validate2() && WinServicesCatalog.IsValidServiceNameModel3(input.Service), 
			Kind.OtherServices => input.Service.Validate2() && !WinServicesCatalog.IsValidServiceNameModel3(input.Service), 
			Kind.AllDrivers => input.Service.Validate3(), 
			Kind.WindowsDrivers => input.Service.Validate3() && WinServicesCatalog.IsValidServiceNameModel3(input.Service), 
			Kind.OtherDrivers => input.Service.Validate3() && !WinServicesCatalog.IsValidServiceNameModel3(input.Service), 
			Kind.All => true, 
			_ => true, 
		};
	}

	private void ApplyWinServiceWrapperViewModelService(WinServiceWrapperViewModelService input)
	{
		input.ShowDisplayName = _showDisplayNameModel.ShowDisplayName;
	}
}
