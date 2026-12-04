using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;

namespace BoosterX.Modules.Tweaking.Modules.Debloat.UserControls;

public sealed partial class AppxdebloatitemUc : UserControl
{
	private bool _isEnabled;

	public AppxdebloatitemUc()
	{
		InitializeComponent();
	}

}
