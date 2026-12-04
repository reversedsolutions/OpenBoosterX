using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using BoosterX.Core;
using BoosterX.Modules.Common.Utils.UI;

namespace BoosterX.Modules.AppFeatures.Modules.Steam;

public sealed partial class SteamOptimizationPage : Page
{


	private bool _isEnabled;

	public SteamOptimizationPage()
	{
		InitializeComponent();
		base.DataContext = new SteamoptimizationViewModel();
	}

	private void OnClick(object sender, RoutedEventArgs e)
	{
		BoosterX.Core.NavigationService.GetInstance().Navigate<AppfeaturesPage>(BoosterX.Core.NavigationService.GetInstance().GetFrame(), flag: false);
	}

	private void OnChecked(object sender, RoutedEventArgs e)
	{
		if (base.IsLoaded)
		{
			ApplyUIElementAsync(LauncherContent, SettingsContent).ApplyTask(flag: false);
		}
	}

	private void OnChecked_2(object sender, RoutedEventArgs e)
	{
		if (base.IsLoaded)
		{
			ApplyUIElementAsync(SettingsContent, LauncherContent).ApplyTask(flag: false);
		}
	}

	private static async Task ApplyUIElementAsync(UIElement element, UIElement element2)
	{
		if (element2.Visibility != 0)
		{
			await VisualUtils.GoDarkCollapsed(element);
			await VisualUtils.GoVisibleVis(element2, 100);
		}
	}

}
