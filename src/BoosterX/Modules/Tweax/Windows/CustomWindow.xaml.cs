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
using System.Windows.Shapes;
using BoosterX.Core;
using BoosterX.Modules.Common.Utils.UI;

namespace BoosterX.Modules.Tweax.Windows;

public sealed partial class CustomWindow : Window
{
	private bool _isEnabled;

	private bool _isEnabled2;












	private bool _isEnabled3;

	public CustomWindow()
	{
		InitializeComponent();
		NavigationService.GetInstance().Navigate<TweaxPage>(MainFrame, flag: false);
	}

	private void OnMouseDown(object sender, MouseButtonEventArgs e)
	{
		if (e.LeftButton == MouseButtonState.Pressed)
		{
			DragMove();
		}
	}

	private async void ExitButton_Click(object sender, RoutedEventArgs e)
	{
		if (MainFrame.Content.GetType() == typeof(TweaxPage) && NavigationService.GetInstance().GetList().Any((Page page5) => page5.GetType() == typeof(TweaxPage)))
		{
			((TweaxPage)NavigationService.GetInstance().GetList().First((Page page6) => page6.GetType() == typeof(TweaxPage))).IsEnabled = false;
		}
		await VisualUtils.GoDark(this);
		Close();
	}

	private void MinimizeButton_Click(object sender, RoutedEventArgs e)
	{
		base.WindowState = WindowState.Minimized;
	}

	private void OnSizeChanged(object sender, SizeChangedEventArgs e)
	{
		RectangeForCorner.Rect = new Rect(0.0, 0.0, base.ActualWidth, base.ActualHeight);
	}

	private void MaximizeDefaultButton_Click(object sender, RoutedEventArgs e)
	{
		if (_isEnabled)
		{
			MainWindowBorder.CornerRadius = new CornerRadius(20.0);
			RectangeForCorner.RadiusX = 20.0;
			RectangeForCorner.RadiusY = 20.0;
			base.WindowState = WindowState.Normal;
			base.Width = 1050.0;
			base.Height = 750.0;
			_isEnabled = false;
		}
		else
		{
			MainWindowBorder.CornerRadius = new CornerRadius(0.0);
			RectangeForCorner.RadiusX = 0.0;
			RectangeForCorner.RadiusY = 0.0;
			base.WindowState = WindowState.Maximized;
			_isEnabled = true;
		}
	}

	private void OnEvent(object sender, MouseButtonEventArgs e)
	{
		if (sender is Rectangle rectangle)
		{
			_isEnabled2 = true;
			rectangle.CaptureMouse();
		}
	}

	private void OnEvent_2(object sender, MouseButtonEventArgs e)
	{
		if (sender is Rectangle rectangle)
		{
			_isEnabled2 = false;
			rectangle.ReleaseMouseCapture();
		}
	}

	private void OnEvent_3(object sender, MouseEventArgs e)
	{
		if (_isEnabled2 & ((base.Width >= 900.0) & (base.Height >= 700.0)) & !_isEnabled)
		{
			Rectangle rectangle = sender as Rectangle;
			Window window = rectangle.Tag as Window;
			if (rectangle != null)
			{
				double num = e.GetPosition(window).X;
				double num2 = e.GetPosition(window).Y;
				rectangle.CaptureMouse();
				if (rectangle.Name.ToLower().Contains("right"))
				{
					num += 5.0;
					if (num > 0.0)
					{
						window.Width = num;
					}
				}
				if (rectangle.Name.ToLower().Contains("left"))
				{
					num -= 5.0;
					window.Left += num;
					num = window.Width - num;
					if (num > 0.0)
					{
						window.Width = num;
					}
				}
				if (rectangle.Name.ToLower().Contains("bottom"))
				{
					num2 += 5.0;
					if (num2 > 0.0)
					{
						window.Height = num2;
					}
				}
				if (rectangle.Name.ToLower().Contains("top"))
				{
					num2 -= 5.0;
					window.Top += num2;
					num2 = window.Height - num2;
					if (num2 > 0.0)
					{
						window.Height = num2;
					}
				}
			}
		}
		if (base.Width < 900.0)
		{
			base.Width = 900.0;
		}
		if (base.Height < 700.0)
		{
			base.Height = 700.0;
		}
	}

}
