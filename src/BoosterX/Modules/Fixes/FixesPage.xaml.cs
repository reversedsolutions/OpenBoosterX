using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using BoosterX.Core;

namespace BoosterX.Modules.Fixes;

public sealed partial class FixesPage : Page
{


	private bool _isEnabled;

	public FixesPage()
	{
		InitializeComponent();
		base.Loaded += OnRoutedEvent;
		base.Unloaded += OnRoutedEvent2;
	}

	private void lll_GotFocus(object sender, RoutedEventArgs e)
	{
		lll.Text = string.Empty;
	}

	private void lll_LostFocus(object sender, RoutedEventArgs e)
	{
		if (lll.Text == string.Empty)
		{
			lll.Text = Application.Current.FindResource("Search") as string;
		}
	}

	private void lll_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
	{
		if (sender is TextBox textBox)
		{
			textBox.SelectAll();
		}
	}

	private void UpdateUi()
	{
		base.Dispatcher.BeginInvoke(new Action(RunAction2));
	}

	private async void RunAction()
	{
		try
		{
			if (base.DataContext is FixesViewModel fixesViewModel)
			{
				await fixesViewModel.RunSynchronizedAsync2();
			}
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[Fixes] Remote list refresh failed.", exception);
		}
	}

	private void OnRoutedEvent(object sender, RoutedEventArgs e)
	{
		if (!(base.DataContext is FixesViewModel))
		{
			base.DataContext = new FixesViewModel();
		}
		else
		{
			RunAction();
		}
		ClientConfigManifestService.GetInstance().Subscribe(UpdateUi);
	}

	private void OnRoutedEvent2(object sender, RoutedEventArgs e)
	{
		ClientConfigManifestService.GetInstance().Unsubscribe(UpdateUi);
	}

	private void RunAction2()
	{
		if (base.IsLoaded)
		{
			RunAction();
		}
	}
}
