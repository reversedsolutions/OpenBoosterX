using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using BoosterX.Core;
using BoosterX.Modules.Tweaking;

namespace BoosterX.Modules.Backup.Views;

public sealed partial class BackupchoosePage : Page
{

	private bool _isEnabled;

	public BackupchoosePage()
	{
		InitializeComponent();
		base.Loaded += OnRoutedEvent;
	}

	private void OnRoutedEvent(object sender, RoutedEventArgs e)
	{
		if (CoreItem42.IsEnabled2)
		{
			CoreItem42.IsEnabled2 = false;
		}
		base.DataContext = new BackupchooseViewModel();
	}

	private void BackButton_Click(object sender, RoutedEventArgs e)
	{
		RunAction();
		CoreItem20.Cache.Clear();
		Application.Current.Dispatcher.Invoke(delegate
		{
			(BoosterX.Core.NavigationService.GetInstance().GetList().FirstOrDefault((Page page6) => page6.GetType() == typeof(BackUpPage))?.DataContext as HistoryService2).RunAction2();
			BoosterX.Core.NavigationService.GetInstance().Navigate<BackUpPage>(BoosterX.Core.NavigationService.GetInstance().GetFrame(), flag: false);
		});
	}

	private async void RunAction()
	{
		await TweakingStateViewModel2.UpdateAsync(enabled: false);
	}

}
