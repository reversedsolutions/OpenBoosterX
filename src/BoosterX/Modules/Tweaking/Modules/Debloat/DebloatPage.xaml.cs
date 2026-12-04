using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using BoosterX.Core;
using BoosterX.Modules.Common.Utils.UI;

namespace BoosterX.Modules.Tweaking.Modules.Debloat;

public sealed partial class DebloatPage : Page
{
	private bool _isEnabled = true;


























	private bool _isEnabled2;

	public DebloatPage()
	{
		InitializeComponent();
		base.Loaded += OnRoutedEvent;
		base.Unloaded += OnRoutedEvent2;
	}

	private void OnRoutedEvent(object sender, RoutedEventArgs e)
	{
		TweakingModeControllerService.GetInstance().Subscribe(RunAction);
		RunActionBoolean(enabled: false);
		Deleteallbtn.Visibility = ((!AppSettings.Stored.GetTweakerMode().GetValueOrDefault()) ? Visibility.Collapsed : Visibility.Visible);
	}

	private void OnRoutedEvent2(object sender, RoutedEventArgs e)
	{
		TweakingModeControllerService.GetInstance().Unsubscribe(RunAction);
		WinUwpAppsModelsModelHandler.CancelOperation2();
	}

	private void RunAction()
	{
		RunActionBoolean(enabled: true);
	}

	private void RunActionBoolean(bool enabled)
	{
		refreshbtn.IsEnabled = false;
		if (TweakCheckerService.ReadRegistryValue12("appxsvc") == "BEST")
		{
			RunAction2();
		}
		WinUwpAppsModelsModel winUwpAppsModelsModel = WinUwpAppsModelsModelHandler.ResolveWinUwpAppsModelsModel(enabled);
		if (base.DataContext != winUwpAppsModelsModel)
		{
			base.DataContext = winUwpAppsModelsModel;
		}
		UpdateStatusText();
		refreshbtn.IsEnabled = true;
	}

	private void UpdateStatusText()
	{
		CleanPaths.IsChecked = LicenseStateStore.IsProActive();
		BackEndService.IsEnabled3 = LicenseStateStore.IsProActive();
		if (!LicenseStateStore.IsProActive())
		{
			VisualUtils.TextChange(CleanPathsStatus, LocalizationService.GetString("prorequired"), VisualUtils.mainColor);
		}
	}

	private void FixServiceButton_Click(object sender, RoutedEventArgs e)
	{
		UpdateStatusTextAsync();
	}

	private async Task UpdateStatusTextAsync()
	{
		FixServiceButton.IsEnabled = false;
		VisualUtils.TextChange(StatusTB, LocalizationService.GetString("Fixing"), VisualUtils.mainColor);
		try
		{
			int num = 0;
			while (TweakCheckerService.ReadRegistryValue12("appxsvc") == "BEST")
			{
				ProcessHelper3.Validate("cmd /c sc config appxsvc start= auto", flag: false);
				ProcessHelper3.Validate("cmd /c sc start appxsvc", flag: false);
				await Task.Delay(2000);
				if (num++ > 5)
				{
					break;
				}
			}
			if (TweakCheckerService.ReadRegistryValue12("appxsvc") == "BEST")
			{
				VisualUtils.TextChange(StatusTB, LocalizationService.GetString("AppxSvcRequiredRestart"), VisualUtils.mainColor);
			}
			else
			{
				ServiceWarningGrid.Visibility = Visibility.Collapsed;
				RunActionBoolean(enabled: true);
			}
		}
		catch (Exception exception)
		{
			AppLogger.LogError(exception);
			VisualUtils.TextChange(StatusTB, LocalizationService.GetString("AppxSvcRequiredRestart"), VisualUtils.mainColor);
		}
		FixServiceButton.IsEnabled = true;
	}

	private void RunAction2()
	{
		ServiceWarningGrid.Visibility = Visibility.Visible;
	}

	private void refreshbtn_Click(object sender, RoutedEventArgs e)
	{
		RunActionBoolean(enabled: true);
	}

	public void OptimalBtn_Click(object sender, RoutedEventArgs e)
	{
		ApplyButtonAsync(OptimalBtn, WinUwpAppsModelsModelHandler.CleanupResourcesAsync);
	}

	private void Deleteallbtn_Click(object sender, RoutedEventArgs e)
	{
		ApplyButtonAsync(Deleteallbtn, WinUwpAppsModelsModelHandler.CleanupResourcesAsync2);
	}

	private static async Task ApplyButtonAsync(Button button, Func<Task> selector)
	{
		button.IsEnabled = false;
		try
		{
			await selector();
		}
		catch (Exception exception)
		{
			AppLogger.LogError(exception);
		}
		finally
		{
			button.IsEnabled = true;
		}
	}

	private void CleanPaths_Checked(object sender, RoutedEventArgs e)
	{
		if (!LicenseStateStore.IsProActive())
		{
			VisualUtils.TextChange(CleanPathsStatus, LocalizationService.GetString("prorequired"), VisualUtils.mainColor);
			return;
		}
		BackEndService.IsEnabled3 = true;
		VisualUtils.TextChange(CleanPathsStatus, LocalizationService.GetString("enabled"), VisualUtils.mainColor);
	}

	private void CleanPaths_Unchecked(object sender, RoutedEventArgs e)
	{
		if (!LicenseStateStore.IsProActive())
		{
			VisualUtils.TextChange(CleanPathsStatus, LocalizationService.GetString("prorequired"), VisualUtils.mainColor);
			return;
		}
		BackEndService.IsEnabled3 = false;
		VisualUtils.TextChange(CleanPathsStatus, LocalizationService.GetString("disabled"), VisualUtils.redColor);
	}

	private void RunAction3()
	{
		CustomName1.Visibility = Visibility.Collapsed;
		CustomList.Visibility = Visibility.Collapsed;
		AppxBlock1.Visibility = Visibility.Collapsed;
		AppxsList.Visibility = Visibility.Collapsed;
	}

	private void AllRB_Checked(object sender, RoutedEventArgs e)
	{
		if (_isEnabled)
		{
			_isEnabled = false;
			return;
		}
		CustomName1.Visibility = Visibility.Visible;
		CustomList.Visibility = Visibility.Visible;
		AppxBlock1.Visibility = Visibility.Visible;
		AppxsList.Visibility = Visibility.Visible;
	}

	private void OnChecked(object sender, RoutedEventArgs e)
	{
		RunAction3();
		CustomName1.Visibility = Visibility.Visible;
		CustomList.Visibility = Visibility.Visible;
	}

	private void OnChecked_2(object sender, RoutedEventArgs e)
	{
		RunAction3();
		AppxBlock1.Visibility = Visibility.Visible;
		AppxsList.Visibility = Visibility.Visible;
	}

	private void OnChecked_3(object sender, RoutedEventArgs e)
	{
		RunAction3();
		AppxNonRemovableBlock1.Visibility = Visibility.Visible;
	}

}
