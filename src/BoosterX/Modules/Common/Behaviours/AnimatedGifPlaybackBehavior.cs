using System.Windows;
using System.Windows.Controls;
using XamlAnimatedGif;

namespace BoosterX.Modules.Common.Behaviours;

public static class AnimatedGifPlaybackBehavior
{
	public static readonly DependencyProperty IsEnabledProperty = DependencyProperty.RegisterAttached("IsEnabled", typeof(bool), typeof(AnimatedGifPlaybackBehavior), new PropertyMetadata(false, ApplyDependencyObject));

	public static bool GetIsEnabled(DependencyObject obj)
	{
		return (bool)obj.GetValue(IsEnabledProperty);
	}

	public static void SetIsEnabled(DependencyObject obj, bool enabled)
	{
		obj.SetValue(IsEnabledProperty, enabled);
	}

	private static void ApplyDependencyObject(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs e)
	{
		if (dependencyObject is Image image)
		{
			if ((bool)e.NewValue)
			{
				AnimationBehavior.SetAutoStart(image, value: false);
				AnimationBehavior.SetCacheFramesInMemory(image, value: false);
				AnimationBehavior.AddLoadedHandler(image, RunAction);
				image.Loaded += RunAction2;
				image.Unloaded += RunAction3;
				image.IsVisibleChanged += RunAction4;
				ApplyImage(image);
			}
			else
			{
				ApplyImage2(image);
				AnimationBehavior.RemoveLoadedHandler(image, RunAction);
				image.Loaded -= RunAction2;
				image.Unloaded -= RunAction3;
				image.IsVisibleChanged -= RunAction4;
			}
		}
	}

	private static void RunAction(object value, RoutedEventArgs e)
	{
		ApplyImage(value as Image);
	}

	private static void RunAction2(object value, RoutedEventArgs e)
	{
		ApplyImage(value as Image);
	}

	private static void RunAction3(object value, RoutedEventArgs e)
	{
		ApplyImage2(value as Image);
	}

	private static void RunAction4(object value, DependencyPropertyChangedEventArgs e)
	{
		ApplyImage(value as Image);
	}

	private static void ApplyImage(Image image)
	{
		if (image == null)
		{
			return;
		}
		Animator animator = AnimationBehavior.GetAnimator(image);
		if (animator != null)
		{
			if (image.IsLoaded && image.IsVisible)
			{
				animator.Play();
			}
			else
			{
				animator.Pause();
			}
		}
	}

	private static void ApplyImage2(Image image)
	{
		AnimationBehavior.GetAnimator(image)?.Pause();
	}
}
