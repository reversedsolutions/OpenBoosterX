using System;
using System.CodeDom.Compiler;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Threading;
using BoosterX.Core;

namespace BoosterX.Modules.Tweaking.Modules.Nvidia;

public sealed partial class NvidiaPage : Page
{
	private readonly DispatcherTimer _timer;

	private string _text = string.Empty;

	public NVIDIAPageVMService NVIDIAPageVMService;











	private bool _isEnabled;

	public NvidiaPage()
	{
		_timer = new DispatcherTimer
		{
			Interval = TimeSpan.FromMilliseconds(500.0)
		};
		_timer.Tick += OnTick;
		InitializeComponent();
		base.Loaded += OnRoutedEvent;
	}

	private void OnRoutedEvent(object sender, RoutedEventArgs e)
	{
		if (NVIDIAPageVMService == null)
		{
			RunAction();
		}
	}

	private void RunAction()
	{
		base.DataContext = (NVIDIAPageVMService = NVIDIAPageVMServiceHandler.UpdateUi(enabled: false));
	}

	private async void RefreshButton_Click(object sender, RoutedEventArgs e)
	{
		RunAction2();
		if (NVIDIAPageVMService == null)
		{
			return;
		}
		try
		{
			await NVIDIAPageVMService.RefreshAsync();
		}
		finally
		{
			RunAction2();
		}
	}

	private void RunAction2()
	{
		_timer.Stop();
		_text = string.Empty;
		lll.Text = LocalizationService.GetString("SearchGameForSetup");
		GamesCombo.IsDropDownOpen = false;
		GamesCombo.ItemsSource = NVIDIAPageVMService?.Profiles;
	}

	private void lll_GotFocus(object sender, RoutedEventArgs e)
	{
		lll.Text = string.Empty;
	}

	private void lll_LostFocus(object sender, RoutedEventArgs e)
	{
		if (lll.Text == string.Empty)
		{
			lll.Text = Application.Current.FindResource("SearchGameForSetup") as string;
		}
	}

	private void lll_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
	{
		if (sender is TextBox textBox)
		{
			textBox.SelectAll();
		}
	}

	private void lll_TextChanged(object sender, TextChangedEventArgs e)
	{
		_timer.Stop();
		if (NVIDIAPageVMService != null && !(lll.Text == LocalizationService.GetString("SearchGameForSetup")) && !(lll.Text == string.Empty) && lll.Text.Length >= 3)
		{
			_text = lll.Text;
			_timer.Start();
		}
	}

	private void OnTick(object sender, EventArgs e)
	{
		_timer.Stop();
		RunActionString(_text);
	}

	private void RunActionString(string value)
	{
		string text2 = value.ToLowerInvariant();
		if (!GamesCombo.IsDropDownOpen)
		{
			GamesCombo.IsDropDownOpen = true;
		}
		GamesCombo.ItemsSource = ((!string.IsNullOrEmpty(value)) ? new ObservableCollection<VersionModel>(NVIDIAPageVMService.Profiles.Where((VersionModel versionModel2) => versionModel2.ProfileName.Validate(value) || versionModel2.ProfileName.FormatWithSpacesString(text2) || versionModel2 == NVIDIAPageVMService.BaseProfile)) : NVIDIAPageVMService.Profiles);
	}

	private void GamesCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
	}

}
