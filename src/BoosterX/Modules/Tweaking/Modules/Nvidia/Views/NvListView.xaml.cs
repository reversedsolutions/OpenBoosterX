using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;

namespace BoosterX.Modules.Tweaking.Modules.Nvidia.Views;

public sealed partial class NvListView : ListView
{
	private bool _isEnabled;

	public NvListView()
	{
		InitializeComponent();
	}

}
