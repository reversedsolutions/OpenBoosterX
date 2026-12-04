using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using BoosterX.Core;
using BoosterX.Modules.MainPage.Modules.Pro;

namespace BoosterX.Modules.Proadvantages;

public sealed partial class ProadvantagesPage : Page
{

	private bool _isEnabled;

	public ProadvantagesPage()
	{
		InitializeComponent();
	}

	private void BackButton_Click(object sender, RoutedEventArgs e)
	{
		BoosterX.Core.NavigationService.GetInstance().RunAction();
	}

	private void OnClick(object sender, RoutedEventArgs e)
	{
		NavigateToProPage();
	}

	private void NavigateToProPage()
	{
		BoosterX.Core.NavigationService.GetInstance().Navigate<ProPage>(BoosterX.Core.NavigationService.GetInstance().GetFrame(), flag: false);
	}

	private void BuyButton_Click(object sender, RoutedEventArgs e)
	{
		try
		{
			Process.Start(new ProcessStartInfo("https://boosterx.org/pro/")
			{
				UseShellExecute = true
			});
		}
		catch
		{
		}
	}

}
