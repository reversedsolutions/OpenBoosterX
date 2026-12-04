using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;

namespace BoosterX.Modules.Settings;

public sealed partial class SettingsPage : Page
{

	private bool _isEnabled;

	public SettingsPage()
	{
		InitializeComponent();
		base.DataContext = new SettingsViewModel();
	}

}
