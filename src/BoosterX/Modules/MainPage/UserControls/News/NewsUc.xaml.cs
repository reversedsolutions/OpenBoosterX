using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using BoosterX.Core;
using BoosterX.Modules.MainPage.Modules.News;
using BoosterX.Modules.MainWindow;

namespace BoosterX.Modules.MainPage.UserControls.News;

public sealed partial class NewsUc : UserControl
{
	public static readonly DependencyProperty DependencyProperty = DependencyProperty.Register("IsFullPage", typeof(bool), typeof(NewsUc), new PropertyMetadata(false));

	private NewsViewModel _newsViewModel;


	private bool _isEnabled;

	public bool IsFullPage
	{
		get
		{
			return (bool)GetValue(DependencyProperty);
		}
		set
		{
			SetValue(DependencyProperty, value);
		}
	}

	public NewsUc()
	{
		InitializeComponent();
		base.Loaded += OnRoutedEvent;
	}

	private void OnRoutedEvent(object sender, RoutedEventArgs e)
	{
		if (_newsViewModel == null)
		{
			base.DataContext = (_newsViewModel = new NewsViewModel());
		}
	}

	private void OnClick(object sender, RoutedEventArgs e)
	{
		BoosterX.Modules.MainWindow.MainWindow mainWindow = NavigationService.GetInstance().UpdateUi2();
		if (mainWindow != null)
		{
			mainWindow.HomeButton.IsChecked = false;
		}
		NavigationService.GetInstance().Navigate<NewsPage>(NavigationService.GetInstance().GetFrame(), flag: false);
	}

}
