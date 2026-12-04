using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;

namespace BoosterX.Modules.Backup.Views;

public sealed partial class WindowshistoryView : UserControl
{

	private bool _isEnabled;

	public WindowshistoryView()
	{
		InitializeComponent();
	}

	internal void RunAction()
	{
		WindowsRestoreItems.Items.Refresh();
	}

}
