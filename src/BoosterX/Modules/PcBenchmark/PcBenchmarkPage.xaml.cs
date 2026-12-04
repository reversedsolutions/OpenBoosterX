using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media.Imaging;
using BoosterX.Core;
using BoosterX.Modules.PcBenchmark.Views;

namespace BoosterX.Modules.PcBenchmark;

public sealed partial class PcBenchmarkPage : Page
{
	private readonly BoosterX.Core.PcBenchmarkService _pcBenchmarkService;

	private bool _isEnabled;

	public PcBenchmarkPage()
		: this(GetPcBenchmarkService())
	{
	}

	internal PcBenchmarkPage(BoosterX.Core.PcBenchmarkService pcBenchmarkService)
	{
		_pcBenchmarkService = pcBenchmarkService ?? throw new ArgumentNullException("viewModel");
		base.DataContext = _pcBenchmarkService;
		InitializeComponent();
		RunAction();
		base.Loaded += OnRoutedEvent;
		base.Unloaded += OnRoutedEvent2;
	}

	public static void NavigateToPcBenchmarkPage(string value)
	{
		if (!string.IsNullOrWhiteSpace(value))
		{
			CoreUtility29.RunAction(value);
			BoosterX.Core.NavigationService.GetInstance().Navigate<PcBenchmarkPage>(BoosterX.Core.NavigationService.GetInstance().GetFrame(), flag: true);
		}
	}

	private static BoosterX.Core.PcBenchmarkService GetPcBenchmarkService()
	{
		string text = CoreUtility29.GetText();
		return new BoosterX.Core.PcBenchmarkService(null, (BoosterXOptionKind10 boosterXOption5, CapturePolicyRevisionModel capturePolicyR5P1) => true, RunActionString, null, null, null, null, null, text);
	}

	private void OnClick(object sender, RoutedEventArgs e)
	{
		_pcBenchmarkService.RunAction3();
		Keyboard.ClearFocus();
	}

	private async void OnRoutedEvent(object sender, RoutedEventArgs e)
	{
		_pcBenchmarkService.RunAction8();
		await _pcBenchmarkService.UpdateAsync3();
	}

	private void OnRoutedEvent2(object sender, RoutedEventArgs e)
	{
		_pcBenchmarkService.CancelOperation2();
	}

	private void RunAction()
	{
		bool flag = AppSettings.Stored.GetDoNotShowPcBenchmarkFirstPage().GetValueOrDefault() || _pcBenchmarkService.Validate4();
		IntroGrid.Visibility = (flag ? Visibility.Collapsed : Visibility.Visible);
		BenchmarkGrid.Visibility = ((!flag) ? Visibility.Collapsed : Visibility.Visible);
		IntroBackButton.Visibility = (flag ? Visibility.Collapsed : Visibility.Visible);
		try
		{
			BenchmarkIntroImage.Source = new BitmapImage(new Uri("pack://application:,,,/BoosterX;component/Resources/Assets/Images/PcBenchmark/Input" + LocalizationService.GetString("CurrentLocalization") + ".png"));
		}
		catch
		{
			BenchmarkIntroImage.Source = new BitmapImage(new Uri("pack://application:,,,/BoosterX;component/Resources/Assets/Images/PcBenchmark/Inputen-US.png"));
		}
	}

	private void OnClick_2(object sender, RoutedEventArgs e)
	{
		AppSettings.Stored.SetDoNotShowPcBenchmarkFirstPage(DoNotShowIntroCheckBox.IsChecked.GetValueOrDefault());
		IntroGrid.Visibility = Visibility.Collapsed;
		BenchmarkGrid.Visibility = Visibility.Visible;
		IntroBackButton.Visibility = (DoNotShowIntroCheckBox.IsChecked.GetValueOrDefault() ? Visibility.Collapsed : Visibility.Visible);
	}

	private void IntroBackButton_Click(object sender, RoutedEventArgs e)
	{
		if (!AppSettings.Stored.GetDoNotShowPcBenchmarkFirstPage().GetValueOrDefault())
		{
			BenchmarkGrid.Visibility = Visibility.Collapsed;
			MethodologyGrid.Visibility = Visibility.Collapsed;
			IntroGrid.Visibility = Visibility.Visible;
		}
	}

	private void OnClick_3(object sender, RoutedEventArgs e)
	{
		IntroGrid.Visibility = Visibility.Collapsed;
		MethodologyGrid.Visibility = Visibility.Visible;
	}

	private void OnClick_4(object sender, RoutedEventArgs e)
	{
		MethodologyGrid.Visibility = Visibility.Collapsed;
		IntroGrid.Visibility = Visibility.Visible;
	}

	private static void RunActionString(string value)
	{
		Clipboard.SetText(value ?? string.Empty);
	}

}
