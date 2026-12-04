using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using BoosterX.Core;
using BoosterX.Modules.Common.Utils.UI;
using Microsoft.Expression.Shapes;

namespace BoosterX.Modules.MainPage.UserControls;

public sealed partial class InternetspeedUc : UserControl
{
	private static SpeedTestService _speedTestService = new SpeedTestService();

	private static double _amount = 0.0;

	private static double _amount2 = 0.0;

	public static double Amount = 0.0;

	private CancellationTokenSource _cts;

	private bool _isEnabled;

	private bool _isEnabled2;












	private bool _isEnabled3;

	public InternetspeedUc()
	{
		InitializeComponent();
		_speedTestService.Subscribe(RunAction);
	}

	private void RunAction(object value, double amount)
	{
		Amount = amount;
	}

	private async void InternetSpeedTestButton_Click(object sender, RoutedEventArgs e)
	{
		try
		{
			await AnimateLayoutAsync();
		}
		catch (Exception exception)
		{
			AppLogger.Error("Error in InternetSpeedTestButton_Click", exception);
		}
	}

	private async Task AnimateLayoutAsync()
	{
		_cts?.Dispose();
		_cts = new CancellationTokenSource();
		_isEnabled = true;
		RunAction2();
		base.Dispatcher.Invoke(RunAction3);
		Task task = UpdateAsync();
		CancellationToken token = _cts.Token;
		try
		{
			int num = 0;
			try
			{
				_amount = 0.0;
				_amount2 = 0.0;
				Amount = 0.0;
				VisualUtils.ChangeValueAnim(progressPath, TimeSpan.FromSeconds(0.5), Arc.EndAngleProperty, 0.0);
				await Task.Delay(500, token);
				await VisualUtils.GoDark(InternetSpeedTestButton);
				await VisualUtils.GoVisible(ConnectingTextBlock);
				await VisualUtils.GoDark(ConnectingTextBlock);
				await VisualUtils.GoVisible(CurrentDownloadStackPanel);
				await task;
				token.ThrowIfCancellationRequested();
				Task task2 = ApplyCancellationTokenAsync(token, TimeSpan.FromSeconds(10.0));
				while (!task2.IsCompleted)
				{
					token.ThrowIfCancellationRequested();
					if (Amount != 0.0)
					{
						base.Dispatcher.Invoke(RunAction4);
						int num2 = (((int)Amount > 100) ? 100 : ((int)Amount));
						VisualUtils.ChangeValueAnim(progressPath, TimeSpan.FromMilliseconds(1.0), Arc.EndAngleProperty, (double)num2 * 1.8);
					}
					await Task.Delay(20, token);
				}
				await task2;
				base.Dispatcher.Invoke(UpdateStatusText);
				VisualUtils.ChangeValueAnim(progressPath, TimeSpan.FromSeconds(0.1), Arc.EndAngleProperty, 0.0);
				await VisualUtils.GoDark(CurrentDownloadStackPanel);
				await VisualUtils.GoVisible(CurrentUploadStackPanel);
				Amount = 0.0;
				base.Dispatcher.Invoke(RunAction5);
				Task task3 = ApplyCancellationTokenAsyncCancellationToken(token, TimeSpan.FromSeconds(10.0));
				while (!task3.IsCompleted)
				{
					token.ThrowIfCancellationRequested();
					if (Amount != 0.0)
					{
						base.Dispatcher.Invoke(AnimateLayout);
					}
					await Task.Delay(20, token);
				}
				await task3;
				base.Dispatcher.Invoke(UpdateStatusText2);
				VisualUtils.ChangeValueAnim(progressPath, TimeSpan.FromSeconds(0.5), Arc.EndAngleProperty, 0.0);
				await VisualUtils.GoDark(CurrentUploadStackPanel);
				await VisualUtils.GoVisible(InternetSpeedTestButton);
				VisualUtils.ChangeValueAnim(progressPath, TimeSpan.FromSeconds(0.5), Arc.EndAngleProperty, 180.0);
			}
			catch (OperationCanceledException)
			{
				num = 1;
			}
			if (num == 1)
			{
				await VisualUtils.GoDark(CurrentDownloadStackPanel);
				await VisualUtils.GoDark(CurrentUploadStackPanel);
				await VisualUtils.GoDark(ConnectingTextBlock);
				await VisualUtils.GoVisible(InternetSpeedTestButton);
			}
		}
		finally
		{
			_isEnabled = false;
			_cts?.Dispose();
			_cts = null;
			InternetSpeedTestButton.IsEnabled = true;
			RunAction2();
		}
	}

	private async Task ApplyCancellationTokenAsync(CancellationToken cancellationToken, TimeSpan timeout)
	{
		_amount = await _speedTestService.CancelOperationAsync(cancellationToken, timeout, 5);
	}

	private async Task ApplyCancellationTokenAsyncCancellationToken(CancellationToken cancellationToken, TimeSpan timeout)
	{
		_amount2 = await _speedTestService.CancelOperationAsyncCancellationToken(cancellationToken, timeout, 5);
	}

	private async Task UpdateAsync()
	{
		try
		{
			CityModel cityModel = await CityModelHelper.RunSynchronizedAsync(enabled: false, default(CancellationToken));
			_speedTestService.ApplyCityModel(cityModel);
		}
		catch
		{
			_speedTestService.ApplyCityModel(CityModelHelper.GetCityModel());
		}
	}

	private void InternetSpeedTestCancelButton_Click(object sender, RoutedEventArgs e)
	{
		_cts?.Cancel();
	}

	private void MainGrid_MouseEnter(object sender, MouseEventArgs e)
	{
		_isEnabled2 = true;
		RunAction2();
	}

	private void MainGrid_MouseLeave(object sender, MouseEventArgs e)
	{
		_isEnabled2 = false;
		RunAction2();
	}

	private void RunAction2()
	{
		if (_isEnabled && _isEnabled2)
		{
			VisualUtils.GoVisibleVisNoWait(InternetSpeedTestCancelButton, 150);
		}
		else
		{
			VisualUtils.GoDarkCollapsedNoWait(InternetSpeedTestCancelButton);
		}
	}

	private void RunAction3()
	{
		InternetSpeedTestButton.IsEnabled = false;
	}

	private void RunAction4()
	{
		InternetDownloadTextBlock.Text = BoosterXStringExtensions.FormatText2(Amount.ToString(), 2);
	}

	private void UpdateStatusText()
	{
		InternetDownloadTextBlock.Text = BoosterXStringExtensions.FormatText2(_amount.ToString(), 2);
		VisualUtils.TextChange(MaxDownSpeedTextBlock, InternetDownloadTextBlock.Text + " Mbps");
	}

	private void RunAction5()
	{
		InternetDownloadTextBlock.Text = "0";
	}

	private void AnimateLayout()
	{
		InternetUploadTextBlock.Text = BoosterXStringExtensions.FormatText2(Amount.ToString(), 2);
		int num = (((int)Amount > 100) ? 100 : ((int)Amount));
		VisualUtils.ChangeValueAnim(progressPath, TimeSpan.FromMilliseconds(1.0), Arc.EndAngleProperty, (double)num * 1.8);
	}

	private void UpdateStatusText2()
	{
		InternetUploadTextBlock.Text = BoosterXStringExtensions.FormatText2(_amount2.ToString(), 2);
		VisualUtils.TextChange(MaxUpSpeedTextBlock, InternetUploadTextBlock.Text + " Mbps");
	}
}
