using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using BoosterX.Core;
using BoosterX.Modules.Common.Utils.Hardware;

namespace BoosterX.Modules.AppFeatures.Modules.HardwareMonitor;

public sealed partial class HardwareMonitorPage : Page
{
	private readonly HardwareMonitorViewModel _hardwareMonitorViewModel;

	private readonly bool _isEnabled;

	private bool _isEnabled2;

	private bool _isEnabled3;

	private bool _isEnabled4;

	public HardwareMonitorPage()
		: this(enabled: false)
	{
	}

	internal HardwareMonitorPage(bool enabled)
	{
		InitializeComponent();
		_isEnabled = enabled;
		if (enabled)
		{
			HeaderRow.Height = new GridLength(0.0);
			PageHeader.Visibility = Visibility.Collapsed;
			HardwareMonitorRoot.Width = double.NaN;
			HardwareMonitorRoot.Margin = new Thickness(0.0);
		}
		else
		{
			HardwareMonitorWindow.RunAction();
		}
		base.DataContext = (_hardwareMonitorViewModel = new HardwareMonitorViewModel());
		base.Loaded += OnRoutedEvent;
		base.Unloaded += OnRoutedEvent2;
	}

	private void OnRoutedEvent(object sender, RoutedEventArgs e)
	{
		if (!_isEnabled2)
		{
			_isEnabled2 = true;
			_hardwareMonitorViewModel.ResetState();
			LibreHardwareService.Subscribe(UpdateUi);
			LibreHardwareService.RunAction2(_hardwareMonitorViewModel.SelectedInterval.GetNumber(), flag: true);
		}
	}

	private void OnRoutedEvent2(object sender, RoutedEventArgs e)
	{
		_isEnabled2 = false;
		LibreHardwareService.Unsubscribe(UpdateUi);
		if (!_isEnabled3)
		{
			LibreHardwareService.CancelOperation();
		}
		_isEnabled3 = false;
	}

	private void UpdateUi()
	{
		if (!_isEnabled2)
		{
			return;
		}
		IReadOnlyList<SensorTypeManager> list = LibreHardwareService.GetSensorTypeManager();
		base.Dispatcher.BeginInvoke((Action)delegate
		{
			if (_isEnabled2)
			{
				_hardwareMonitorViewModel.AddEntry(list);
			}
		});
	}

	private void OnSelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		if (_isEnabled2 && _hardwareMonitorViewModel.SelectedInterval != null)
		{
			LibreHardwareService.RunAction2(_hardwareMonitorViewModel.SelectedInterval.GetNumber(), flag: true);
		}
	}

	private void OnClick(object sender, RoutedEventArgs e)
	{
		_hardwareMonitorViewModel.IsConfiguring = true;
	}

	private void OnClick_2(object sender, RoutedEventArgs e)
	{
		_hardwareMonitorViewModel.IsConfiguring = false;
	}

	private void OnClick_3(object sender, RoutedEventArgs e)
	{
		_hardwareMonitorViewModel.CleanupResources(enabled: false);
	}

	private void OnClick_4(object sender, RoutedEventArgs e)
	{
		_hardwareMonitorViewModel.CleanupResources(enabled: true);
	}

	private void OnClick_5(object sender, RoutedEventArgs e)
	{
		_hardwareMonitorViewModel.RunActionBoolean(enabled: true);
	}

	private void OnClick_6(object sender, RoutedEventArgs e)
	{
		_hardwareMonitorViewModel.RunActionBoolean(enabled: false);
	}

	private void OnClick_7(object sender, RoutedEventArgs e)
	{
		_hardwareMonitorViewModel.IsCompact = !_hardwareMonitorViewModel.IsCompact;
	}

	private void OnClick_8(object sender, RoutedEventArgs e)
	{
		if (sender is FrameworkElement frameworkElement && frameworkElement.DataContext is IsDefaultHiddenModel isDefaultHiddenModel && isDefaultHiddenModel.HasParameters)
		{
			isDefaultHiddenModel.IsDetailsExpanded = !isDefaultHiddenModel.IsDetailsExpanded;
		}
	}

	private void OnClick_9(object sender, RoutedEventArgs e)
	{
		if (sender is FrameworkElement frameworkElement && frameworkElement.DataContext is HardwareTypeModel hardwareTypeModel)
		{
			RunAction(hardwareTypeModel.Report);
		}
	}

	private void OnClick_10(object sender, RoutedEventArgs e)
	{
		if (sender is FrameworkElement frameworkElement && frameworkElement.DataContext is HardwareTypeModel hardwareTypeModel)
		{
			RunAction(hardwareTypeModel.Id);
		}
	}

	private void OnClick_11(object sender, RoutedEventArgs e)
	{
		if (sender is FrameworkElement frameworkElement && frameworkElement.DataContext is IsDefaultHiddenModel isDefaultHiddenModel)
		{
			RunAction(isDefaultHiddenModel.Id);
		}
	}

	private static void RunAction(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return;
		}
		try
		{
			Clipboard.SetText(value);
		}
		catch (Exception arg)
		{
			AppLogger.Debug($"[HardwareMonitor] Failed to copy text: {arg}");
		}
	}

	private void OnClick_12(object sender, RoutedEventArgs e)
	{
		if (_isEnabled)
		{
			Window.GetWindow(this)?.Close();
		}
		else
		{
			BoosterX.Core.NavigationService.GetInstance().Navigate<AppfeaturesPage>(BoosterX.Core.NavigationService.GetInstance().GetFrame(), flag: false);
		}
	}

	private void OpenInNewWindowButton_Click(object sender, RoutedEventArgs e)
	{
		if (_isEnabled)
		{
			return;
		}
		try
		{
			_isEnabled3 = true;
			HardwareMonitorWindow hardwareMonitorWindow = new HardwareMonitorWindow();
			hardwareMonitorWindow.Show();
			hardwareMonitorWindow.Activate();
			BoosterX.Core.NavigationService.GetInstance().Navigate<AppfeaturesPage>(BoosterX.Core.NavigationService.GetInstance().GetFrame(), flag: false);
		}
		catch (Exception exception)
		{
			_isEnabled3 = false;
			AppLogger.Error("[HardwareMonitor] Failed to open standalone window", exception);
		}
	}

	private void OnClick_13(object sender, RoutedEventArgs e)
	{
		try
		{
			Process.Start(new ProcessStartInfo("https://github.com/LibreHardwareMonitor/LibreHardwareMonitor")
			{
				UseShellExecute = true
			});
		}
		catch (Exception arg)
		{
			AppLogger.Debug($"[HardwareMonitor] Failed to open project link: {arg}");
		}
	}

}
