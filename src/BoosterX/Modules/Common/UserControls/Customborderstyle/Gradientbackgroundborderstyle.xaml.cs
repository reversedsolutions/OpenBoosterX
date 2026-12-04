using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;

namespace BoosterX.Modules.Common.UserControls.Customborderstyle;

public sealed partial class Gradientbackgroundborderstyle : Border
{




	private bool _isEnabled;

	public Gradientbackgroundborderstyle()
	{
		InitializeComponent();
	}

	private void EffectBorder_MouseMove(object sender, MouseEventArgs e)
	{
		Point position = e.GetPosition(EffectBorder);
		double x = position.X;
		double y = position.Y;
		BorderGradient.GradientOrigin = new Point(x, y);
		BorderGradient.Center = new Point(x, y);
	}

}
