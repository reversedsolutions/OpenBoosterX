using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;

namespace BoosterX.Modules.AppFeatures.Modules.HardwareMonitor;

public sealed partial class HardwareMonitorWindow : Window
{
	private static HardwareMonitorWindow _hardwareMonitorWindow;




	private bool _isEnabled;

	public HardwareMonitorWindow()
	{
		_hardwareMonitorWindow?.Close();
		InitializeComponent();
		_hardwareMonitorWindow = this;
		PageHost.Content = new HardwareMonitorPage(enabled: true);
	}

	internal static void RunAction()
	{
		_hardwareMonitorWindow?.Close();
	}

	private void OnMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		if (e.ClickCount == 2)
		{
			RunAction2();
		}
		else if (e.LeftButton == MouseButtonState.Pressed)
		{
			DragMove();
		}
	}

	private void OnClick(object sender, RoutedEventArgs e)
	{
		base.WindowState = WindowState.Minimized;
	}

	private void OnClick_2(object sender, RoutedEventArgs e)
	{
		RunAction2();
	}

	private void OnClick_3(object sender, RoutedEventArgs e)
	{
		Close();
	}

	private void RunAction2()
	{
		base.WindowState = ((base.WindowState != WindowState.Maximized) ? WindowState.Maximized : WindowState.Normal);
	}

	private void OnSizeChanged(object sender, SizeChangedEventArgs e)
	{
		bool flag = base.WindowState == WindowState.Maximized;
		WindowClip.Rect = new Rect(0.0, 0.0, base.ActualWidth, base.ActualHeight);
		WindowClip.RadiusX = ((!flag) ? 20 : 0);
		WindowClip.RadiusY = ((!flag) ? 20 : 0);
		MainWindowBorder.CornerRadius = (flag ? new CornerRadius(0.0) : new CornerRadius(19.0));
	}

	protected override void OnClosed(EventArgs e)
	{
		if (_hardwareMonitorWindow == this)
		{
			_hardwareMonitorWindow = null;
		}
		base.OnClosed(e);
	}

}
