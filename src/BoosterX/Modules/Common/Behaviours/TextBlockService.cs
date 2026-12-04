using System;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;
using System.Windows.Threading;
using BoosterX.Core;

namespace BoosterX.Modules.Common.Behaviours;

public static class TextBlockService
{
	public static readonly DependencyProperty ShowToolTipWhenTrimmedProperty = DependencyProperty.RegisterAttached("ShowToolTipWhenTrimmed", typeof(bool), typeof(TextBlockService), new PropertyMetadata(false, ApplyDependencyObject));

	private static readonly DependencyProperty _dependencyProperty = DependencyProperty.RegisterAttached("HasOwnToolTip", typeof(bool), typeof(TextBlockService));

	private static readonly DependencyProperty _dependencyProperty2 = DependencyProperty.RegisterAttached("ManagedToolTip", typeof(bool), typeof(TextBlockService));

	private static readonly DependencyProperty _dependencyProperty3 = DependencyProperty.RegisterAttached("ObservedText", typeof(string), typeof(TextBlockService), new PropertyMetadata(null, ApplyDependencyObject2));

	private static readonly DependencyProperty _dependencyProperty4 = DependencyProperty.RegisterAttached("PendingOperation", typeof(DispatcherOperation), typeof(TextBlockService));

	private static readonly DependencyProperty _dependencyProperty5 = DependencyProperty.RegisterAttached("IsMonitoring", typeof(bool), typeof(TextBlockService));

	private static readonly Action<WeakReference<TextBlock>> _callback = ApplyWeakReference;

	public static bool GetShowToolTipWhenTrimmed(DependencyObject obj)
	{
		return (bool)obj.GetValue(ShowToolTipWhenTrimmedProperty);
	}

	public static void SetShowToolTipWhenTrimmed(DependencyObject obj, bool enabled)
	{
		obj.SetValue(ShowToolTipWhenTrimmedProperty, enabled);
	}

	private static void ApplyDependencyObject(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs e)
	{
		if (!(dependencyObject is TextBlock textBlock))
		{
			return;
		}
		try
		{
			if ((bool)e.NewValue)
			{
				bool flag = textBlock.ReadLocalValue(ToolTipService.ToolTipProperty) != DependencyProperty.UnsetValue;
				textBlock.SetValue(_dependencyProperty, flag);
				textBlock.SetValue(_dependencyProperty2, !flag);
				if (!flag)
				{
					BindingOperations.SetBinding(textBlock, _dependencyProperty3, new Binding
					{
						Path = new PropertyPath(TextBlock.TextProperty),
						RelativeSource = RelativeSource.Self,
						Mode = BindingMode.OneWay
					});
				}
				textBlock.Loaded -= RunAction;
				textBlock.Loaded += RunAction;
				textBlock.Unloaded -= RunAction2;
				textBlock.Unloaded += RunAction2;
				if (textBlock.IsLoaded)
				{
					ApplyTextBlock(textBlock);
				}
			}
			else
			{
				textBlock.Loaded -= RunAction;
				textBlock.Unloaded -= RunAction2;
				ApplyTextBlock2(textBlock);
				BindingOperations.ClearBinding(textBlock, _dependencyProperty3);
				if ((bool)textBlock.GetValue(_dependencyProperty2) && !(bool)textBlock.GetValue(_dependencyProperty))
				{
					textBlock.ClearValue(ToolTipService.ToolTipProperty);
				}
				textBlock.ClearValue(_dependencyProperty2);
				textBlock.ClearValue(_dependencyProperty);
			}
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("Failed to update TextBlock tooltip behavior", exception);
		}
	}

	private static void RunAction(object value, RoutedEventArgs e)
	{
		if (!(value is TextBlock textBlock))
		{
			return;
		}
		try
		{
			ApplyTextBlock(textBlock);
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("Failed to start TextBlock tooltip monitoring", exception);
		}
	}

	private static void RunAction2(object value, RoutedEventArgs e)
	{
		if (!(value is TextBlock textBlock))
		{
			return;
		}
		try
		{
			ApplyTextBlock2(textBlock);
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("Failed to stop TextBlock tooltip monitoring", exception);
		}
	}

	private static void ApplyTextBlock(TextBlock textBlock)
	{
		if ((bool)textBlock.GetValue(_dependencyProperty2) && !(bool)textBlock.GetValue(_dependencyProperty5))
		{
			textBlock.SizeChanged += RunAction3;
			textBlock.SetValue(_dependencyProperty5, true);
			UpdateUi(textBlock);
		}
	}

	private static void ApplyTextBlock2(TextBlock textBlock)
	{
		ApplyTextBlock3(textBlock);
		if ((bool)textBlock.GetValue(_dependencyProperty5))
		{
			textBlock.SizeChanged -= RunAction3;
			textBlock.ClearValue(_dependencyProperty5);
		}
	}

	private static void ApplyTextBlock3(TextBlock textBlock)
	{
		if (textBlock.ReadLocalValue(_dependencyProperty4) is DispatcherOperation dispatcherOperation)
		{
			textBlock.ClearValue(_dependencyProperty4);
			if (dispatcherOperation.Status == DispatcherOperationStatus.Pending)
			{
				dispatcherOperation.Abort();
			}
		}
	}

	private static void RunAction3(object value, SizeChangedEventArgs e)
	{
		UpdateUi(value as TextBlock);
	}

	private static void ApplyDependencyObject2(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs e)
	{
		UpdateUi(dependencyObject as TextBlock);
	}

	private static void UpdateUi(TextBlock textBlock)
	{
		if (textBlock != null && (bool)textBlock.GetValue(_dependencyProperty2) && (bool)textBlock.GetValue(_dependencyProperty5) && !(textBlock.ReadLocalValue(_dependencyProperty4) is DispatcherOperation))
		{
			DispatcherOperation value = textBlock.Dispatcher.BeginInvoke(_callback, DispatcherPriority.Background, new WeakReference<TextBlock>(textBlock));
			textBlock.SetValue(_dependencyProperty4, value);
		}
	}

	private static void ApplyWeakReference(WeakReference<TextBlock> weakReference)
	{
		if (!weakReference.TryGetTarget(out var target) || !(target.ReadLocalValue(_dependencyProperty4) is DispatcherOperation))
		{
			return;
		}
		target.ClearValue(_dependencyProperty4);
		if ((bool)target.GetValue(_dependencyProperty5))
		{
			try
			{
				ApplyTextBlock4(target);
			}
			catch (Exception exception)
			{
				AppLogger.WarnString("Failed to update TextBlock tooltip", exception);
			}
		}
	}

	private static void ApplyTextBlock4(TextBlock textBlock)
	{
		if ((bool)textBlock.GetValue(_dependencyProperty2))
		{
			if (!string.IsNullOrWhiteSpace(textBlock.Text) && IsValidTextBlock(textBlock))
			{
				ToolTipService.SetToolTip(textBlock, textBlock.Text);
			}
			else
			{
				textBlock.ClearValue(ToolTipService.ToolTipProperty);
			}
		}
	}

	private static bool IsValidTextBlock(TextBlock textBlock)
	{
		double actualWidth = textBlock.ActualWidth;
		double actualHeight = textBlock.ActualHeight;
		if (!double.IsNaN(actualWidth) && !double.IsInfinity(actualWidth) && !(actualWidth <= 0.0) && !double.IsNaN(actualHeight) && !double.IsInfinity(actualHeight) && actualHeight > 0.0)
		{
			Typeface typeface = new Typeface(textBlock.FontFamily, textBlock.FontStyle, textBlock.FontWeight, textBlock.FontStretch);
			FormattedText formattedText = new FormattedText(textBlock.Text, CultureInfo.CurrentCulture, textBlock.FlowDirection, typeface, textBlock.FontSize, textBlock.Foreground, VisualTreeHelper.GetDpi(textBlock).PixelsPerDip);
			if (textBlock.TextWrapping != TextWrapping.NoWrap)
			{
				formattedText.MaxTextWidth = actualWidth;
			}
			if (textBlock.TextWrapping != TextWrapping.NoWrap)
			{
				return formattedText.Height > actualHeight + 1.0;
			}
			return formattedText.WidthIncludingTrailingWhitespace > actualWidth + 1.0;
		}
		return false;
	}
}
