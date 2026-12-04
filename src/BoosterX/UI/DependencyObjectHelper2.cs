using System.Windows;
using System.Windows.Input;
using System.Windows.Media;

namespace BoosterX.UI;

internal static class DependencyObjectHelper2
{
	public static readonly DependencyProperty DependencyProperty = DependencyProperty.RegisterAttached("Enabled", typeof(bool), typeof(DependencyObjectHelper2), new PropertyMetadata(false, ApplyDependencyObject));

	public static bool GetEnabled(DependencyObject dependencyObject)
	{
		return (bool)dependencyObject.GetValue(DependencyProperty);
	}

	public static void SetEnabled(DependencyObject dependencyObject, bool flag)
	{
		dependencyObject.SetValue(DependencyProperty, flag);
	}

	private static void ApplyDependencyObject(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs e)
	{
		if (dependencyObject is UIElement uIElement)
		{
			if ((bool)e.NewValue)
			{
				uIElement.PreviewMouseWheel += RunAction;
			}
			else
			{
				uIElement.PreviewMouseWheel -= RunAction;
			}
		}
	}

	private static void RunAction(object value, MouseWheelEventArgs e)
	{
		e.Handled = true;
		MouseWheelEventArgs e2 = new MouseWheelEventArgs(e.MouseDevice, e.Timestamp, e.Delta)
		{
			RoutedEvent = UIElement.MouseWheelEvent,
			Source = value
		};
		Compute<UIElement>(value as DependencyObject).RaiseEvent(e2);
	}

	private static T Compute<T>(DependencyObject dependencyObject) where T : DependencyObject
	{
		T val;
		do
		{
			if (dependencyObject != null)
			{
				dependencyObject = VisualTreeHelper.GetParent(dependencyObject);
				val = dependencyObject as T;
				continue;
			}
			return null;
		}
		while (val == null);
		return val;
	}
}
