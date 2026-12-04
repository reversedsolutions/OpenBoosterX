using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Shapes;
using BoosterX.Core;
using BoosterX.Modules.Common.UserControls.CustomProgressBar;
using BoosterX.Modules.Common.Utils.UI;
using Microsoft.Expression.Shapes;

namespace BoosterX.Modules.Common.UserControls.Optlevelucs;

public sealed partial class Optlevelleftmenu : UserControl
{




	private bool _isEnabled;

	public Optlevelleftmenu()
	{
		InitializeComponent();
		base.Loaded += OnRoutedEvent;
		base.Unloaded += OnRoutedEvent2;
	}

	private async void RunAction()
	{
		await base.Dispatcher.InvokeAsync(AnimateLayout);
	}

	private async void RunAction2()
	{
		await Task.Delay(100);
		double amount = BackEndService.Amount;
		await base.Dispatcher.InvokeAsync(delegate
		{
			if (base.IsLoaded)
			{
				VisualUtils.AnimatePercentage(OptLevelPercentageTextBlock, amount);
				VisualUtils.TextOptColorAnimation(OptLevelPercentageTextBlock, (float)amount);
				VisualUtils.TextOptColorAnimation(OptLevelPercentageTextBlock2, (float)amount);
				VisualUtils.ChangeValueAnim(OptLevelCircle.progressPath, TimeSpan.FromSeconds(3.0), Arc.EndAngleProperty, amount * 3.6);
				VisualUtils.CircleColorAnimation(OptLevelCircle, (float)amount);
			}
		});
		await Task.Delay(3000);
		await base.Dispatcher.InvokeAsync(delegate
		{
			if (base.IsLoaded)
			{
				((Storyboard)OptLevelCircle.Resources["ShowShadow"]).Begin();
			}
		});
	}

	private void OnRoutedEvent(object sender, RoutedEventArgs e)
	{
		BackEndService.UnsubscribeEventCallback2(RunAction);
		BackEndService.UnsubscribeEventCallback3(RunAction2);
		BackEndService.SubscribeEventCallback2(RunAction);
		BackEndService.SubscribeEventCallback3(RunAction2);
		if (BackEndService.IsEnabled22)
		{
			RunAction();
		}
		else
		{
			RunAction2();
		}
	}

	private void OnRoutedEvent2(object sender, RoutedEventArgs e)
	{
		BackEndService.UnsubscribeEventCallback2(RunAction);
		BackEndService.UnsubscribeEventCallback3(RunAction2);
	}

	private void AnimateLayout()
	{
		if (base.IsLoaded)
		{
			OptLevelPercentageTextBlock.Text = "0";
			OptLevelPercentageTextBlock.Foreground = Brushes.White;
			OptLevelPercentageTextBlock2.Foreground = Brushes.White;
			VisualUtils.CircleColorAnimation(OptLevelCircle.progressPath, 0f);
			VisualUtils.ChangeValueAnim(OptLevelCircle.progressPath, TimeSpan.FromSeconds(0.1), Arc.EndAngleProperty, 0.0);
			((Storyboard)OptLevelCircle.Resources["HideShadow"]).Begin();
		}
	}
}
