using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using BoosterX.Core;

namespace BoosterX.Modules.AppFeatures.Modules.EventX;

public sealed partial class EventXPage : Page
{
	private readonly EventXViewModel _eventXViewModel;

	private bool _isEnabled;

	public EventXPage()
	{
		InitializeComponent();
		base.DataContext = (_eventXViewModel = new EventXViewModel());
		base.Loaded += OnRoutedEvent;
	}

	private async void OnRoutedEvent(object sender, RoutedEventArgs e)
	{
		await _eventXViewModel.UpdateAsync3();
	}

	private void OnClick(object sender, RoutedEventArgs e)
	{
		BoosterX.Core.NavigationService.GetInstance().Navigate<AppfeaturesPage>(BoosterX.Core.NavigationService.GetInstance().GetFrame(), flag: false);
	}

}
