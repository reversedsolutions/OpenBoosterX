using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;

namespace BoosterX.Modules.AppFeatures.Modules.GameReadyX.Modules.MonitorChecker.MonitorCheckerUcs;

public sealed partial class MonitorUc : UserControl
{
	private bool _isEnabled;

	public MonitorUc()
	{
		InitializeComponent();
	}

}
