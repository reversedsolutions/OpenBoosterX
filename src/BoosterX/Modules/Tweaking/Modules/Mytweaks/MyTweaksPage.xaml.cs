using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using BoosterX.Core;
using BoosterX.Modules.Common.Utils.UI;
using BoosterX.Modules.MainPage.Modules.Pro;
using BoosterX.Modules.MainWindow;

namespace BoosterX.Modules.Tweaking.Modules.Mytweaks;

public sealed partial class MyTweaksPage : Page
{









	private bool _isEnabled;

	public MyTweaksPage()
	{
		InitializeComponent();
		RunAction(enabled: false);
		base.Loaded += OnRoutedEvent;
	}

	private async void OnRoutedEvent(object sender, RoutedEventArgs e)
	{
		if (!LicenseStateStore.IsProActive())
		{
			TipCheckBox.IsChecked = true;
			AddFirstTweakButton.Visibility = Visibility.Collapsed;
			return;
		}
		ActivatePRO.Visibility = Visibility.Collapsed;
		await Task.Delay(500);
		if ((base.DataContext as TweaksModel).Tweaks.Count() != 0)
		{
			TipCheckBox.IsChecked = false;
			AddFirstTweakButton.Visibility = Visibility.Collapsed;
		}
		else
		{
			AddFirstTweakButton.Visibility = Visibility.Visible;
			TipCheckBox.IsChecked = true;
		}
	}

	private void RunAction(bool enabled)
	{
		base.DataContext = MyTweaksControllerService.ResolveTweaksModel(enabled);
	}

	private async void CreateButton_Click(object sender, RoutedEventArgs e)
	{
		BoosterX.Core.NavigationService.GetInstance().Navigate<AddTweakPage>(BoosterX.Core.NavigationService.GetInstance().GetFrame3(), flag: false);
		object obj = await BoosterX.Core.NavigationService.GetInstance().UpdateUiAsyncType(typeof(TweakingPage));
		if (obj != null)
		{
			VisualUtils.GoVisibleVisNoWait((obj as TweakingPage).BackMyTweaksButton);
		}
	}

	public void checkallbtn_Click(object sender, RoutedEventArgs e)
	{
		MyTweaksControllerService.RunAction();
	}

	private void revertbtn_Click(object sender, RoutedEventArgs e)
	{
		MyTweaksControllerService.RunAction2();
	}

	private void UpdateButton_Click(object sender, RoutedEventArgs e)
	{
		UpdateButton.IsEnabled = false;
		RunAction(enabled: true);
		UpdateButton.IsEnabled = true;
	}

	private async void OnClick(object sender, RoutedEventArgs e)
	{
		((BoosterX.Modules.MainWindow.MainWindow)Window.GetWindow(this)).HomeButton.IsChecked = true;
		await Task.Delay(10);
		BoosterX.Core.NavigationService.GetInstance().Navigate<ProPage>(BoosterX.Core.NavigationService.GetInstance().GetFrame(), flag: false);
	}

}
