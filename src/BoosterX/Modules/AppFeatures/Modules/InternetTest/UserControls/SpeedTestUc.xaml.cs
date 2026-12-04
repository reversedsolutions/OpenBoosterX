using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using BoosterX.Modules.Common.Utils.UI;
using Microsoft.Expression.Shapes;

namespace BoosterX.Modules.AppFeatures.Modules.InternetTest.UserControls;

public sealed partial class SpeedTestUc : UserControl
{

	private bool _isEnabled;

	public SpeedTestUc()
	{
		InitializeComponent();
	}

	public void AnimateLayout(TimeSpan timeout, double amount)
	{
		VisualUtils.ChangeValueAnim(progressPath, timeout, Arc.EndAngleProperty, amount);
	}

}
