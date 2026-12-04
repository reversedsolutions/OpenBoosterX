using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Threading;

namespace BoosterX.UI;

internal static class StoredIsReversedHelper
{
	private static readonly DependencyProperty _dependencyProperty = DependencyProperty.RegisterAttached("StoredIsReversed", typeof(bool), typeof(StoredIsReversedHelper), new PropertyMetadata(false));

	private static readonly DependencyProperty _dependencyProperty2 = DependencyProperty.RegisterAttached("HasStoredPolarity", typeof(bool), typeof(StoredIsReversedHelper), new PropertyMetadata(false));

	public static readonly DependencyProperty DependencyProperty = DependencyProperty.RegisterAttached("IsReversed", typeof(bool), typeof(StoredIsReversedHelper), new PropertyMetadata(false));

	public static readonly DependencyProperty DependencyProperty2 = DependencyProperty.RegisterAttached("Enabled", typeof(bool), typeof(StoredIsReversedHelper), new PropertyMetadata(false, ApplyDependencyObject));

	public static bool GetIsReversed(DependencyObject dependencyObject)
	{
		return (bool)dependencyObject.GetValue(DependencyProperty);
	}

	public static void SetIsReversed(DependencyObject dependencyObject, bool flag)
	{
		dependencyObject.SetValue(DependencyProperty, flag);
	}

	public static bool GetEnabled(DependencyObject dependencyObject)
	{
		return (bool)dependencyObject.GetValue(DependencyProperty2);
	}

	public static void SetEnabled(DependencyObject dependencyObject, bool flag)
	{
		dependencyObject.SetValue(DependencyProperty2, flag);
	}

	internal static string FormatText(bool enabled, bool? flag)
	{
		if (!flag.HasValue)
		{
			return "InitialDashSwitchStyle";
		}
		if (enabled)
		{
			if (!flag.Value)
			{
				return "InitialLeftOFFSwitchStyle";
			}
			return "InitialRightONSwitchStyle";
		}
		if (!flag.Value)
		{
			return "InitialRightOFFSwitchStyle";
		}
		return "InitialLeftONSwitchStyle";
	}

	private static void ApplyDependencyObject(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs e)
	{
		if (!(dependencyObject is CheckBox checkBox))
		{
			return;
		}
		if ((bool)e.NewValue)
		{
			ApplyCheckBox(checkBox);
			checkBox.Loaded += RunAction;
			checkBox.DataContextChanged += RunAction2;
			if (checkBox.IsLoaded)
			{
				UpdateUi(checkBox, checkBox.DataContext);
			}
		}
		else
		{
			checkBox.Loaded -= RunAction;
			checkBox.DataContextChanged -= RunAction2;
		}
	}

	private static void RunAction(object value, RoutedEventArgs e)
	{
		CheckBox obj = (CheckBox)value;
		ApplyCheckBox(obj);
		UpdateUi(obj, obj.DataContext);
	}

	private static void RunAction2(object value, DependencyPropertyChangedEventArgs e)
	{
		UpdateUi((CheckBox)value, e.NewValue);
	}

	private static void ApplyCheckBox(CheckBox checkBox)
	{
		if (!BindingOperations.IsDataBound(checkBox, FrameworkElement.StyleProperty) && !(bool)checkBox.GetValue(_dependencyProperty2))
		{
			checkBox.SetValue(_dependencyProperty, GetIsReversed(checkBox));
			checkBox.SetValue(_dependencyProperty2, true);
		}
	}

	private static void UpdateUi(CheckBox checkBox, object target)
	{
		checkBox.Dispatcher.BeginInvoke(DispatcherPriority.DataBind, (Action)delegate
		{
			if (checkBox.DataContext == target && GetEnabled(checkBox))
			{
				ApplyCheckBox2(checkBox);
			}
		});
	}

	internal static void ApplyCheckBox2(CheckBox checkBox)
	{
		if (!BindingOperations.IsDataBound(checkBox, FrameworkElement.StyleProperty) && (bool)checkBox.GetValue(_dependencyProperty2) && checkBox.Style?.BasedOn == null)
		{
			bool enabled = (bool)checkBox.GetValue(_dependencyProperty);
			checkBox.SetResourceReference(FrameworkElement.StyleProperty, FormatText(enabled, checkBox.IsChecked));
			checkBox.ApplyTemplate();
		}
		if (VisualStateManager.GoToState(checkBox, "Rebinding", useTransitions: false))
		{
			string stateName = (checkBox.IsChecked.GetValueOrDefault() ? "Checked" : ((checkBox.IsChecked == false) ? "Unchecked" : "Indeterminate"));
			VisualStateManager.GoToState(checkBox, stateName, useTransitions: false);
			VisualStateManager.GoToState(checkBox, checkBox.IsEnabled ? "Normal" : "Disabled", useTransitions: false);
		}
	}
}
