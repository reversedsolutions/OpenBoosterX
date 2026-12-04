using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using BoosterX.Core;

namespace BoosterX.Modules.AppFeatures.Modules.Usefulcmds;

public sealed partial class UsefulCmdsPAge : Page
{

	private bool _isEnabled;

	public UsefulCmdsPAge()
	{
		InitializeComponent();
		base.DataContext = new UsefulcmdsViewModel();
	}

	private void BackButton_Click(object sender, RoutedEventArgs e)
	{
		BoosterX.Core.NavigationService.GetInstance().Navigate<AppfeaturesPage>(BoosterX.Core.NavigationService.GetInstance().GetFrame(), flag: false);
	}

}
