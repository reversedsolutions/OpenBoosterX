using System;
using System.Windows;
using System.Windows.Media.Animation;
using System.Windows.Threading;
using BoosterX.Core;

namespace BoosterX.UI;

internal static class CurrentAnimationHelper
{
	private static readonly DependencyPropertyKey _dependencyPropertyKey = DependencyProperty.RegisterAttachedReadOnly("CurrentAnimation", typeof(AnimationTimeline), typeof(CurrentAnimationHelper), new PropertyMetadata(null));

	public static readonly DependencyProperty DependencyProperty = DependencyProperty.RegisterAttached("IsExpanded", typeof(bool), typeof(CurrentAnimationHelper), new PropertyMetadata(false, UpdateUi));

	private static readonly KeySpline _keySpline = new KeySpline
	{
		ControlPoint1 = new Point(0.5, 0.0),
		ControlPoint2 = new Point(0.0, 1.0)
	};

	public static bool GetIsExpanded(DependencyObject dependencyObject)
	{
		return (bool)dependencyObject.GetValue(DependencyProperty);
	}

	public static void SetIsExpanded(DependencyObject dependencyObject, bool flag)
	{
		dependencyObject.SetValue(DependencyProperty, flag);
	}

	private static AnimationTimeline GetCurrentAnimation(DependencyObject dependencyObject)
	{
		return (AnimationTimeline)dependencyObject.GetValue(_dependencyPropertyKey.DependencyProperty);
	}

	private static void SetCurrentAnimation(DependencyObject dependencyObject, AnimationTimeline animationTimeline)
	{
		dependencyObject.SetValue(_dependencyPropertyKey, animationTimeline);
	}

	private static void UpdateUi(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs e)
	{
		FrameworkElement frameworkElement = dependencyObject as FrameworkElement;
		if (frameworkElement == null)
		{
			return;
		}
		bool isEnabled = (bool)e.NewValue;
		if (frameworkElement.IsLoaded && !AppSettings.Stored.GetSlowPCMode().GetValueOrDefault())
		{
			frameworkElement.Dispatcher.BeginInvoke((Action)delegate
			{
				ApplyFrameworkElement2(frameworkElement, isEnabled);
			}, DispatcherPriority.Loaded);
		}
		else
		{
			ApplyFrameworkElement(frameworkElement, isEnabled);
		}
	}

	private static void ApplyFrameworkElement(FrameworkElement element, bool flag)
	{
		element.BeginAnimation(FrameworkElement.HeightProperty, null);
		element.BeginAnimation(UIElement.OpacityProperty, null);
		element.SetCurrentValue(FrameworkElement.HeightProperty, double.NaN);
		element.Opacity = (flag ? 1 : 0);
		element.Visibility = ((!flag) ? Visibility.Collapsed : Visibility.Visible);
	}

	private static DoubleAnimationUsingKeyFrames ResolveDoubleAnimationUsingKeyFrames(double value, double amount, TimeSpan timeout)
	{
		return new DoubleAnimationUsingKeyFrames
		{
			Duration = timeout,
			KeyFrames = 
			{
				(DoubleKeyFrame)new DiscreteDoubleKeyFrame(value, KeyTime.FromTimeSpan(TimeSpan.Zero)),
				(DoubleKeyFrame)new SplineDoubleKeyFrame
				{
					Value = amount,
					KeyTime = KeyTime.FromTimeSpan(timeout),
					KeySpline = _keySpline
				}
			}
		};
	}

	private static void ApplyFrameworkElement2(FrameworkElement element, bool flag)
	{
		element.SnapsToDevicePixels = true;
		element.SetCurrentValue(UIElement.ClipToBoundsProperty, true);
		if (flag)
		{
			double value7 = ((element.Visibility == Visibility.Visible) ? Math.Max(0.0, element.ActualHeight) : 0.0);
			double fromValue = ((element.Visibility == Visibility.Visible) ? element.Opacity : 0.0);
			element.Visibility = Visibility.Visible;
			element.BeginAnimation(FrameworkElement.HeightProperty, null);
			element.SetCurrentValue(FrameworkElement.HeightProperty, double.NaN);
			element.UpdateLayout();
			double num = Math.Max(0.0, element.ActualHeight);
			if (num <= 0.0)
			{
				ApplyFrameworkElement(element, flag: true);
				return;
			}
			DoubleAnimationUsingKeyFrames _value2 = ResolveDoubleAnimationUsingKeyFrames(value7, num, TimeSpan.FromMilliseconds(220.0));
			DoubleAnimation animation = new DoubleAnimation(fromValue, 1.0, TimeSpan.FromMilliseconds(180.0));
			SetCurrentAnimation(element, _value2);
			_value2.Completed += delegate
			{
				if (GetCurrentAnimation(element) == _value2)
				{
					element.BeginAnimation(FrameworkElement.HeightProperty, null);
					element.SetCurrentValue(FrameworkElement.HeightProperty, double.NaN);
				}
			};
			element.BeginAnimation(FrameworkElement.HeightProperty, _value2, HandoffBehavior.SnapshotAndReplace);
			element.BeginAnimation(UIElement.OpacityProperty, animation, HandoffBehavior.SnapshotAndReplace);
			return;
		}
		double num2 = Math.Max(0.0, element.ActualHeight);
		if (!(num2 <= 0.0) && element.Visibility == Visibility.Visible)
		{
			DoubleAnimationUsingKeyFrames _value = ResolveDoubleAnimationUsingKeyFrames(num2, 0.0, TimeSpan.FromMilliseconds(180.0));
			DoubleAnimation animation2 = new DoubleAnimation(element.Opacity, 0.0, TimeSpan.FromMilliseconds(150.0));
			SetCurrentAnimation(element, _value);
			_value.Completed += delegate
			{
				if (GetCurrentAnimation(element) == _value)
				{
					element.BeginAnimation(FrameworkElement.HeightProperty, null);
					element.SetCurrentValue(FrameworkElement.HeightProperty, double.NaN);
					element.Visibility = Visibility.Collapsed;
				}
			};
			element.BeginAnimation(FrameworkElement.HeightProperty, _value, HandoffBehavior.SnapshotAndReplace);
			element.BeginAnimation(UIElement.OpacityProperty, animation2, HandoffBehavior.SnapshotAndReplace);
		}
		else
		{
			ApplyFrameworkElement(element, flag: false);
		}
	}
}
