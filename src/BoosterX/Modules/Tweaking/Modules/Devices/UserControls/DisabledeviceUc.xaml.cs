using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;

namespace BoosterX.Modules.Tweaking.Modules.Devices.UserControls;

public sealed partial class DisabledeviceUc : UserControl
{


	private bool _isEnabled;

	public DisabledeviceUc()
	{
		InitializeComponent();
	}

}
