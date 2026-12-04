using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;

namespace BoosterX.Modules.AppFeatures.Modules.StoreX.UserControls;

public sealed partial class AppxinstallUc : UserControl
{
	private bool _isEnabled;

	public AppxinstallUc()
	{
		InitializeComponent();
	}

	private void OnClick(object sender, RoutedEventArgs e)
	{
		StoreXWARNViewModel obj = base.DataContext as StoreXWARNViewModel;
		if (obj != null && !obj.IsInstalling)
		{
			(base.DataContext as StoreXWARNViewModel).IsSelected = false;
		}
	}

}
