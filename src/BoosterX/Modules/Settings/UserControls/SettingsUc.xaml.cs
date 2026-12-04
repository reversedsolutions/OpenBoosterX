using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;

namespace BoosterX.Modules.Settings.UserControls;

public sealed partial class SettingsUc : UserControl
{


	private bool _isEnabled;

	public SettingsUc()
	{
		InitializeComponent();
	}

}
