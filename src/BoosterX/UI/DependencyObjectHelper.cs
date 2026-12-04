using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;

namespace BoosterX.UI;

internal static class DependencyObjectHelper
{
	public static readonly DependencyProperty DependencyProperty = DependencyProperty.RegisterAttached("Enabled", typeof(bool), typeof(DependencyObjectHelper), new PropertyMetadata(false, ApplyDependencyObject));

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
		if (dependencyObject is TextBox textBox)
		{
			if ((bool)e.NewValue)
			{
				textBox.GotKeyboardFocus += RunAction;
				textBox.PreviewMouseLeftButtonDown += RunAction2;
				textBox.PreviewKeyDown += RunAction3;
			}
			else
			{
				textBox.GotKeyboardFocus -= RunAction;
				textBox.PreviewMouseLeftButtonDown -= RunAction2;
				textBox.PreviewKeyDown -= RunAction3;
			}
		}
	}

	private static void RunAction(object value, KeyboardFocusChangedEventArgs e)
	{
		if (value is TextBox textBox)
		{
			textBox.SelectAll();
		}
	}

	private static void RunAction2(object value, MouseButtonEventArgs e)
	{
		if (value is TextBox textBox)
		{
			if (!textBox.IsKeyboardFocusWithin)
			{
				e.Handled = true;
				textBox.Focus();
			}
			else
			{
				textBox.SelectAll();
				e.Handled = true;
			}
		}
	}

	private static void RunAction3(object value, KeyEventArgs e)
	{
		if (e != null && value is TextBox textBox && e.Key == Key.Return && !textBox.AcceptsReturn && (Keyboard.Modifiers & ModifierKeys.Control) != ModifierKeys.Control && (Keyboard.Modifiers & ModifierKeys.Shift) != ModifierKeys.Shift && (Keyboard.Modifiers & ModifierKeys.Alt) != ModifierKeys.Alt)
		{
			e.Handled = true;
			ApplyTextBox(textBox);
		}
	}

	private static void ApplyTextBox(TextBox textBox)
	{
		if (textBox != null)
		{
			ApplyTextBox2(textBox);
			if (!textBox.MoveFocus(new TraversalRequest(FocusNavigationDirection.Next)))
			{
				Keyboard.ClearFocus();
			}
		}
	}

	private static void ApplyTextBox2(TextBox textBox)
	{
		BindingExpression bindingExpression = textBox.GetBindingExpression(TextBox.TextProperty);
		if (bindingExpression?.ParentBinding != null && bindingExpression.ParentBinding.Mode != BindingMode.OneWay)
		{
			bindingExpression.UpdateSource();
		}
	}
}
