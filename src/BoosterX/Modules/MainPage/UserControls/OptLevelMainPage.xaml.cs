using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Animation;
using BoosterX.Core;
using BoosterX.Modules.Common.Utils.UI;
using Microsoft.Expression.Shapes;

namespace BoosterX.Modules.MainPage.UserControls;

public sealed partial class OptLevelMainPage : UserControl
{
	internal sealed class SubEntry
	{
		public CancellationToken CancellationToken;

		public OptLevelMainPage OptLevelMainPage;
	}

	private static bool _isEnabled;

	private CancellationTokenSource _cts = new CancellationTokenSource();





	private bool _isEnabled2;

	public OptLevelMainPage()
	{
		InitializeComponent();
		base.Unloaded += OnRoutedEvent;
	}

	private void OnLoaded(object sender, RoutedEventArgs e)
	{
		BackEndService.SubscribeEventCallback2(RunAction);
		BackEndService.SubscribeEventCallback3(RunAction2);
		if (Validate(_isEnabled, AppSettings.Stored.GetInstantTweaksApply().GetValueOrDefault()))
		{
			_isEnabled = true;
			UpdateUiAsync().ApplyTask(flag: false);
			BackEndService.RunAction6();
		}
		else if (BackEndService.IsEnabled22)
		{
			UpdateUiAsync().ApplyTask(flag: false);
		}
		else
		{
			CreateCancellationToken();
			UpdateUiAsync2().ApplyTask(flag: false);
		}
	}

	internal static bool Validate(bool enabled, bool flag)
	{
		return !enabled || flag;
	}

	private void OnRoutedEvent(object sender, RoutedEventArgs e)
	{
		BackEndService.UnsubscribeEventCallback2(RunAction);
		BackEndService.UnsubscribeEventCallback3(RunAction2);
		CancelOperation();
	}

	private void RunAction()
	{
		UpdateUiAsync().ApplyTask(flag: false);
	}

	private void RunAction2()
	{
		UpdateUiAsync2().ApplyTask(flag: false);
	}

	private async Task UpdateUiAsync()
	{
		CancellationToken cancellationToken = CreateCancellationToken();
		if (!base.IsVisible)
		{
			return;
		}
		await base.Dispatcher.InvokeAsync(delegate
		{
			if (!cancellationToken.IsCancellationRequested)
			{
				progressPath.BeginAnimation(Arc.EndAngleProperty, null);
				OptLevelPercentageTextBlock.Text = "0";
				OptLevelPercentageTextBlock.Foreground = Brushes.White;
				OptLevelPercentageTextBlock2.Foreground = Brushes.White;
				progressPath.EndAngle = 0.0;
				OptLevelTextBlock.Text = LocalizationService.GetString("Checkingtext");
			}
		});
	}

	private async Task UpdateUiAsync2()
	{
		CancellationToken cancellationToken = _cts.Token;
		if (!base.IsVisible)
		{
			return;
		}
		try
		{
			await Task.Delay(100, cancellationToken);
		}
		catch (OperationCanceledException)
		{
			return;
		}
		double amount = BackEndService.Amount;
		double amount2 = amount * 3.6;
		await base.Dispatcher.InvokeAsync(delegate
		{
			if (!cancellationToken.IsCancellationRequested && base.IsVisible)
			{
				VisualUtils.TextOptColorAnimation(OptLevelPercentageTextBlock, (float)amount);
				VisualUtils.TextOptColorAnimation(OptLevelPercentageTextBlock2, (float)amount);
				DoubleAnimation doubleAnimation = new DoubleAnimation(0.0, amount2, TimeSpan.FromMilliseconds(1200.0));
				Timeline.SetDesiredFrameRate(doubleAnimation, 60);
				progressPath.BeginAnimation(Arc.EndAngleProperty, doubleAnimation);
				VisualUtils.CircleColorAnimation(progressPath, (float)amount);
			}
		});
		try
		{
			await UpdateUiAsyncDouble(amount, cancellationToken);
		}
		catch (OperationCanceledException)
		{
			return;
		}
		await base.Dispatcher.InvokeAsync(delegate
		{
			if (!cancellationToken.IsCancellationRequested && base.IsVisible)
			{
				VisualUtils.SetOptimizationTextColorFromCircle(OptLevelTextBlock, amount);
				BackEndService.Text5 = OptLevelPercentageTextBlock.Text;
			}
		});
	}

	private CancellationToken CreateCancellationToken()
	{
		CancelOperation();
		_cts = new CancellationTokenSource();
		return _cts.Token;
	}

	private void CancelOperation()
	{
		_cts.Cancel();
	}

	private async Task UpdateUiAsyncDouble(double value, CancellationToken cancellationToken)
	{
		SubEntry subEntry2 = new SubEntry
		{
			CancellationToken = cancellationToken,
			OptLevelMainPage = this
		};
		int num = Math.Max(0, (int)Math.Round(value));
		int num2 = Math.Max(1, Math.Min(num, 30));
		for (int i = 1; i <= num2; i++)
		{
			SubEntry subEntry = subEntry2;
			subEntry.CancellationToken.ThrowIfCancellationRequested();
			int count = (int)Math.Round((double)num * (double)i / (double)num2);
			await base.Dispatcher.InvokeAsync(delegate
			{
				if (!subEntry.CancellationToken.IsCancellationRequested && subEntry.OptLevelMainPage.IsVisible)
				{
					subEntry.OptLevelMainPage.OptLevelPercentageTextBlock.Text = count.ToString();
				}
			});
			await Task.Delay(40, subEntry.CancellationToken);
		}
	}

}
