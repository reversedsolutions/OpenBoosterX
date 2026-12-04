using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Animation;
using BoosterX.Modules.Common.Utils.UI;

namespace BoosterX.Modules.MainPage.Modules.BeginOptimization.Analisis.UserControls;

public sealed partial class BatteryUc : UserControl
{
	public static readonly DependencyProperty DependencyProperty = DependencyProperty.Register("BatteryLevel", typeof(double), typeof(BatteryUc), new PropertyMetadata(0.0, ApplyDependencyObject));

	private double _amount;

	private Window _window;







	private bool _isEnabled;

	public double BatteryLevel
	{
		get
		{
			return (double)GetValue(DependencyProperty);
		}
		set
		{
			SetValue(DependencyProperty, value);
		}
	}

	public BatteryUc()
	{
		InitializeComponent();
		base.Loaded += OnRoutedEvent;
		RootGrid.SizeChanged += OnSizeChanged;
	}

	private void RunAction(object sender, EventArgs e)
	{
		if (_window != null)
		{
			double num = _window.Left - _amount;
			_amount = _window.Left;
			if (!(Math.Abs(num) < 0.5))
			{
				double val = num;
				double value = Math.Max(-10.0, Math.Min(10.0, val));
				AnimateLayoutDouble(value);
			}
		}
	}

	private static void ApplyDependencyObject(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs e)
	{
		((BatteryUc)dependencyObject).AnimateLayout((double)e.NewValue);
	}

	private void AnimateLayout(double value)
	{
		VisualUtils.AnimatePercentage(PercentTextBlock, value);
		double num = Math.Max(0.0, RootGrid.ActualHeight - 24.0) * Math.Min(Math.Max(value, 0.0), 100.0) / 100.0;
		num = ((num < 20.0) ? 20.0 : num);
		DoubleAnimation animation = new DoubleAnimation
		{
			To = num,
			Duration = TimeSpan.FromMilliseconds(2500.0),
			EasingFunction = new QuadraticEase
			{
				EasingMode = EasingMode.EaseOut
			}
		};
		MainProgress.BeginAnimation(FrameworkElement.HeightProperty, animation);
		if (value < 6.0)
		{
			((Storyboard)FindResource("AnimateLevelStrokeGreen2")).Begin(StrokeBorder);
			((Storyboard)FindResource("AnimateLevelBackgroundGreen2")).Begin(LineBorder);
			((Storyboard)FindResource("AnimateLevelBackgroundGreen")).Begin(MainProgress);
		}
		else if (value < 15.0)
		{
			((Storyboard)FindResource("AnimateLevelStrokeYellow")).Begin(StrokeBorder);
			((Storyboard)FindResource("AnimateLevelBackgroundYellow")).Begin(LineBorder);
			((Storyboard)FindResource("AnimateLevelBackgroundYellow")).Begin(MainProgress);
		}
		else
		{
			((Storyboard)FindResource("AnimateLevelStrokeRed")).Begin(StrokeBorder);
			((Storyboard)FindResource("AnimateLevelBackgroundRed")).Begin(LineBorder);
			((Storyboard)FindResource("AnimateLevelBackgroundRed")).Begin(MainProgress);
		}
	}

	private void AnimateLayoutDouble(double value)
	{
		DoubleAnimation doubleAnimation = new DoubleAnimation
		{
			To = value,
			Duration = TimeSpan.FromMilliseconds(200.0),
			EasingFunction = new QuadraticEase
			{
				EasingMode = EasingMode.EaseOut
			}
		};
		DoubleAnimation doubleAnimation2 = new DoubleAnimation
		{
			To = 0.0,
			BeginTime = TimeSpan.FromMilliseconds(201.0),
			Duration = TimeSpan.FromMilliseconds(800.0),
			EasingFunction = new ExponentialEase
			{
				EasingMode = EasingMode.EaseOut
			}
		};
		Storyboard obj = new Storyboard
		{
			Children = 
			{
				(Timeline)doubleAnimation,
				(Timeline)doubleAnimation2
			}
		};
		Storyboard.SetTarget(doubleAnimation, SloshTransform);
		Storyboard.SetTarget(doubleAnimation2, SloshTransform);
		Storyboard.SetTargetProperty(doubleAnimation, new PropertyPath(SkewTransform.AngleYProperty));
		Storyboard.SetTargetProperty(doubleAnimation2, new PropertyPath(SkewTransform.AngleYProperty));
		obj.Begin();
	}

	private void OnRoutedEvent(object sender, RoutedEventArgs e)
	{
		AnimateLayout(BatteryLevel);
	}

	private void OnSizeChanged(object sender, SizeChangedEventArgs e)
	{
		AnimateLayout(BatteryLevel);
	}
}
