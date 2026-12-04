using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Threading;
using BoosterX.Core;
using BoosterX.Modules.AppFeatures.Modules.AmdPboTuner;

namespace BoosterX.Modules.AppFeatures.Modules.BottleneckChecker;

public sealed partial class BottleneckCheckerPage : Page
{







	private bool _isEnabled;

	public BottleneckCheckerPage()
	{
		InitializeComponent();
		base.DataContext = new BottleneckCheckerViewModel(this);
	}

	private BottleneckCheckerViewModel GetBottleneckCheckerViewModel()
	{
		return base.DataContext as BottleneckCheckerViewModel;
	}

	private void BackButton_Click(object sender, RoutedEventArgs e)
	{
		BoosterX.Core.NavigationService.GetInstance().Navigate<AppfeaturesPage>(BoosterX.Core.NavigationService.GetInstance().GetFrame(), flag: false);
	}

	private void CpuSearchBox_GotKeyboardFocus(object sender, KeyboardFocusChangedEventArgs e)
	{
		RunAction(sender);
		UpdateUi(sender);
	}

	private void GpuSearchBox_GotKeyboardFocus(object sender, KeyboardFocusChangedEventArgs e)
	{
		RunAction(sender);
		UpdateUi(sender);
	}

	private void CpuSearchBox_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		if (sender is TextBox textBox)
		{
			if (!textBox.IsKeyboardFocusWithin)
			{
				e.Handled = true;
				textBox.Focus();
			}
			else
			{
				UpdateUi(textBox);
			}
		}
	}

	private void CpuSearchBox_PreviewKeyDown(object sender, KeyEventArgs e)
	{
		if (e.Key == Key.Return)
		{
			GetBottleneckCheckerViewModel()?.RunAction2();
			e.Handled = true;
		}
		else if (e.Key == Key.Escape)
		{
			GetBottleneckCheckerViewModel()?.SetIsCpuSearchOpen2();
			e.Handled = true;
		}
	}

	private void GpuSearchBox_PreviewKeyDown(object sender, KeyEventArgs e)
	{
		if (e.Key == Key.Return)
		{
			GetBottleneckCheckerViewModel()?.RunAction3();
			e.Handled = true;
		}
		else if (e.Key == Key.Escape)
		{
			GetBottleneckCheckerViewModel()?.SetIsGpuSearchOpen2();
			e.Handled = true;
		}
	}

	private void OnMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
	{
		if (TryGetValue(e.OriginalSource, out var nameItem))
		{
			GetBottleneckCheckerViewModel()?.ApplyNameItem(nameItem);
		}
	}

	private void OnMouseLeftButtonUp_2(object sender, MouseButtonEventArgs e)
	{
		if (TryGetValue(e.OriginalSource, out var nameItem))
		{
			GetBottleneckCheckerViewModel()?.ApplyNameItem2(nameItem);
		}
	}

	private static bool TryGetValue(object value, out GeForceHelper.NameItem nameItem)
	{
		nameItem = null;
		DependencyObject dependencyObject = value as DependencyObject;
		GeForceHelper.NameItem nameItem2;
		while (true)
		{
			if (dependencyObject != null)
			{
				if (dependencyObject is FrameworkElement frameworkElement)
				{
					nameItem2 = frameworkElement.DataContext as GeForceHelper.NameItem;
					if (nameItem2 != null)
					{
						break;
					}
				}
				dependencyObject = VisualTreeHelper.GetParent(dependencyObject);
				continue;
			}
			return false;
		}
		nameItem = nameItem2;
		return true;
	}

	private void UpdateUi(object value)
	{
		TextBox textBox = value as TextBox;
		if (textBox == null)
		{
			return;
		}
		textBox.Dispatcher.BeginInvoke((Action)delegate
		{
			if (textBox == CpuSearchBox)
			{
				GetBottleneckCheckerViewModel()?.SetIsCpuSearchOpen();
			}
			else if (textBox == GpuSearchBox)
			{
				GetBottleneckCheckerViewModel()?.SetIsGpuSearchOpen();
			}
		}, DispatcherPriority.Background);
	}

	private static void RunAction(object value)
	{
		if (value is TextBox textBox)
		{
			textBox.SelectAll();
		}
	}

	private void OnPreviewTextInput(object sender, TextCompositionEventArgs e)
	{
		if (!e.Text.All(char.IsDigit))
		{
			e.Handled = true;
		}
	}

	private void OnPasting(object sender, DataObjectPastingEventArgs e)
	{
		if (!e.DataObject.GetDataPresent(typeof(string)))
		{
			e.CancelCommand();
			return;
		}
		string text = (string)e.DataObject.GetData(typeof(string));
		if (string.IsNullOrEmpty(text) || !text.All(char.IsDigit))
		{
			e.CancelCommand();
		}
	}

}
