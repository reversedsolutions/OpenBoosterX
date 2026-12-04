using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace BoosterX.Modules.Common.UserControls.Loading;

public sealed partial class Loadingucsmall : UserControl
{
	private bool _isEnabled;


	private bool _isEnabled2;

	public Loadingucsmall()
	{
		InitializeComponent();
		base.Loaded += OnRoutedEvent;
		base.Unloaded += OnRoutedEvent2;
	}

	private void OnIsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
	{
		AddEntry();
	}

	private void AddEntry()
	{
		if (base.IsLoaded && base.IsVisible)
		{
			if (!_isEnabled)
			{
				_isEnabled = true;
				ColorAnimationUsingKeyFrames colorAnimationUsingKeyFrames = new ColorAnimationUsingKeyFrames
				{
					Duration = TimeSpan.FromMilliseconds(1500.0),
					RepeatBehavior = RepeatBehavior.Forever
				};
				Color value = Color.FromArgb(191, 32, 38, 59);
				colorAnimationUsingKeyFrames.KeyFrames.Add(new LinearColorKeyFrame(value, KeyTime.FromTimeSpan(TimeSpan.Zero)));
				colorAnimationUsingKeyFrames.KeyFrames.Add(new LinearColorKeyFrame(value, KeyTime.FromTimeSpan(TimeSpan.FromMilliseconds(200.0))));
				colorAnimationUsingKeyFrames.KeyFrames.Add(new LinearColorKeyFrame(Color.FromArgb(191, 87, 102, 161), KeyTime.FromTimeSpan(TimeSpan.FromMilliseconds(800.0))));
				colorAnimationUsingKeyFrames.KeyFrames.Add(new LinearColorKeyFrame(value, KeyTime.FromTimeSpan(TimeSpan.FromMilliseconds(1200.0))));
				DoubleAnimationUsingKeyFrames doubleAnimationUsingKeyFrames = new DoubleAnimationUsingKeyFrames
				{
					Duration = TimeSpan.FromMilliseconds(1500.0),
					RepeatBehavior = RepeatBehavior.Forever
				};
				doubleAnimationUsingKeyFrames.KeyFrames.Add(new LinearDoubleKeyFrame(0.999, KeyTime.FromTimeSpan(TimeSpan.Zero)));
				doubleAnimationUsingKeyFrames.KeyFrames.Add(new LinearDoubleKeyFrame(0.999, KeyTime.FromTimeSpan(TimeSpan.FromMilliseconds(400.0))));
				doubleAnimationUsingKeyFrames.KeyFrames.Add(new LinearDoubleKeyFrame(0.001, KeyTime.FromTimeSpan(TimeSpan.FromMilliseconds(1000.0))));
				Timeline.SetDesiredFrameRate(colorAnimationUsingKeyFrames, 30);
				Timeline.SetDesiredFrameRate(doubleAnimationUsingKeyFrames, 30);
				MovingAnim.BeginAnimation(GradientStop.ColorProperty, colorAnimationUsingKeyFrames);
				MovingAnim.BeginAnimation(GradientStop.OffsetProperty, doubleAnimationUsingKeyFrames);
			}
		}
		else
		{
			RunAction();
		}
	}

	private void RunAction()
	{
		if (MovingAnim != null)
		{
			MovingAnim.BeginAnimation(GradientStop.ColorProperty, null);
			MovingAnim.BeginAnimation(GradientStop.OffsetProperty, null);
			_isEnabled = false;
		}
	}

	private void OnRoutedEvent(object sender, RoutedEventArgs e)
	{
		AddEntry();
	}

	private void OnRoutedEvent2(object sender, RoutedEventArgs e)
	{
		RunAction();
	}
}
