using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;

namespace BoosterX.Modules.AppFeatures.Modules.Cs2.UserControls;

public sealed partial class CsgoRunCommandsUc : UserControl
{
	private bool _isEnabled;

	public CsgoRunCommandsUc()
	{
		InitializeComponent();
	}

}
