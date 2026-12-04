using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using BoosterX.Core;
using BoosterX.Modules.Common.Utils.UI;
using BoosterX.Modules.MainPage.Modules.BeginOptimization.Analisis;
using BoosterX.Modules.MainPage.Modules.BeginOptimization.Questionare;
using BoosterX.Modules.MainWindow;

namespace BoosterX.Modules.MainPage.Modules.BeginOptimization;

public sealed partial class BeginOptimization : Page
{
	private TimeSpan _duration = TimeSpan.FromMilliseconds(300.0);















	private bool _isEnabled;

	public BeginOptimization()
	{
		InitializeComponent();
	}

	private void BackButton_Click(object sender, RoutedEventArgs e)
	{
		Application.Current.Dispatcher.Invoke(delegate
		{
			BoosterX.Core.NavigationService.GetInstance().Navigate<AnalisisPage>(BoosterX.Core.NavigationService.GetInstance().GetFrame(), flag: false);
		});
	}

	private void QuestButton_MouseEnter(object sender, MouseEventArgs e)
	{
		VisualUtils.ChangeValueAnim(NameTB, _duration, Page.FontSizeProperty, 45.0);
		VisualUtils.ChangeValueAnim(ImageBig, _duration, FrameworkElement.HeightProperty, 250.0);
		VisualUtils.GoVisibleNoWait(GradientBackground, _duration);
		VisualUtils.ChangeValueAnim(ImageSmall1, _duration, UIElement.OpacityProperty, 0.8);
		VisualUtils.ChangeValueAnim(ImageSmall2, _duration, UIElement.OpacityProperty, 0.8);
		VisualUtils.ChangeRotation(ImageSmall1Rotate, _duration, 15.0);
		VisualUtils.ChangeRotation(ImageSmall2Rotate, _duration, -15.0);
		VisualUtils.AnimateMargin(ImageSmall1, _duration, new Thickness(170.0, 110.0, 0.0, 0.0));
		VisualUtils.AnimateMargin(ImageSmall2, _duration, new Thickness(0.0, 110.0, 170.0, 0.0));
		VisualUtils.AnimateMargin(ImageBig, _duration, new Thickness(0.0, 0.0, 0.0, 0.0));
	}

	private void QuestButton_MouseLeave(object sender, MouseEventArgs e)
	{
		VisualUtils.ChangeValueAnim(NameTB, _duration, Page.FontSizeProperty, 30.0);
		VisualUtils.ChangeValueAnim(ImageBig, _duration, FrameworkElement.HeightProperty, 200.0);
		VisualUtils.GoDarkNoWait(GradientBackground, _duration);
		VisualUtils.ChangeValueAnim(ImageSmall1, _duration, UIElement.OpacityProperty, 0.0);
		VisualUtils.ChangeValueAnim(ImageSmall2, _duration, UIElement.OpacityProperty, 0.0);
		VisualUtils.ChangeRotation(ImageSmall1Rotate, _duration, 0.0);
		VisualUtils.ChangeRotation(ImageSmall2Rotate, _duration, 0.0);
		VisualUtils.AnimateMargin(ImageSmall1, _duration, new Thickness(170.0, 50.0, 0.0, 0.0));
		VisualUtils.AnimateMargin(ImageSmall2, _duration, new Thickness(0.0, 50.0, 170.0, 0.0));
		VisualUtils.AnimateMargin(ImageBig, _duration, new Thickness(0.0, 0.0, 0.0, 20.0));
	}

	private void ExpertButton_MouseEnter(object sender, MouseEventArgs e)
	{
		VisualUtils.ChangeValueAnim(NameTB2, _duration, Page.FontSizeProperty, 40.0);
		VisualUtils.GoVisibleNoWait(GradientBackground2, _duration);
		VisualUtils.GoVisibleNoWait(ImageSmall12, _duration);
		VisualUtils.ChangeValueAnim(ImageSmall12, _duration, UIElement.OpacityProperty, 0.8);
		VisualUtils.ChangeValueAnim(ImageBig2, _duration, FrameworkElement.HeightProperty, 230.0);
		VisualUtils.AnimateMargin(ImageSmall12, _duration, new Thickness(0.0, 0.0, 37.0, 12.0));
	}

	private void ExpertButton_MouseLeave(object sender, MouseEventArgs e)
	{
		VisualUtils.ChangeValueAnim(NameTB2, _duration, Page.FontSizeProperty, 30.0);
		VisualUtils.GoDarkNoWait(GradientBackground2, _duration);
		VisualUtils.GoDarkNoWait(ImageSmall12, _duration);
		VisualUtils.ChangeValueAnim(ImageSmall12, _duration, UIElement.OpacityProperty, 0.0);
		VisualUtils.ChangeValueAnim(ImageBig2, _duration, FrameworkElement.HeightProperty, 200.0);
		VisualUtils.AnimateMargin(ImageSmall12, _duration, new Thickness(0.0, 0.0, 70.0, 45.0));
	}

	private void ExpertButton_Click(object sender, RoutedEventArgs e)
	{
		Application.Current.Dispatcher.Invoke(ResetState);
	}

	private void QuestButton_Click(object sender, RoutedEventArgs e)
	{
		Application.Current.Dispatcher.Invoke(delegate
		{
			BoosterX.Core.NavigationService.GetInstance().Navigate<QuestionPage>(BoosterX.Core.NavigationService.GetInstance().GetFrame(), flag: false);
		});
	}

	private void ResetState()
	{
		TweakQueueManager.GetInstance().RunAction3();
		BoosterX.Core.NavigationService.GetInstance().GetList().Clear();
		BackEndService.IsEnabled20 = true;
		((BoosterX.Modules.MainWindow.MainWindow)Window.GetWindow(this)).TweakingButton.IsChecked = true;
	}
}
