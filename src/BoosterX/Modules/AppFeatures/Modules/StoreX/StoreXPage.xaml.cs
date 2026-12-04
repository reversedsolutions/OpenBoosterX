using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using BoosterX.Core;
using BoosterX.Modules.MainWindow;
using BoosterX.Modules.Tweaking;

namespace BoosterX.Modules.AppFeatures.Modules.StoreX;

public sealed partial class StoreXPage : Page
{
	private static readonly Lazy<StoreXWARNService2> _lazy = new Lazy<StoreXWARNService2>(() => new StoreXWARNService2());

	private readonly StoreXWARNService2 _storeXWARNService2;




	private bool _isEnabled;

	public StoreXPage()
	{
		InitializeComponent();
		base.DataContext = (_storeXWARNService2 = _lazy.Value);
		base.Loaded += OnRoutedEvent2;
		base.Unloaded += OnRoutedEvent3;
	}

	internal static bool Validate()
	{
		if (_lazy.IsValueCreated)
		{
			return _lazy.Value.IsInstallationInProgress;
		}
		return false;
	}

	private void lll_GotFocus(object sender, RoutedEventArgs e)
	{
		if (lll.Text == LocalizationService.GetString("SearchAllStore"))
		{
			lll.Text = string.Empty;
		}
	}

	private void lll_LostFocus(object sender, RoutedEventArgs e)
	{
		if (lll.Text == string.Empty)
		{
			lll.Text = LocalizationService.GetString("SearchAllStore");
		}
	}

	private void lll_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
	{
		if (sender is TextBox textBox)
		{
			textBox.SelectAll();
		}
	}

	private void lll_KeyUp(object sender, KeyEventArgs e)
	{
		if (e.Key == Key.Return)
		{
			_storeXWARNService2.SearchCommand.Execute(null);
		}
	}

	private async void OnRoutedEvent(object sender, RoutedEventArgs e)
	{
		((BoosterX.Modules.MainWindow.MainWindow)Window.GetWindow(BoosterX.Core.NavigationService.GetInstance().GetList().First((Page page7) => page7.GetType() == typeof(StoreXPage)))).TweakingButton.IsChecked = true;
		await Task.Delay(300);
		(BoosterX.Core.NavigationService.GetInstance().GetList().First((Page page8) => page8.GetType() == typeof(TweakingPage)) as TweakingPage).AppsButton.IsChecked = true;
	}

	private async void OnRoutedEvent2(object sender, RoutedEventArgs e)
	{
		await _storeXWARNService2.UpdateAsync3();
	}

	private void OnRoutedEvent3(object sender, RoutedEventArgs e)
	{
		_storeXWARNService2.CancelOperation2();
	}
}
