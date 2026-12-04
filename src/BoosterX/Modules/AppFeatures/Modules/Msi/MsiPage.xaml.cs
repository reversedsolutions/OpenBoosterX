using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using BoosterX.Core;
using BoosterX.UI;
using Microsoft.Win32;

namespace BoosterX.Modules.AppFeatures.Modules.Msi;

public sealed partial class MsiPage : Page
{
	private readonly MsiViewModel _msiViewModel;

	private bool _isEnabled;



	private bool _isEnabled2;

	public MsiPage()
	{
		InitializeComponent();
		ReadOnlyListHandler readOnlyListProvider = new ReadOnlyListHandler();
		YyyyMMddHHmmssService yyyyMMddHHmmss = new YyyyMMddHHmmssService(new IReadOnlyListProviderManager(readOnlyListProvider), readOnlyListProvider);
		base.DataContext = (_msiViewModel = new MsiViewModel(yyyyMMddHHmmss));
	}

	private async void OnLoaded(object sender, RoutedEventArgs e)
	{
		if (!_isEnabled)
		{
			_isEnabled = true;
			await _msiViewModel.LoadAsync();
		}
	}

	private void OnRoutedEvent(object sender, RoutedEventArgs e)
	{
		BoosterX.Core.NavigationService.GetInstance().UpdateUi2().SettingsButton.IsChecked = true;
	}

	private void BackButton_Click(object sender, RoutedEventArgs e)
	{
		BoosterX.Core.NavigationService.GetInstance().Navigate<AppfeaturesPage>(BoosterX.Core.NavigationService.GetInstance().GetFrame(), flag: false);
	}

	private void OnEvent(object sender, MouseButtonEventArgs e)
	{
		if (!(sender is ListViewItem listViewItem) || !listViewItem.IsSelected)
		{
			return;
		}
		DependencyObject dependencyObject = e.OriginalSource as DependencyObject;
		if (dependencyObject != null)
		{
			while (dependencyObject != null && dependencyObject != listViewItem)
			{
				if (!(dependencyObject is ButtonBase) && !(dependencyObject is ComboBox) && !(dependencyObject is TextBoxBase))
				{
					dependencyObject = VisualTreeHelper.GetParent(dependencyObject);
					continue;
				}
				return;
			}
		}
		listViewItem.IsSelected = false;
		e.Handled = true;
	}

	private void OnClick(object sender, RoutedEventArgs e)
	{
		e.Handled = true;
		if (!(sender is Button button) || !(button.DataContext is BoosterX.UI.DeviceIdModel deviceIdModel))
		{
			return;
		}
		string primaryRegistryPath = deviceIdModel.PrimaryRegistryPath;
		if (string.IsNullOrWhiteSpace(primaryRegistryPath))
		{
			return;
		}
		try
		{
			ProcessUtilsHelper.LaunchProcess3("taskkill /F /IM regedit.exe");
			Registry.SetValue("HKEY_CURRENT_USER\\Software\\Microsoft\\Windows\\CurrentVersion\\Applets\\Regedit", "LastKey", primaryRegistryPath);
			ProcessUtilsHelper.LaunchProcess6("regedit");
		}
		catch (Exception)
		{
		}
	}

}
