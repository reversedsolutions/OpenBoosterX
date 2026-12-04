using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using System.Windows.Media.Effects;
using BoosterX.Core;
using BoosterX.Modules.AppFeatures.Modules.HardwareMonitor;
using BoosterX.Modules.AppFeatures.Modules.StoreX;
using BoosterX.Modules.Common.UserControls.CustomProgressBar;
using BoosterX.Modules.Common.Utils.Hardware;
using BoosterX.Modules.Common.Utils.UI;
using Microsoft.Expression.Shapes;

namespace BoosterX.Modules.MainPage.UserControls;

public sealed partial class CpucpuUc : UserControl
{
	private bool _isEnabled;



















	private bool _isEnabled2;

	public CpucpuUc()
	{
		InitializeComponent();
		try
		{
			LibreHardwareService.Subscribe(RunAction2);
			_isEnabled = true;
		}
		catch (Exception exception)
		{
			ApplyException(exception);
		}
		RunAction();
		if (!_isEnabled)
		{
			RunActionBoolean(enabled: false);
		}
	}

	private void RunAction()
	{
		try
		{
			Application.Current.MainWindow.StateChanged += OnStateChanged;
		}
		catch
		{
		}
	}

	private void OnStateChanged(object sender, EventArgs e)
	{
		OnIsVisibleChanged(null, default(DependencyPropertyChangedEventArgs));
	}

	private async Task UpdateUiAsync()
	{
		if (base.Dispatcher.HasShutdownStarted || base.Dispatcher.HasShutdownFinished || !_isEnabled || !AppSettings.Stored.GetShowMetrics().GetValueOrDefault() || LibreHardwareService.IsEnabled2)
		{
			return;
		}
		try
		{
			await base.Dispatcher.InvokeAsync(AnimateLayout);
		}
		catch (TaskCanceledException) when (base.Dispatcher.HasShutdownStarted || base.Dispatcher.HasShutdownFinished)
		{
		}
	}

	private void RunAction2()
	{
		UpdateUiAsync().ApplyTask(flag: false);
	}

	private void OnIsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
	{
		bool flag = AppSettings.Stored.GetShowMetrics().GetValueOrDefault() && _isEnabled;
		RunActionBoolean(flag);
		if (!_isEnabled)
		{
			return;
		}
		try
		{
			if (base.IsVisible && flag && Application.Current.MainWindow.WindowState != WindowState.Minimized)
			{
				LibreHardwareService.RunAction();
			}
			else
			{
				LibreHardwareService.CancelOperation();
			}
		}
		catch (Exception exception)
		{
			ApplyException(exception);
		}
	}

	private void RunActionBoolean(bool enabled)
	{
		if (enabled)
		{
			EnableGrid.Radius = 0.0;
			EnableGrid1.Radius = 0.0;
			EnableGrid2.Opacity = 1.0;
			EnableGrid22.Opacity = 1.0;
			EnableGrid3.Opacity = 0.0;
			EnableGrid33.Opacity = 0.0;
			EnableGrid3.Visibility = Visibility.Collapsed;
			EnableGrid33.Visibility = Visibility.Collapsed;
		}
		else
		{
			EnableGrid.Radius = 15.0;
			EnableGrid1.Radius = 15.0;
			EnableGrid2.Opacity = 0.3;
			EnableGrid22.Opacity = 0.3;
			EnableGrid3.Opacity = 1.0;
			EnableGrid33.Opacity = 1.0;
			EnableGrid3.Visibility = Visibility.Visible;
			EnableGrid33.Visibility = Visibility.Visible;
		}
	}

	private void OnClick(object sender, RoutedEventArgs e)
	{
		NavigationService.GetInstance().UpdateUi2().SettingsButton.IsChecked = true;
	}

	private void OnClick_2(object sender, RoutedEventArgs e)
	{
		InternetTestService.RunAction3();
		NavigationService.GetInstance().Navigate<HardwareMonitorPage>(NavigationService.GetInstance().GetFrame(), flag: false);
	}

	private void ApplyException(Exception exception)
	{
		_isEnabled = false;
		RunActionBoolean(enabled: false);
		AppLogger.Debug($"[CPUCPUUC] Hardware metrics initialization failed: {exception}");
	}

	private void AnimateLayout()
	{
		DateTimeManager4 dateTimeManager = LibreHardwareService.GetDateTimeManager4();
		float valueOrDefault = dateTimeManager.GetNullable2().GetValueOrDefault();
		float valueOrDefault2 = dateTimeManager.GetNullable3().GetValueOrDefault();
		float valueOrDefault3 = dateTimeManager.GetNullable4().GetValueOrDefault();
		float valueOrDefault4 = dateTimeManager.GetNullable5().GetValueOrDefault();
		float valueOrDefault5 = dateTimeManager.GetNullable6().GetValueOrDefault();
		float valueOrDefault6 = dateTimeManager.GetNullable7().GetValueOrDefault();
		float valueOrDefault7 = dateTimeManager.GetNullable9().GetValueOrDefault();
		float valueOrDefault8 = dateTimeManager.GetNullable8().GetValueOrDefault();
		VisualUtils.ChangeValueAnim(CpuTempCircle.progressPath, TimeSpan.FromSeconds(0.5), Arc.EndAngleProperty, (double)valueOrDefault * 3.6);
		VisualUtils.CircleColorAnimation(CpuTempCircle, valueOrDefault);
		CPUTempTextBlock.Text = valueOrDefault.ToString("0");
		VisualUtils.ChangeValueAnim(CpuUsageCircle.progressPath, TimeSpan.FromSeconds(0.5), Arc.EndAngleProperty, (double)valueOrDefault2 * 3.6);
		VisualUtils.CircleColorAnimation(CpuUsageCircle, valueOrDefault2);
		CpuUsageTextBlock.Text = (valueOrDefault2.ToString().Replace(',', '.').Contains(".") ? valueOrDefault2.ToString().Substring(0, valueOrDefault2.ToString().Replace(',', '.').IndexOf('.')) : valueOrDefault2.ToString());
		CpuVoltageTextBlock.Text = valueOrDefault3.ToString().Replace(',', '.').Split('.')[0];
		CpuClockTextBlock.Text = valueOrDefault4.ToString().Replace(',', '.').Split('.')[0];
		VisualUtils.ChangeValueAnim(GpuTempCircle.progressPath, TimeSpan.FromSeconds(0.5), Arc.EndAngleProperty, (double)valueOrDefault5 * 3.6);
		VisualUtils.CircleColorAnimation(GpuTempCircle, valueOrDefault5);
		GPUTempTextBlock.Text = (valueOrDefault5.ToString().Replace(',', '.').Contains(".") ? valueOrDefault5.ToString().Substring(0, valueOrDefault5.ToString().Replace(',', '.').IndexOf('.')) : valueOrDefault5.ToString());
		VisualUtils.ChangeValueAnim(GpuUsageCircle.progressPath, TimeSpan.FromSeconds(0.5), Arc.EndAngleProperty, (double)valueOrDefault6 * 3.6);
		VisualUtils.CircleColorAnimation(GpuUsageCircle, valueOrDefault6);
		GpuUsageTextBlock.Text = (valueOrDefault6.ToString().Replace(',', '.').Contains(".") ? valueOrDefault6.ToString().Substring(0, valueOrDefault6.ToString().Replace(',', '.').IndexOf('.')) : valueOrDefault6.ToString());
		GpuVoltageTextBlock.Text = valueOrDefault7.ToString().Replace(',', '.').Split('.')[0];
		GpuClockTextBlock.Text = valueOrDefault8.ToString().Replace(',', '.').Split('.')[0];
	}
}
