using System;
using System.CodeDom.Compiler;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using System.Timers;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Animation;
using BoosterX.Core;
using BoosterX.Internal.Json;
using BoosterX.Modules.Common.Utils.UI;
using BoosterX.Modules.MainPage.Modules.About;
using BoosterX.Modules.MainPage.Modules.Pro;
using BoosterX.Modules.MainPage.UserControls;
using BoosterX.Modules.MainPage.UserControls.News;
using BoosterX.Modules.MainPage.UserControls.Suggestedfixes;
using BoosterX.Modules.MainPage.UserControls.Todo;
using BoosterX.Modules.MainWindow;
using BoosterX.Modules.Tweaking;
using Material.Icons.WPF;

namespace BoosterX.Modules.MainPage;

public sealed partial class MainPage : Page
{
	private LocalizationManager _localizationManager;

	private readonly MainViewModel _mainViewModel;

	private bool _isEnabled = true;

	private SuccessModel _successModel;

	private Timer _timer;

	private double _amount;

	private bool _isEnabled2;

	private Storyboard _storyboard = new Storyboard();



























	private bool _isEnabled3;

	public MainPage()
	{
		InitializeComponent();
		RunAction2();
		_mainViewModel = new MainViewModel();
		base.DataContext = _mainViewModel;
		BoosterX.Core.NavigationService.GetInstance().SetMainPage(this);
		base.Loaded += OnRoutedEvent;
		base.Unloaded += OnRoutedEvent2;
		StartedOptimizationModel.Subscribe(UpdateUi);
		SuggestedFixesHelper.Subscribe(UpdateUi2);
		_storyboard.Completed += AdjustLastColumn;
		SuggestedFixesHelper.RunAction();
		RunAction();
		BoosterX.Core.LicenseManager.LicenseChecked += UpdateStatusTextSuccessModel;
		BoosterX.Core.LicenseManager.LicenseCheckStarted += UpdateStatusText;
	}

	private async Task UpdateAsync()
	{
		UpdateStatusText2();
		await UpdateAsync3();
	}

	private void RunAction()
	{
		UpdateAsync().ApplyTask(flag: false);
	}

	private void RunAction2()
	{
		_localizationManager = LocalizationManager.GetInstance();
		_localizationManager.Subscribe(ResetState);
		ObservableCollection<LanguageCatalog.CodeItem> supportedLanguages = LanguageCatalog.GetSupportedLanguages();
		LanguageComboBoxNotVisible.ItemsSource = supportedLanguages;
		LanguageComboBoxVisible.ItemsSource = supportedLanguages;
		LanguageCatalog.CodeItem codeItem18 = supportedLanguages.FirstOrDefault((LanguageCatalog.CodeItem codeItem17) => codeItem17.Code == AppSettings.Stored.GetLanguage());
		if (codeItem18 != null)
		{
			LanguageComboBoxNotVisible.SelectedItem = codeItem18;
			LanguageComboBoxVisible.SelectedItem = codeItem18;
		}
	}

	private void LanguageComboBoxNotVisible_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		if (LanguageComboBoxNotVisible.SelectedItem is LanguageCatalog.CodeItem codeItem)
		{
			_localizationManager.RunAction2(codeItem.Code);
		}
	}

	private void ResetState(CultureInfo formatProvider)
	{
		try
		{
			LanguageCatalog.CodeItem codeItem19 = LanguageCatalog.GetSupportedLanguages().FirstOrDefault((LanguageCatalog.CodeItem codeItem18) => codeItem18.Code == AppSettings.Stored.GetLanguage());
			if (codeItem19 != null)
			{
				LanguageComboBoxNotVisible.SelectedItem = codeItem19;
				LanguageComboBoxVisible.SelectedItem = codeItem19;
			}
			if (_isEnabled)
			{
				_isEnabled = false;
				return;
			}
			OnRoutedEvent(null, null);
			_mainViewModel.RunAction3();
			BoosterX.Core.NavigationService.GetInstance().GetList().Clear();
			TweaksResourceLoader.CleanupResources2();
		}
		catch (Exception exception)
		{
			AppLogger.Error("[MainPage] LocalizationService_LocalizationChangedEvent failed during language change", exception);
		}
	}

	private void OnRoutedEvent(object sender, RoutedEventArgs e)
	{
		RunAction3();
		UpdateAsync2().ApplyTask(flag: false);
		if (!BoosterX.Core.LicenseManager.IsEnabled)
		{
			UpdateStatusText();
		}
		else
		{
			UpdateStatusTextSuccessModel(null);
		}
	}

	private async Task UpdateAsync2()
	{
		if (!_isEnabled2)
		{
			await Task.Delay(1000);
			_isEnabled2 = true;
		}
	}

	private void UpdateUi(object sender, EventArgs e)
	{
		base.Dispatcher.Invoke(RunAction3);
	}

	private void UpdateUi2(object sender, EventArgs e)
	{
		base.Dispatcher.Invoke(RunAction3);
	}

	private void RunAction3()
	{
		bool flag = StartedOptimizationModel.Validate4();
		bool flag2 = !flag && SuggestedFixesHelper.Validate4();
		TodoUC.Visibility = ((!flag) ? Visibility.Collapsed : Visibility.Visible);
		SuggestedFixesUC.Visibility = ((!flag2) ? Visibility.Collapsed : Visibility.Visible);
		CompactNewsUC.Visibility = ((!(flag || flag2)) ? Visibility.Collapsed : Visibility.Visible);
		NewsUC.Visibility = ((flag || flag2) ? Visibility.Collapsed : Visibility.Visible);
		TipsUC.Visibility = ((flag || flag2) ? Visibility.Collapsed : Visibility.Visible);
	}

	private async Task UpdateAsync3()
	{
		if (!BackEndService.IsEnabled2)
		{
			BackEndService.IsEnabled2 = true;
			UsersAmountTextBlock.BeginAnimation(UIElement.OpacityProperty, null);
			UsersCheckingText.BeginAnimation(UIElement.OpacityProperty, null);
			UsersAmountTextBlock.Visibility = Visibility.Collapsed;
			UsersCheckingText.Opacity = 1.0;
			UsersCheckingText.Visibility = Visibility.Visible;
			_mainViewModel.RunAction2();
			_successModel = await BoosterXApiClient.SendHttpRequestAsync("UsersAndVer", null);
			await DeserializeJsonAsync();
		}
	}

	private async Task DeserializeJsonAsync()
	{
		if (_successModel == null)
		{
			_mainViewModel.RunActionString(LocalizationService.GetString("noconnection"));
			RunActionString(LocalizationService.GetString("noconnection"));
			return;
		}
		if (!_successModel.Success)
		{
			_mainViewModel.RunActionString(_successModel.Message);
			RunActionString(_successModel.Message);
			return;
		}
		UsersModel usersModel;
		try
		{
			usersModel = JsonConvert.DeserializeObject<UsersModel>(_successModel.Message);
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[MainPage] The UsersAndVer response is invalid.", exception);
			_mainViewModel.RunActionString(LocalizationService.GetString("ServerError"));
			RunActionString(LocalizationService.GetString("ServerError"));
			return;
		}
		if (usersModel == null)
		{
			_mainViewModel.RunActionString(LocalizationService.GetString("ServerError"));
			RunActionString(LocalizationService.GetString("ServerError"));
			return;
		}
		if (!string.IsNullOrWhiteSpace(usersModel.Users))
		{
			AppSettings.Stored.SetLastUsersCount(usersModel.Users.FormatWithSpaces());
		}
		RunAction4(AppSettings.Stored.GetLastUsersCount(), VisualUtils.mainColor, 20.0, flag3: true);
		await _mainViewModel.ApplyUsersModelAsync(usersModel, flag: true);
	}

	private void RunActionString(string value)
	{
		bool flag = !AppSettings.Stored.GetLastUsersCount().IsNullOrEmptyOrLiteralNull();
		RunAction4(flag ? AppSettings.Stored.GetLastUsersCount() : value, VisualUtils.redColor, flag ? 20 : 13, flag);
	}

	private void RunAction4(string value, SolidColorBrush brush, double amount2, bool flag3)
	{
		UsersAmountTextBlock.BeginAnimation(UIElement.OpacityProperty, null);
		UsersCheckingText.BeginAnimation(UIElement.OpacityProperty, null);
		UsersAmountTextBlock.Text = value;
		UsersAmountTextBlock.Foreground = brush;
		UsersAmountTextBlock.FontSize = amount2;
		UsersAmountTextBlock.Opacity = 1.0;
		UsersAmountTextBlock.Visibility = Visibility.Visible;
		UsersCheckingText.Visibility = Visibility.Collapsed;
		UsersTextTextBlock.Visibility = ((!flag3) ? Visibility.Collapsed : Visibility.Visible);
	}

	private void UpdateStatusText()
	{
		bool isEnabled = false;
		base.Dispatcher.Invoke(delegate
		{
			if (ProTextBlock.Text == LocalizationService.GetString("Checkingtext"))
			{
				isEnabled = true;
			}
		});
		if (!isEnabled)
		{
			VisualUtils.MakeCollapsed(InfinityImage);
			VisualUtils.MakeCollapsed(TimeImage);
			VisualUtils.GoDarkNoWait(InfinityImage);
			VisualUtils.GoDarkNoWait(TimeImage);
			VisualUtils.TextChange(ProTextBlock, LocalizationService.GetString("Checkingtext"), VisualUtils.mainColor);
		}
	}

	private void UpdateStatusTextSuccessModel(SuccessModel successModel)
	{
		if (!LicenseStateStore.IsProActive())
		{
			VisualUtils.TextChange(ProTextBlock, LocalizationService.GetString("notactivated"), Brushes.White);
			VisualUtils.TextChange(ProPageButtonTB, LocalizationService.GetString("activate"));
			return;
		}
		UpdateStatusText2();
		VisualUtils.TextChange(ProPageButtonTB, LocalizationService.GetString("propage"));
		long num = (long)BoosterX.Core.LicenseManager.RemainingTime.TotalSeconds;
		if (num < 60)
		{
			VisualUtils.MakeVisible(TimeImage);
			VisualUtils.GoVisibleNoWait(TimeImage);
			VisualUtils.TextChange(ProTextBlock, LocalizationService.GetString("almostdeact"), VisualUtils.redColor);
			return;
		}
		if (num / 60 < 60)
		{
			VisualUtils.MakeVisible(TimeImage);
			VisualUtils.GoVisibleNoWait(TimeImage);
			VisualUtils.TextChange(ProTextBlock, LocalizationService.GetString("lessthathour"), Brushes.White);
			return;
		}
		long num2 = num / 3600;
		if (num2 < 24)
		{
			VisualUtils.MakeVisible(TimeImage);
			VisualUtils.GoVisibleNoWait(TimeImage);
			VisualUtils.TextChange(ProTextBlock, string.Format("{0} {1} {2}", LocalizationService.GetString("timeleft"), num2, LocalizationService.GetString("hours")), Brushes.White);
			return;
		}
		long num3 = num / 86400;
		if (num3 < 400)
		{
			VisualUtils.MakeVisible(TimeImage);
			VisualUtils.GoVisibleNoWait(TimeImage);
			VisualUtils.TextChange(ProTextBlock, string.Format("{0} {1} {2}", LocalizationService.GetString("timeleft"), num3, LocalizationService.GetString("days")), Brushes.White);
		}
		else
		{
			VisualUtils.MakeVisible(InfinityImage);
			VisualUtils.GoVisibleNoWait(InfinityImage);
			VisualUtils.TextChange(ProTextBlock, LocalizationService.GetString("lifetime"), Brushes.White);
		}
	}

	private void OnSizeChanged(object sender, SizeChangedEventArgs e)
	{
		if (_timer == null)
		{
			_timer = new Timer(100.0)
			{
				AutoReset = false
			};
			_timer.Elapsed += OnElapsed;
		}
		_amount = base.ActualWidth;
		_timer.Stop();
		_timer.Start();
	}

	private async void AdjustLastColumn(object sender, EventArgs e)
	{
		try
		{
			await Task.Delay(100);
			if (LastColumn.ActualWidth > 30.0)
			{
				TimeSpan timeSpan = ((!_isEnabled2 || AppSettings.Stored.GetSlowPCMode().GetValueOrDefault()) ? TimeSpan.Zero : TimeSpan.FromSeconds(0.15));
				DoubleAnimation doubleAnimation = new DoubleAnimation
				{
					Duration = timeSpan,
					To = LastColumn.ActualWidth - 30.0
				};
				if (!_isEnabled2)
				{
					NewsUC.Width = doubleAnimation.To.Value;
					TipsUC.Width = doubleAnimation.To.Value;
					TodoUC.Width = doubleAnimation.To.Value;
					SuggestedFixesUC.Width = doubleAnimation.To.Value;
					CompactNewsUC.Width = doubleAnimation.To.Value;
				}
				else
				{
					NewsUC.BeginAnimation(FrameworkElement.WidthProperty, doubleAnimation);
					TipsUC.BeginAnimation(FrameworkElement.WidthProperty, doubleAnimation);
					TodoUC.BeginAnimation(FrameworkElement.WidthProperty, doubleAnimation);
					SuggestedFixesUC.BeginAnimation(FrameworkElement.WidthProperty, doubleAnimation);
					CompactNewsUC.BeginAnimation(FrameworkElement.WidthProperty, doubleAnimation);
				}
			}
		}
		catch (Exception exception)
		{
			AppLogger.Error("[MainPage] AdjustLastColumn failed during size adjustment", exception);
		}
	}

	private async Task UpdateUiAsync()
	{
		double amount = 0.0;
		await base.Dispatcher.InvokeAsync(delegate
		{
			_storyboard.Children.Clear();
			amount = base.ActualWidth;
		});
		TimeSpan timeSpan = ((!_isEnabled2 || AppSettings.Stored.GetSlowPCMode().GetValueOrDefault()) ? TimeSpan.Zero : TimeSpan.FromSeconds(0.15));
		if (amount < 1138.0)
		{
			UpdateUiDependencyObject(CpuGpuElement, FrameworkElement.WidthProperty, 0.0, timeSpan);
			UpdateUiDependencyObject(CpuGpuElement, UIElement.OpacityProperty, 0.0, timeSpan);
			UpdateUiDependencyObject(MemoryUC, FrameworkElement.WidthProperty, 0.0, timeSpan);
			UpdateUiDependencyObject(MemoryUC, UIElement.OpacityProperty, 0.0, timeSpan);
			UpdateUiDependencyObject(DiskAndInternet, FrameworkElement.WidthProperty, 0.0, timeSpan);
			UpdateUiDependencyObject(DiskAndInternet, UIElement.OpacityProperty, 0.0, timeSpan);
			VisualUtils.MakeCollapsedWithDelay(CpuGpuElement, timeSpan);
			VisualUtils.MakeCollapsedWithDelay(MemoryUC, timeSpan);
			VisualUtils.MakeCollapsedWithDelay(DiskAndInternet, timeSpan);
		}
		else if (amount < 1500.0)
		{
			VisualUtils.MakeVisible(CpuGpuElement);
			VisualUtils.MakeVisible(MemoryUC);
			UpdateUiDependencyObject(CpuGpuElement, FrameworkElement.WidthProperty, 218.0, timeSpan);
			UpdateUiDependencyObject(CpuGpuElement, UIElement.OpacityProperty, 1.0, timeSpan);
			UpdateUiDependencyObject(MemoryUC, FrameworkElement.WidthProperty, 198.0, timeSpan);
			UpdateUiDependencyObject(MemoryUC, UIElement.OpacityProperty, 1.0, timeSpan);
			UpdateUiDependencyObject(DiskAndInternet, FrameworkElement.WidthProperty, 0.0, timeSpan);
			UpdateUiDependencyObject(DiskAndInternet, UIElement.OpacityProperty, 0.0, timeSpan);
			VisualUtils.MakeCollapsedWithDelay(DiskAndInternet, timeSpan);
		}
		else
		{
			VisualUtils.MakeVisible(CpuGpuElement);
			VisualUtils.MakeVisible(MemoryUC);
			VisualUtils.MakeVisible(DiskAndInternet);
			UpdateUiDependencyObject(CpuGpuElement, FrameworkElement.WidthProperty, 218.0, timeSpan);
			UpdateUiDependencyObject(CpuGpuElement, UIElement.OpacityProperty, 1.0, timeSpan);
			UpdateUiDependencyObject(DiskAndInternet, FrameworkElement.WidthProperty, 426.0, timeSpan);
			UpdateUiDependencyObject(DiskAndInternet, UIElement.OpacityProperty, 1.0, timeSpan);
			UpdateUiDependencyObject(MemoryUC, FrameworkElement.WidthProperty, 624.0, timeSpan);
			UpdateUiDependencyObject(MemoryUC, UIElement.OpacityProperty, 1.0, timeSpan);
		}
		await base.Dispatcher.InvokeAsync(delegate
		{
			if (_isEnabled2 && _storyboard.Children.Count > 0)
			{
				_storyboard.Begin();
			}
			else
			{
				AdjustLastColumn(null, EventArgs.Empty);
			}
		});
	}

	private void UpdateUiDependencyObject(DependencyObject dependencyObject, DependencyProperty dependencyProperty, double amount2, TimeSpan timeout)
	{
		base.Dispatcher.Invoke(delegate
		{
			if (!_isEnabled2)
			{
				if (dependencyObject is IAnimatable animatable)
				{
					animatable.BeginAnimation(dependencyProperty, null);
				}
				dependencyObject.SetValue(dependencyProperty, amount2);
			}
			else
			{
				DoubleAnimation doubleAnimation = new DoubleAnimation
				{
					To = amount2,
					Duration = timeout
				};
				Storyboard.SetTarget(doubleAnimation, dependencyObject);
				Storyboard.SetTargetProperty(doubleAnimation, new PropertyPath(dependencyProperty));
				_storyboard.Children.Add(doubleAnimation);
			}
		});
	}

	private void ActivateButton_Click(object sender, RoutedEventArgs e)
	{
		((BoosterX.Modules.MainWindow.MainWindow)BoosterX.Core.NavigationService.GetInstance().UpdateUi(typeof(BoosterX.Modules.MainWindow.MainWindow))).HomeButton.IsChecked = false;
		BoosterX.Core.NavigationService.GetInstance().Navigate<ProPage>(BoosterX.Core.NavigationService.GetInstance().GetFrame(), flag: false);
	}

	private void UpdateStatusText2()
	{
		if (!BoosterX.Core.LicenseManager.DiscordNick.IsNullOrEmptyOrLiteralNull() && BoosterX.Core.LicenseManager.DiscordNick != "notfound")
		{
			VisualUtils.TextChange(UsernameTextBlock, BoosterX.Core.LicenseManager.DiscordNick.Split('#')[0]);
		}
		else
		{
			VisualUtils.TextChange(UsernameTextBlock, BackEndService.Text4);
		}
	}

	private void AboutBtn_Click(object sender, RoutedEventArgs e)
	{
		BoosterX.Core.NavigationService.GetInstance().Navigate<AboutPage>(BoosterX.Core.NavigationService.GetInstance().GetFrame(), flag: false);
	}

	private void OnRoutedEvent2(object sender, RoutedEventArgs e)
	{
		_mainViewModel.CancelOperation();
	}

	private async void OnElapsed(object sender, ElapsedEventArgs e)
	{
		if (_amount == base.ActualWidth)
		{
			await UpdateUiAsync();
		}
	}
}
