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
using BoosterX.Core;

namespace BoosterX.Modules.AppFeatures.UserControls;

public sealed partial class BigNiceButton : UserControl
{
	private readonly object _syncRoot = new object();

	private DateTime _timestamp = DateTime.MinValue;




	private bool _isEnabled;

	public BigNiceButton()
	{
		InitializeComponent();
	}

	private async void OnMouseMove(object sender, MouseEventArgs e)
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
		Point position = e.GetPosition(MainButton);
		double x = position.X;
		double y = position.Y;
		double x2 = x / BackgroundBorder.Width;
		double y2 = y / BackgroundBorder.Height;
		Gradient.GradientOrigin = new Point(x2, y2);
		Gradient.Center = new Point(x2, y2);
		await Task.Delay(1);
	}

	private void OnIsEnabledChanged(object sender, DependencyPropertyChangedEventArgs e)
	{
		IsPolicyEnabledModel isPolicyEnabledModel = base.DataContext as IsPolicyEnabledModel;
		if (base.IsEnabled)
		{
			isPolicyEnabledModel.RunAction2();
		}
		else
		{
			isPolicyEnabledModel.SetBackground();
		}
	}

}
