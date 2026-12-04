using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using BoosterX.Core;
using BoosterX.Modules.Tweaking;

namespace BoosterX.Modules.MainPage.Modules.BeginOptimization.Questionare;

public sealed partial class QuestionPage : Page
{









	private bool _isEnabled;

	public QuestionPage()
	{
		InitializeComponent();
		base.Loaded += OnRoutedEvent;
	}

	private void OnRoutedEvent(object sender, RoutedEventArgs e)
	{
		base.DataContext = new QuestionViewModel(this);
	}

	private void BackButton_Click(object sender, RoutedEventArgs e)
	{
		Application.Current.Dispatcher.Invoke(delegate
		{
			TweakingStateViewModel2.IsEnabled = false;
			BoosterX.Core.NavigationService.GetInstance().Navigate<BeginOptimization>(BoosterX.Core.NavigationService.GetInstance().GetFrame(), flag: false);
		});
	}

}
