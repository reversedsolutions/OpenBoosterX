using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Markup;
using System.Windows.Media.Effects;
using BoosterX.UI.Controls;
using Microsoft.Expression.Shapes;

namespace BoosterX.Modules.Common.UserControls.CustomProgressBar;

public sealed partial class CircleUc : ArcThickUserControl
{



	private bool _isEnabled;

	public CircleUc()
	{
		InitializeComponent();
	}

}
