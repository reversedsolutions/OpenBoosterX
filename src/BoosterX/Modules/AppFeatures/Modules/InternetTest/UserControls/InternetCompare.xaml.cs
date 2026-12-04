using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;

namespace BoosterX.Modules.AppFeatures.Modules.InternetTest.UserControls;

public sealed partial class InternetCompare : UserControl
{
	private bool _isEnabled;

	public InternetCompare()
	{
		InitializeComponent();
	}

}
