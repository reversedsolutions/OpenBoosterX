using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;

namespace BoosterX.Modules.Backup.UserControls;

public sealed partial class CloudbackupsUc : UserControl
{
	private bool _isEnabled;

	public CloudbackupsUc()
	{
		InitializeComponent();
	}

}
