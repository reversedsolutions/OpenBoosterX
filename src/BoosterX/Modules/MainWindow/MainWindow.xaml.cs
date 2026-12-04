using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Forms;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Effects;
using System.Windows.Navigation;
using BoosterX.Core;
using BoosterX.Modules.AppFeatures;
using BoosterX.Modules.AppFeatures.Modules.AmdPboTuner;
using BoosterX.Modules.AppFeatures.Modules.GameModeX;
using BoosterX.Modules.Backup.Views;
using BoosterX.Modules.Common.Utils.UI;
using BoosterX.Modules.ExpApplying;
using BoosterX.Modules.Fixes;
using BoosterX.Modules.MainPage;
using BoosterX.Modules.ParentalControl;
using BoosterX.Modules.PcBenchmark;
using BoosterX.Modules.PcBenchmark.Optimizationflow;
using BoosterX.Modules.Settings;
using BoosterX.Modules.Tweaking;
using BoosterX.Modules.Tweax;
using BoosterX.UI.Controls;
using PIManagerX;

namespace BoosterX.Modules.MainWindow;

public sealed partial class MainWindow : Window
{
	private bool _flag;

	private bool _isEnabled;

	private bool _isEnabled2 = true;

	private Border[] _borderArray;

	private TextBlock[] _textBlockArray;

	private string _text = string.Empty;

	private CancellationTokenSource _cts = new CancellationTokenSource();

	private readonly SolidColorBrush _solidColorBrush = new SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#2E5CFF"));

	private bool _isEnabled3;

	private bool _isEnabled4;

	private bool _isEnabled5;

	private Storyboard _storyboard;

	private Storyboard _storyboard2;

	private bool _isEnabled6;

	public MainWindow(Type type = null)
	{
		App obj = System.Windows.Application.Current as App;
		if ((obj == null || !obj.Validate()) && Process.GetProcessesByName(Path.GetFileNameWithoutExtension(Process.GetCurrentProcess().MainModule.FileName)).Count() > 1)
		{
			ProtocolHelper.Validate2();
			Process.GetCurrentProcess().Kill();
		}
		InitializeComponent();
		LocalizationManager.GetInstance().Subscribe(ApplyCultureInfo);
		BoosterX.Core.NavigationService.GetInstance().SetFrame(MainFrame);
		MainFrame.Navigated += OnNavigated;
		base.PreviewMouseUp += OnMouseButton;
		AddHandler(CommandManager.PreviewCanExecuteEvent, new CanExecuteRoutedEventHandler(OnCanExecuteRouted), handledEventsToo: true);
		AddHandler(CommandManager.PreviewExecutedEvent, new ExecutedRoutedEventHandler(OnExecutedRouted), handledEventsToo: true);
		BackEndService.SubscribeEventCallback2(RunAction14);
		BackEndService.SubscribeEventCallback3(RunAction15);
		if (!AppSettings.Stored.GetEULAAccepted().GetValueOrDefault())
		{
			SelectMenuBorder.Opacity = 0.0;
			SelectMenuBorder.Visibility = Visibility.Collapsed;
			VisualUtils.GoVisibleVisNoWait(EULAGrid);
			return;
		}
		RunAction9();
		if (type == null)
		{
			HomeButton.IsChecked = true;
		}
		else if (type == typeof(GameModeX))
		{
			BoosterX.Core.NavigationService.GetInstance().Navigate<GameModeX>(MainFrame, flag: false);
		}
		else if (type == typeof(ExpApplyingPage))
		{
			BackEndService.IsEnabled = true;
			BoosterX.Core.NavigationService.GetInstance().Navigate<ExpApplyingPage>(MainFrame, flag: false);
		}
		else if (type == typeof(PcBenchmarkPage))
		{
			BoosterX.Core.NavigationService.GetInstance().Navigate<PcBenchmarkPage>(MainFrame, flag: false);
		}
		else if (type == typeof(AmdPboTunerPage))
		{
			BoosterX.Core.NavigationService.GetInstance().Navigate<AmdPboTunerPage>(MainFrame, flag: false);
		}
	}

	private void OnMouseButton(object sender, MouseButtonEventArgs e)
	{
		if (e.ChangedButton == MouseButton.XButton1 || e.ChangedButton == MouseButton.XButton2)
		{
			e.Handled = true;
			RunAction(e.ChangedButton == MouseButton.XButton2);
		}
	}

	private void OnCanExecuteRouted(object sender, CanExecuteRoutedEventArgs e)
	{
		if (IsValidCommand(e.Command))
		{
			e.CanExecute = !Validate();
			e.Handled = true;
		}
	}

	private void OnExecutedRouted(object sender, ExecutedRoutedEventArgs e)
	{
		if (IsValidCommand(e.Command))
		{
			e.Handled = true;
			RunAction(e.Command == NavigationCommands.BrowseForward);
		}
	}

	private void RunAction(bool enabled)
	{
		if (!Validate())
		{
			if (enabled)
			{
				BoosterX.Core.NavigationService.GetInstance().RunAction2();
			}
			else
			{
				BoosterX.Core.NavigationService.GetInstance().RunAction();
			}
		}
	}

	private bool Validate()
	{
		if (base.IsEnabled && AppSettings.Stored.GetEULAAccepted().GetValueOrDefault() && !_isEnabled3 && (!(MainFrame.Content is TweakingPage tweakingPage) || !tweakingPage.Validate()))
		{
			if (MainFrame.Content is PreoptimizationbenchmarkPage preoptimizationbenchmarkPage)
			{
				return preoptimizationbenchmarkPage.Validate();
			}
			return false;
		}
		return true;
	}

	internal bool Validate2()
	{
		if (base.IsLoaded && !Validate() && EULAGrid.Visibility != 0 && MainFrame.Content != null && !(MainFrame.Content is ExpApplyingPage) && (!(MainFrame.Content is TweakingPage tweakingPage) || tweakingPage.IsEnabled))
		{
			if (MainFrame.Content is TweakingPage)
			{
				return !BackEndService.IsEnabled20;
			}
			return true;
		}
		return false;
	}

	private static bool IsValidCommand(ICommand command)
	{
		if (command != NavigationCommands.BrowseBack)
		{
			return command == NavigationCommands.BrowseForward;
		}
		return true;
	}

	private void OnNavigated(object sender, NavigationEventArgs e)
	{
		object content = e.Content;
		System.Windows.Controls.RadioButton radioButton = ((content is BoosterX.Modules.MainPage.MainPage) ? HomeButton : ((content is TweakingPage) ? TweakingButton : ((content is TweaxPage) ? AIHelper : ((content is FixesPage) ? FixesButton : ((content is SettingsPage) ? SettingsButton : ((content is AppfeaturesPage) ? AppsButton : ((content is PcBenchmarkPage) ? BenchmarkButton : ((content is BackUpPage) ? BackUpButton : null))))))));
		System.Windows.Controls.RadioButton radioButton2 = radioButton;
		if (radioButton2 != null && !radioButton2.IsChecked.GetValueOrDefault())
		{
			radioButton2.IsChecked = true;
		}
	}

	private void ApplyCultureInfo(CultureInfo formatProvider)
	{
		System.Windows.FlowDirection flowDirection2 = (base.FlowDirection = LocalizationManager.GetInstance().GetFlowDirection());
		if (MainFrame.Content is Page page)
		{
			page.FlowDirection = flowDirection2;
		}
	}

	private async Task UpdateUiAsync()
	{
		string text = LocalizationService.GetString("Checkingtext");
		await base.Dispatcher.InvokeAsync(delegate
		{
			OptLevelTextBlock.Text = text;
		});
	}

	private async Task UpdateUiAsync2()
	{
		double amount = BackEndService.Amount;
		if (amount < 0.0)
		{
			await base.Dispatcher.InvokeAsync(delegate
			{
				VisualUtils.TextChange(OptLevelTextBlock, LocalizationService.GetString("unknowserror"));
			});
			return;
		}
		await Task.Delay(3000);
		await base.Dispatcher.InvokeAsync(delegate
		{
			VisualUtils.SetOptimizationTextColorFromCircle(OptLevelTextBlock, amount);
		});
	}

	public void RunAction2()
	{
		double primaryScreenWidth = SystemParameters.PrimaryScreenWidth;
		double primaryScreenHeight = SystemParameters.PrimaryScreenHeight;
		double width = base.Width;
		double height = base.Height;
		base.Left = primaryScreenWidth / 2.0 - width / 2.0;
		base.Top = primaryScreenHeight / 2.0 - height / 2.0;
	}

	private void OnLoaded(object sender, RoutedEventArgs e)
	{
		UpdaterService.RunAction();
		if (!Validate3())
		{
			RunAction3();
		}
		_isEnabled = true;
		if (AppSettings.Stored.GetIsMaximized().GetValueOrDefault())
		{
			MaximizeDefaultButton_Click(sender, e);
		}
		if (base.WindowState == WindowState.Minimized)
		{
			base.WindowState = WindowState.Normal;
		}
		UpdateAsync().ApplyTask(flag: false);
	}

	private bool Validate3()
	{
		double? top = AppSettings.Stored.Top;
		double? left = AppSettings.Stored.Left;
		double? height = AppSettings.Stored.Height;
		double? width = AppSettings.Stored.Width;
		if (IsValidDouble(top) && IsValidDouble(left) && IsValidDouble2(height, base.MinHeight) && IsValidDouble2(width, base.MinWidth))
		{
			Rect rect = new Rect(base.Left, base.Top, base.Width, base.Height);
			base.Height = height.Value;
			base.Width = width.Value;
			base.Top = top.Value;
			base.Left = left.Value;
			UpdateLayout();
			if (Validate4())
			{
				return true;
			}
			base.Height = rect.Height;
			base.Width = rect.Width;
			base.Top = rect.Top;
			base.Left = rect.Left;
			UpdateLayout();
			return false;
		}
		return false;
	}

	private bool Validate4()
	{
		IntPtr handle = new WindowInteropHelper(this).Handle;
		if (!(handle == IntPtr.Zero) && BoosterXWin32.GetWindowRect(handle, out var nativeRect))
		{
			return Screen.AllScreens.Any(delegate(Screen screen8)
			{
				Rectangle workingArea = screen8.WorkingArea;
				return Math.Min(nativeRect.Right, workingArea.Right) - Math.Max(nativeRect.Left, workingArea.Left) >= 96 && nativeRect.Top >= workingArea.Top && nativeRect.Top <= workingArea.Bottom - 32;
			});
		}
		return false;
	}

	private static bool IsValidDouble(double? value)
	{
		if (IsValidDouble3(value))
		{
			return Math.Abs(value.Value) <= 1000000.0;
		}
		return false;
	}

	private static bool IsValidDouble2(double? value, double amount)
	{
		if (IsValidDouble3(value) && value.Value >= amount)
		{
			return value.Value <= 100000.0;
		}
		return false;
	}

	private static bool IsValidDouble3(double? value)
	{
		if (value.HasValue && !double.IsNaN(value.Value))
		{
			return !double.IsInfinity(value.Value);
		}
		return false;
	}

	private void RunAction3()
	{
		AppSettings.Stored.Top = base.Top;
		AppSettings.Stored.Left = base.Left;
		AppSettings.Stored.Height = base.ActualHeight;
		AppSettings.Stored.Width = base.ActualWidth;
	}

	private async Task UpdateAsync()
	{
		await Task.Delay(1000);
		_isEnabled2 = false;
	}

	public void ExitButton_Click(object sender, RoutedEventArgs e)
	{
		ApplicationShutdownService.RunAction();
	}

	private void OnClosing(object sender, CancelEventArgs e)
	{
		if (!ApplicationShutdownService.Validate())
		{
			e.Cancel = true;
			ApplicationShutdownService.RunAction();
		}
	}

	private void OnClosed(object sender, EventArgs e)
	{
		_cts?.Cancel();
		_cts?.Dispose();
		_cts = null;
	}

	private void MinimizeButton_Click(object sender, RoutedEventArgs e)
	{
		base.WindowState = WindowState.Minimized;
	}

	private void OnSizeChanged(object sender, SizeChangedEventArgs e)
	{
		if (base.Width == 1072.0 && _flag)
		{
			_flag = false;
		}
		RunAction6(!_isEnabled2);
		RectangeForCorner.Rect = new Rect(0.0, 0.0, base.ActualWidth, base.ActualHeight);
		if (_flag)
		{
			RectangeForCorner.RadiusX = 0.0;
			RectangeForCorner.RadiusY = 0.0;
		}
		else
		{
			RectangeForCorner.RadiusX = 20.0;
			RectangeForCorner.RadiusY = 20.0;
		}
		if (_isEnabled && base.WindowState == WindowState.Normal)
		{
			AppSettings.Stored.Height = base.ActualHeight;
			AppSettings.Stored.Width = base.ActualWidth;
		}
	}

	private void OnLocationChanged(object sender, EventArgs e)
	{
		if (_isEnabled && base.WindowState == WindowState.Normal)
		{
			AppSettings.Stored.Top = base.Top;
			AppSettings.Stored.Left = base.Left;
		}
	}

	private void MaximizeDefaultButton_Click(object sender, RoutedEventArgs e)
	{
		if (_flag)
		{
			base.IsEnabled = false;
			base.WindowState = WindowState.Normal;
			base.IsEnabled = true;
			base.Width = 1072.0;
			base.Height = 754.0;
			_flag = false;
		}
		else
		{
			base.WindowState = WindowState.Maximized;
			_flag = true;
		}
		if (_isEnabled)
		{
			AppSettings.Stored.SetIsMaximized(base.WindowState == WindowState.Maximized);
		}
		RunAction6(!_isEnabled2);
	}

	private void SelectMenuBorder_MouseEnter(object sender, System.Windows.Input.MouseEventArgs e)
	{
		if (base.ActualWidth <= 1500.0)
		{
			RunAction4(enabled: true);
			AnimateLayout();
			AnimateLayoutBoolean(enabled: true);
		}
	}

	private void SelectMenuBorder_MouseLeave(object sender, System.Windows.Input.MouseEventArgs e)
	{
		if (base.ActualWidth <= 1500.0)
		{
			RunActionBoolean(enabled: true);
			AnimateLayout2();
			AnimateLayout3(enabled: true);
		}
	}

	private void AnimateLayout()
	{
		DoubleAnimation doubleAnimation = new DoubleAnimation
		{
			Duration = VisualUtils.Time02,
			AccelerationRatio = 0.5,
			DecelerationRatio = 0.5,
			To = 0.5
		};
		Timeline.SetDesiredFrameRate(doubleAnimation, 60);
		SelectMenuBlurredBack.BeginAnimation(UIElement.OpacityProperty, doubleAnimation);
		DoubleAnimation doubleAnimation2 = new DoubleAnimation
		{
			Duration = VisualUtils.Time02,
			AccelerationRatio = 0.5,
			DecelerationRatio = 0.5,
			To = 1.0
		};
		Timeline.SetDesiredFrameRate(doubleAnimation2, 60);
		SelectMenuBlurBorder.BeginAnimation(UIElement.OpacityProperty, doubleAnimation2);
	}

	private void AnimateLayout2()
	{
		DoubleAnimation doubleAnimation = new DoubleAnimation
		{
			Duration = VisualUtils.Time02,
			AccelerationRatio = 0.5,
			DecelerationRatio = 0.5,
			To = 0.0
		};
		Timeline.SetDesiredFrameRate(doubleAnimation, 60);
		SelectMenuBlurredBack.BeginAnimation(UIElement.OpacityProperty, doubleAnimation);
		SelectMenuBlurBorder.BeginAnimation(UIElement.OpacityProperty, doubleAnimation);
	}

	private void RunActionBoolean(bool enabled)
	{
		AnimateLayoutFrameworkElement(SelectMenuBorder, 100.0, enabled);
		AnimateLayoutFrameworkElement(SelectMenuBorderBack, 100.0, enabled);
		AnimateLayoutFrameworkElement(SelectMenuBlurredBack, 100.0, enabled);
	}

	private void RunAction4(bool enabled)
	{
		AnimateLayoutFrameworkElement(SelectMenuBorder, 230.0, enabled);
		AnimateLayoutFrameworkElement(SelectMenuBorderBack, 230.0, enabled);
		AnimateLayoutFrameworkElement(SelectMenuBlurredBack, 310.0, enabled);
	}

	private void RunAction5(bool enabled)
	{
		AnimateLayoutFrameworkElement(SelectMenuBorder, 230.0, enabled);
		AnimateLayoutFrameworkElement(SelectMenuBorderBack, 230.0, enabled);
	}

	private void AnimateLayoutFrameworkElement(FrameworkElement element, double amount, bool flag2)
	{
		if (flag2)
		{
			VisualUtils.ChangeValueAnim(element, VisualUtils.Time02, FrameworkElement.WidthProperty, amount);
			return;
		}
		element.BeginAnimation(FrameworkElement.WidthProperty, null);
		element.Width = amount;
	}

	private void RunAction6(bool enabled)
	{
		if (base.ActualWidth <= 1500.0)
		{
			AnimateLayoutFrameworkElement(LeftBarColumn, 140.0, enabled);
			RunActionBoolean(enabled);
			AnimateLayout3(enabled);
		}
		else
		{
			AnimateLayoutFrameworkElement(LeftBarColumn, 270.0, enabled);
			RunAction5(enabled);
			AnimateLayoutBoolean(enabled);
		}
	}

	private void AnimateLayoutBoolean(bool enabled)
	{
		if (_storyboard == null)
		{
			_storyboard = (Storyboard)FindResource("GoVisibleWithVisibility");
		}
		if (!enabled)
		{
			ApplyVisibility(Visibility.Visible, 1.0);
			return;
		}
		_storyboard.Begin(HomeButtonText);
		_storyboard.Begin(TweakingButtonText);
		_storyboard.Begin(CommunityButtonText);
		_storyboard.Begin(FixesButtonText);
		_storyboard.Begin(SettingsButtonText);
		_storyboard.Begin(AppsButtonText);
		_storyboard.Begin(AIHelperText);
		_storyboard.Begin(BenchmarkButtonText);
		_storyboard.Begin(BackUpButtonText);
		_storyboard.Begin(OptLevelTextBlock);
	}

	private void AnimateLayout3(bool enabled)
	{
		if (_storyboard2 == null)
		{
			_storyboard2 = (Storyboard)FindResource("GoDarkWithVisibility");
		}
		if (!enabled)
		{
			ApplyVisibility(Visibility.Collapsed, 0.0);
			return;
		}
		_storyboard2.Begin(HomeButtonText);
		_storyboard2.Begin(TweakingButtonText);
		_storyboard2.Begin(CommunityButtonText);
		_storyboard2.Begin(FixesButtonText);
		_storyboard2.Begin(SettingsButtonText);
		_storyboard2.Begin(AppsButtonText);
		_storyboard2.Begin(AIHelperText);
		_storyboard2.Begin(BenchmarkButtonText);
		_storyboard2.Begin(BackUpButtonText);
		_storyboard2.Begin(OptLevelTextBlock);
	}

	private void ApplyVisibility(Visibility visibility, double amount)
	{
		TextBlock[] array = new TextBlock[10] { HomeButtonText, TweakingButtonText, CommunityButtonText, FixesButtonText, SettingsButtonText, AppsButtonText, AIHelperText, BenchmarkButtonText, BackUpButtonText, OptLevelTextBlock };
		foreach (TextBlock textBlock in array)
		{
			textBlock.BeginAnimation(UIElement.OpacityProperty, null);
			textBlock.Opacity = amount;
			textBlock.Visibility = visibility;
		}
	}

	private void HomeButton_Checked(object sender, RoutedEventArgs e)
	{
		BoosterX.Core.NavigationService.GetInstance().Navigate<BoosterX.Modules.MainPage.MainPage>(MainFrame, flag: false);
	}

	private void TweakingButton_Checked(object sender, RoutedEventArgs e)
	{
		BoosterX.Core.NavigationService.GetInstance().Navigate<TweakingPage>(MainFrame, flag: false);
	}

	private void AIHelper_Checked(object sender, RoutedEventArgs e)
	{
		BoosterX.Core.NavigationService.GetInstance().Navigate<TweaxPage>(MainFrame, flag: false);
	}

	private void FixesButton_Checked(object sender, RoutedEventArgs e)
	{
		BoosterX.Core.NavigationService.GetInstance().Navigate<FixesPage>(MainFrame, flag: false);
	}

	private void SettingsButton_Checked(object sender, RoutedEventArgs e)
	{
		BoosterX.Core.NavigationService.GetInstance().Navigate<SettingsPage>(MainFrame, flag: false);
	}

	private void AppsButton_Checked(object sender, RoutedEventArgs e)
	{
		if (!BackEndService.IsEnabled23)
		{
			BoosterX.Core.NavigationService.GetInstance().Navigate<AppfeaturesPage>(MainFrame, flag: false);
		}
	}

	private void BackUpButton_Checked(object sender, RoutedEventArgs e)
	{
		BoosterX.Core.NavigationService.GetInstance().Navigate<BackUpPage>(MainFrame, flag: false);
	}

	private void BenchmarkButton_Checked(object sender, RoutedEventArgs e)
	{
		BoosterX.Core.NavigationService.GetInstance().Navigate<PcBenchmarkPage>(MainFrame, flag: false);
	}

	private async void ContinueButton_Click(object sender, RoutedEventArgs e)
	{
		try
		{
			AppSettings.Stored.SetEULAAccepted(true);
			ProtocolHelper.RunAction(Process.GetCurrentProcess().MainModule.FileName);
			BackEndService.RunAction3();
			await VisualUtils.GoDarkCollapsed(EULAGrid);
			await Task.Delay(1000);
			await VisualUtils.GoVisibleVis(SelectMenuBorder);
			RunAction9();
			HomeButton.IsChecked = true;
		}
		catch (Exception exception)
		{
			AppLogger.Error("[MainWindow] ContinueButton_Click failed during EULA acceptance", exception);
		}
	}

	private void GoToEULAButton_Click(object sender, RoutedEventArgs e)
	{
		Process.Start("https://boosterx.org/useragreement");
	}

	public void RunAction7()
	{
		BlurEffect effect = new BlurEffect
		{
			KernelType = KernelType.Gaussian,
			RenderingBias = RenderingBias.Quality,
			Radius = 0.0
		};
		MainGrid.Effect = effect;
	}

	public void RunAction8()
	{
		MainGrid.Effect = null;
	}

	private void MainFrame_Click(object sender, RoutedEventArgs e)
	{
		e.Handled = true;
	}

	public void SetFlag(bool enabled)
	{
		_flag = enabled;
	}

	private void RunAction9()
	{
		if (ParentalControlPinService.HasPin())
		{
			_borderArray = new Border[4] { PinBorder1, PinBorder2, PinBorder3, PinBorder4 };
			_textBlockArray = new TextBlock[4] { PinDigit1, PinDigit2, PinDigit3, PinDigit4 };
			RunAction10();
		}
		else
		{
			_isEnabled3 = false;
			PinOverlayGrid.Visibility = Visibility.Collapsed;
		}
	}

	private void RunAction10()
	{
		if (!_isEnabled3)
		{
			_isEnabled3 = true;
			_text = string.Empty;
			RunAction12();
			ActivationKeyTextBox.Text = string.Empty;
			PinResetPanel.Visibility = Visibility.Collapsed;
			PinOverlayGrid.IsHitTestVisible = true;
			PinOverlayGrid.Focusable = true;
			Keyboard.Focus(PinOverlayGrid);
			RunActionString("PinOverlayPrompt", VisualUtils.mainColor);
			VisualUtils.GoVisibleVisNoWait(PinOverlayGrid);
		}
	}

	private void RunAction11()
	{
		if (_isEnabled3)
		{
			_isEnabled3 = false;
			_text = string.Empty;
			RunAction12();
			PinOverlayGrid.IsHitTestVisible = false;
			PinOverlayGrid.Focusable = false;
			PinResetPanel.Visibility = Visibility.Collapsed;
			ActivationKeyTextBox.Text = string.Empty;
			RunActionString(string.Empty, VisualUtils.mainColor);
			VisualUtils.GoDarkCollapsedNoWait(PinOverlayGrid);
		}
	}

	private void RunAction12()
	{
		RunAction13();
		Border[] borderArray = _borderArray;
		for (int i = 0; i < borderArray.Length; i++)
		{
			borderArray[i].BorderBrush = _solidColorBrush;
		}
	}

	private void RunAction13()
	{
		for (int i = 0; i < _textBlockArray.Length; i++)
		{
			_textBlockArray[i].Text = ((i < _text.Length) ? "•" : string.Empty);
		}
	}

	private void RunActionString(string value, SolidColorBrush brush)
	{
		if (PinOverlayStatusText != null)
		{
			PinOverlayStatusText.Foreground = brush ?? VisualUtils.mainColor;
			PinOverlayStatusText.Text = (value.IsNullOrEmptyOrLiteralNull() ? string.Empty : LocalizationService.GetString(value));
		}
	}

	private async Task CancelOperationAsync()
	{
		try
		{
			_cts?.Cancel();
			_cts?.Dispose();
		}
		catch
		{
		}
		_cts = new CancellationTokenSource();
		CancellationToken token = _cts.Token;
		try
		{
			for (int i = 0; i < 2; i++)
			{
				Border[] borderArray = _borderArray;
				for (int j = 0; j < borderArray.Length; j++)
				{
					borderArray[j].BorderBrush = VisualUtils.redColor;
				}
				await Task.Delay(150, token);
				borderArray = _borderArray;
				for (int j = 0; j < borderArray.Length; j++)
				{
					borderArray[j].BorderBrush = _solidColorBrush;
				}
				await Task.Delay(150, token);
			}
		}
		catch (TaskCanceledException)
		{
		}
		catch
		{
		}
	}

	private static string FormatText(Key key)
	{
		if (key >= Key.D0 && key <= Key.D9)
		{
			return ((int)(key - 34)).ToString();
		}
		if (key >= Key.NumPad0 && key <= Key.NumPad9)
		{
			return ((int)(key - 74)).ToString();
		}
		return null;
	}

	private async Task UpdateAsync2()
	{
		if (_isEnabled4)
		{
			return;
		}
		_isEnabled4 = true;
		try
		{
			if (ParentalControlPinService.VerifyPin(_text))
			{
				RunActionString("PinOverlaySuccess", VisualUtils.greenColor);
				await Task.Delay(200);
				RunAction11();
			}
			else
			{
				RunActionString("PinOverlayInvalid", VisualUtils.redColor);
				_text = string.Empty;
				RunAction12();
				CancelOperationAsync();
			}
		}
		finally
		{
			_isEnabled4 = false;
		}
	}

	private async void OnPreviewKeyDown(object sender, System.Windows.Input.KeyEventArgs e)
	{
		try
		{
			if (!_isEnabled3 || (Keyboard.FocusedElement is System.Windows.Controls.TextBox textBox && textBox == ActivationKeyTextBox && PinResetPanel.Visibility == Visibility.Visible))
			{
				return;
			}
			e.Handled = true;
			if (e.Key == Key.Back)
			{
				if (_text.Length > 0)
				{
					_text = _text.Substring(0, _text.Length - 1);
					RunAction13();
				}
				return;
			}
			if (e.Key == Key.Return)
			{
				if (_text.Length == 4)
				{
					await UpdateAsync2();
				}
				return;
			}
			string text = FormatText(e.Key);
			if (text != null && _text.Length < 4)
			{
				_text += text;
				RunAction13();
				if (_text.Length == 4)
				{
					await UpdateAsync2();
				}
			}
		}
		catch (Exception exception)
		{
			AppLogger.Error("[MainWindow] Window_PreviewKeyDown failed during key handling", exception);
		}
	}

	private void ForgotPinButton_Click(object sender, RoutedEventArgs e)
	{
		if (_isEnabled3)
		{
			if (PinResetPanel.Visibility == Visibility.Visible)
			{
				PinResetPanel.Visibility = Visibility.Collapsed;
				RunActionString("PinOverlayPrompt", VisualUtils.mainColor);
				return;
			}
			ActivationKeyTextBox.Text = string.Empty;
			PinResetPanel.Visibility = Visibility.Visible;
			ActivationKeyTextBox.Focus();
			RunActionString("PinOverlayResetPrompt", VisualUtils.mainColor);
		}
	}

	private async void OnClick(object sender, RoutedEventArgs e)
	{
		try
		{
			if (!_isEnabled3 || _isEnabled5)
			{
				return;
			}
			string text = ActivationKeyTextBox.Text?.Trim();
			if (text.IsNullOrEmptyOrLiteralNull())
			{
				RunActionString("PinOverlayResetEmpty", VisualUtils.redColor);
				CancelOperationAsync();
				return;
			}
			string key = AppSettings.Stored.Key;
			if (key.IsNullOrEmptyOrLiteralNull())
			{
				RunActionString("PinOverlayResetNoKey", VisualUtils.redColor);
				return;
			}
			if (!string.Equals(key.Trim(), text, StringComparison.OrdinalIgnoreCase))
			{
				RunActionString("PinOverlayResetInvalidKey", VisualUtils.redColor);
				CancelOperationAsync();
				return;
			}
			_isEnabled5 = true;
			try
			{
				RunActionString("PinOverlayResetSuccess", VisualUtils.greenColor);
				await Task.Delay(250);
				ParentalControlPinService.RemovePin();
			}
			finally
			{
				_isEnabled5 = false;
				RunAction11();
			}
		}
		catch (Exception exception)
		{
			AppLogger.Error("[MainWindow] ResetPinButton_Click failed during PIN reset", exception);
		}
	}

	private void RunAction14()
	{
		UpdateUiAsync().ApplyTask(flag: false);
	}

	private void RunAction15()
	{
		UpdateUiAsync2().ApplyTask(flag: false);
	}
}
