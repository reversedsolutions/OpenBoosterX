using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Effects;

namespace BoosterX.Modules.Common.UserControls.ButtonsUcs;

public sealed partial class CoolButton : UserControl
{
	private readonly object _syncRoot = new object();

	private DateTime _timestamp = DateTime.MinValue;

	private readonly object _syncRoot2 = new object();

	private DateTime _timestamp2 = DateTime.MinValue;




	private bool _isEnabled;

	public CoolButton()
	{
		InitializeComponent();
	}

	private async void Startoptim_MouseMove(object sender, MouseEventArgs e)
	{
		lock (_syncRoot)
		{
			DateTime now = DateTime.Now;
			if ((now - _timestamp).TotalMilliseconds < 16.0)
			{
				return;
			}
			_timestamp = now;
		}
		RadialGradientBrush radialGradientBrush = superborder.BorderBrush as RadialGradientBrush;
		if (radialGradientBrush != null)
		{
			if (radialGradientBrush.IsFrozen)
			{
				radialGradientBrush = radialGradientBrush.CloneCurrentValue();
				superborder.BorderBrush = radialGradientBrush;
			}
			Point position = e.GetPosition(superborder);
			double x = position.X / superborder.ActualWidth;
			double y = position.Y / superborder.ActualHeight;
			radialGradientBrush.GradientOrigin = new Point(x, y);
			radialGradientBrush.Center = new Point(x, y);
		}
		await Task.Delay(1);
	}

	private async void Startoptim_MouseLeave(object sender, MouseEventArgs e)
	{
		lock (_syncRoot2)
		{
			DateTime now = DateTime.Now;
			if ((now - _timestamp2).TotalMilliseconds < 16.0)
			{
				return;
			}
			_timestamp2 = now;
		}
		RadialGradientBrush radialGradientBrush = superborder.BorderBrush as RadialGradientBrush;
		if (radialGradientBrush != null)
		{
			if (radialGradientBrush.IsFrozen)
			{
				radialGradientBrush = radialGradientBrush.CloneCurrentValue();
				superborder.BorderBrush = radialGradientBrush;
			}
			radialGradientBrush.GradientOrigin = new Point(0.5, 0.5);
			radialGradientBrush.Center = new Point(0.5, 0.5);
		}
		await Task.Delay(1);
	}

}
