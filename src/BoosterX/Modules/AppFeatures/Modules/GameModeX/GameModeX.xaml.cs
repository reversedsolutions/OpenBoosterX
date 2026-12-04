using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media.Animation;
using BoosterX.Core;
using BoosterX.Modules.AppFeatures.Modules.AmdPboTuner;
using BoosterX.Modules.AppFeatures.Modules.StoreX;
using BoosterX.Modules.Common.Utils.GameFinder;
using BoosterX.Modules.Common.Utils.UI;
using BoosterX.UI.Controls;
using Microsoft.Win32;
using Microsoft.Win32.TaskScheduler;
using Microsoft.WindowsAPICodePack.Dialogs;
using WinCopies.Util;

namespace BoosterX.Modules.AppFeatures.Modules.GameModeX;

public sealed partial class GameModeX : OnlyPCoresPage
{
	private GMXAddGameVMsModel _gMXAddGameVMsModel;

	private bool _isEnabled;

	public new bool IsEnabled;

	public int Count;

	private int _count;

	private int _count2;

	private string _text = string.Empty;

	private string _text2 = string.Empty;

	private string _text3 = string.Empty;

	internal KeysModel3 _keysModel3;














































	private bool _isEnabled2;

	public GameModeX()
	{
		InitializeComponent();
		RunAction2();
		RunAction();
	}

	private void RunAction()
	{
		InitAsync().ApplyTask(flag: false);
	}

	private async System.Threading.Tasks.Task InitAsync()
	{
		try
		{
			while (!BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.WmiQueryService.IsEnabled2)
			{
				await System.Threading.Tasks.Task.Delay(20);
			}
			base.DataContext = (_gMXAddGameVMsModel = new GMXAddGameVMsModel(this));
			if (!BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.WmiQueryService.IsEnabled)
			{
				HTVisibility.Visibility = Visibility.Collapsed;
			}
			if (BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.WmiQueryService.Count4 == 0)
			{
				OnlyPCoresGrid.Visibility = Visibility.Collapsed;
				ThreadManager.Visibility = Visibility.Collapsed;
			}
			else
			{
				ProcessorTextBlock.Text = LocalizationService.GetString("CompatibilityWith") + BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.WmiQueryService.Text;
			}
			IsAddedModelHandler.Subscribe(ResetState);
			IsAddedModelHandler.RunAction();
		}
		catch (Exception exception)
		{
			AppLogger.Error("[GameModeX] InitAsync failed during page initialization", exception);
		}
	}

	private void RunAction2()
	{
		CheckInstallAsync().ApplyTask(flag: false);
	}

	private async System.Threading.Tasks.Task CheckInstallAsync()
	{
		try
		{
			InstallGrid.Visibility = Visibility.Collapsed;
			InstallGrid.Opacity = 0.0;
			MainMenuGrid.Visibility = Visibility.Collapsed;
			MainMenuGrid.Opacity = 0.0;
			if (!AppSettings.Stored.GetGMXInstallLocation().IsNullOrEmptyOrLiteralNull() && AppSettings.Stored.GetGMXInstallLocation() != "NotInstalled")
			{
				VisualUtils.MakeVisible(MainMenuGrid);
				await VisualUtils.GoVisible(MainMenuGrid);
			}
			else
			{
				VisualUtils.MakeVisible(InstallGrid);
				await VisualUtils.GoVisible(InstallGrid);
				InstallLocationTextBlock.Text = Path.Combine(DisabledDevicesService.Text3, "GameModeX");
			}
		}
		catch (Exception exception)
		{
			AppLogger.Error("[GameModeX] CheckInstallAsync failed to verify GMX installation status", exception);
		}
	}

	private async void InstallButton_Click(object sender, RoutedEventArgs e)
	{
		try
		{
			if (!_isEnabled)
			{
				VisualUtils.GoDarkNoWait(InstallButton);
				await VisualUtils.GoDark(InstallAnimationStack);
				await VisualUtils.GoVisible(InstallAnimationStack2);
				RunAction3();
				VisualUtils.TextChange(InstallingText, LocalizationService.GetString("Installing"));
				InstallButton.IsEnabled = false;
				InstallButton.Content = LocalizationService.GetString("continue");
				if (!Directory.Exists(InstallLocationTextBlock.Text))
				{
					Directory.CreateDirectory(InstallLocationTextBlock.Text);
				}
				AppSettings.Stored.SetGMXInstallLocation(InstallLocationTextBlock.Text);
				FileUtilsService.CleanupResources("BoosterX", InstallLocationTextBlock.Text, "Resources.Embedded.Exes", "GameModeX.exe", flag4: false);
				string text = Path.Combine(InstallLocationTextBlock.Text, "GameModeX.exe");
				using (TaskService taskService = new TaskService())
				{
					string path = "GameModeX";
					TaskDefinition taskDefinition = taskService.NewTask();
					taskDefinition.RegistrationInfo.Description = "Runs GameModeX at system start.";
					taskDefinition.Principal.RunLevel = TaskRunLevel.Highest;
					taskDefinition.Triggers.Add(new LogonTrigger());
					taskDefinition.Actions.Add(new ExecAction(text));
					taskService.RootFolder.RegisterTaskDefinition(path, taskDefinition);
				}
				ProcessUtilsHelper.LaunchProcessString(text);
				await System.Threading.Tasks.Task.Delay(1500);
				InstallButton.IsEnabled = true;
				VisualUtils.TextChange(InstallingText, LocalizationService.GetString("Installed"));
				await VisualUtils.GoVisible(InstallButton);
				_isEnabled = true;
			}
			else
			{
				await VisualUtils.GoDark(InstallGrid);
				VisualUtils.MakeCollapsed(InstallGrid);
				VisualUtils.MakeVisible(MainMenuGrid);
				await VisualUtils.GoVisible(MainMenuGrid);
			}
		}
		catch (Exception exception)
		{
			AppLogger.Error("[GameModeX] InstallButton_Click failed during GMX installation", exception);
		}
	}

	private void RunAction3()
	{
		FakeProgressBarAnimationAsync().ApplyTask(flag: false);
	}

	private async System.Threading.Tasks.Task FakeProgressBarAnimationAsync()
	{
		try
		{
			await Application.Current.Dispatcher.InvokeAsync(AnimateLayout);
		}
		catch (Exception exception)
		{
			AppLogger.Error("[GameModeX] FakeProgressBarAnimationAsync failed during installation animation", exception);
		}
	}

	private void OnClick(object sender, RoutedEventArgs e)
	{
		CommonOpenFileDialog commonOpenFileDialog = new CommonOpenFileDialog
		{
			InitialDirectory = "C:\\",
			IsFolderPicker = true
		};
		if (commonOpenFileDialog.ShowDialog() == CommonFileDialogResult.Ok)
		{
			InstallLocationTextBlock.Text = Path.Combine(commonOpenFileDialog.FileName, "GameModeX");
		}
	}

	private void OnOffShortcutButton_Click(object sender, RoutedEventArgs e)
	{
		CleanupResources();
		if (changeHKtxt.Text == LocalizationService.GetString("ClickOnKeys"))
		{
			changeHKtxt.Text = _text3;
		}
		_text3 = changeHKtxt.Text;
		IsEnabled = true;
		changeHKtxt.Text = LocalizationService.GetString("ClickOnKeys");
		Count = 0;
	}

	private void CacheCleanShortcutButton_Click(object sender, RoutedEventArgs e)
	{
		CleanupResources();
		if (changeHK2.Text == LocalizationService.GetString("ClickOnKeys"))
		{
			changeHK2.Text = _text3;
		}
		_text3 = changeHK2.Text;
		IsEnabled = true;
		changeHK2.Text = LocalizationService.GetString("ClickOnKeys");
		Count = 1;
	}

	public void RunAction4()
	{
		CleanupResources();
		IsEnabled = true;
		Count = 2;
	}

	private void AddSnapPair_Click(object sender, RoutedEventArgs e)
	{
		if (_gMXAddGameVMsModel.STPairs.Count < 5)
		{
			CleanupResources();
			_keysModel3 = new KeysModel3(_gMXAddGameVMsModel);
			_gMXAddGameVMsModel.STPairs.Add(_keysModel3);
			_keysModel3.Keys = LocalizationService.GetString("Click2Keys");
			_keysModel3.IsEnabled = true;
			IsEnabled = true;
			Count = 2;
		}
	}

	private void MainGrid_PreviewKeyDown(object sender, KeyEventArgs e)
	{
		if (e.IsRepeat)
		{
			return;
		}
		string text = e.Key.ToString();
		string[] source = _text.Split(new char[1] { '+' }, StringSplitOptions.RemoveEmptyEntries);
		if (IsEnabled)
		{
			_count2++;
			if (text == "OemQuotes" && !_text.Contains("OEM7"))
			{
				_text += "OEM7+";
				_count++;
			}
			else if (text == "System" && !_text.Contains("MENU"))
			{
				_text += "MENU+";
				_count++;
			}
			else if ((text == "LeftShift" || text == "RightShift") && !_text.Contains("SHIFT"))
			{
				_text += "SHIFT+";
				_count++;
			}
			else if ((text == "LeftCtrl" || text == "RightCtrl") && !_text.Contains("CTRL"))
			{
				_text += "CTRL+";
				_count++;
			}
			else if (text != "LeftCtrl" && text != "LeftShift" && text != "System" && text != "OemQuotes" && !source.Contains(text))
			{
				_text = _text + text + "+";
				_count++;
			}
			switch (Count)
			{
			case 0:
				_gMXAddGameVMsModel.OnOffShortcut = _text;
				break;
			case 1:
				_gMXAddGameVMsModel.CleanCacheShortcut = _text;
				break;
			case 2:
				_keysModel3.Keys = _text;
				break;
			}
		}
	}

	private void MainGrid_PreviewKeyUp(object sender, KeyEventArgs e)
	{
		if (!IsEnabled)
		{
			return;
		}
		_count2--;
		if (_count2 > 0)
		{
			return;
		}
		_count2 = 0;
		if (_text.EndsWith("+"))
		{
			_text = _text.TrimEnd('+');
		}
		_text2 = _text;
		_text = string.Empty;
		_count = 0;
		switch (Count)
		{
		case 0:
			_gMXAddGameVMsModel.OnOffShortcut = _text2;
			goto default;
		case 1:
			_gMXAddGameVMsModel.CleanCacheShortcut = _text2;
			goto default;
		case 2:
		{
			string[] array = _text2.Split('+');
			if (array.Any((string value15) => string.IsNullOrWhiteSpace(value15)) || array.Length != 2)
			{
				break;
			}
			_keysModel3.Keys = _text2;
			goto default;
		}
		default:
			MainGrid.IsEnabled = true;
			IsEnabled = false;
			return;
		}
		_keysModel3.Keys = LocalizationService.GetString("Only2Keys");
	}

	private void ChooseGameButton_Click(object sender, RoutedEventArgs e)
	{
		OpenFileDialog openFileDialog = new OpenFileDialog
		{
			Filter = "Exe Files (*.exe)|*.exe|All Files (*.*)|*.*",
			InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
			Title = LocalizationService.GetString("GMXChooseExe")
		};
		if (openFileDialog.ShowDialog().GetValueOrDefault())
		{
			string fileName = openFileDialog.FileName;
			string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(fileName);
			IsAddedModel2 isAddedModel = new IsAddedModel2
			{
				Name = fileNameWithoutExtension,
				ExeName = fileNameWithoutExtension,
				ExeDir = fileName,
				IsAdded = true
			};
			IsAddedModelHandler.ApplyIsAddedModel2(isAddedModel);
			ManuallyAddedGamesItemsControl.Items.Add(isAddedModel);
			IsAddedModelHandler.RunAction();
		}
	}

	private async void AddGamesButton2_Click(object sender, RoutedEventArgs e)
	{
		try
		{
			await VisualUtils.GoDark(MainMenuGrid);
			VisualUtils.MakeCollapsed(MainMenuGrid);
			VisualUtils.MakeVisible(GameAddGrid);
			await VisualUtils.GoVisible(GameAddGrid);
		}
		catch (Exception exception)
		{
			AppLogger.Error("[GameModeX] AddGamesButton_Click failed to navigate to game add grid", exception);
		}
	}

	private async void GameChooseContinueButton_Click(object sender, RoutedEventArgs e)
	{
		try
		{
			await VisualUtils.GoDark(GameAddGrid);
			VisualUtils.MakeCollapsed(GameAddGrid);
			VisualUtils.MakeVisible(MainMenuGrid);
			await VisualUtils.GoVisible(MainMenuGrid);
		}
		catch (Exception exception)
		{
			AppLogger.Error("[GameModeX] GameChooseContinueButton_Click failed to return from game add grid", exception);
		}
	}

	private void ResetState()
	{
		GMXGamesItemsControl.Items.Clear();
		ItemCollection items = GMXGamesItemsControl.Items;
		IEnumerable array = _gMXAddGameVMsModel.GMXStoredSettingsGamesVMs;
		items.AddRange(in array);
		GMXAppsItemsControl.Items.Clear();
		ItemCollection items2 = GMXAppsItemsControl.Items;
		array = _gMXAddGameVMsModel.GMXStoredSettingsAppsVMs;
		items2.AddRange(in array);
		if (_gMXAddGameVMsModel.GMXStoredSettingsGamesVMs.Count == 0)
		{
			AddGamesButton2.Visibility = Visibility.Collapsed;
			AddGamesButton.Visibility = Visibility.Visible;
		}
		else
		{
			AddGamesButton2.Visibility = Visibility.Visible;
			AddGamesButton.Visibility = Visibility.Collapsed;
		}
		if (_gMXAddGameVMsModel.GMXStoredSettingsAppsVMs.Count == 0)
		{
			AddAppsButton2.Visibility = Visibility.Collapsed;
			AddAppsButton.Visibility = Visibility.Visible;
		}
		else
		{
			AddAppsButton2.Visibility = Visibility.Visible;
			AddAppsButton.Visibility = Visibility.Collapsed;
		}
	}

	private void OnRoutedEvent(object sender, RoutedEventArgs e)
	{
		GameProfile.IsEnabled = true;
		GameProfile.DataContext = null;
		if (sender is RadioButton radioButton && radioButton.DataContext is DisableCore0Model disableCore0Model)
		{
			GameProfile.DataContext = disableCore0Model;
			AffinityItemsControl.ItemsSource = disableCore0Model.List;
			AffinityItemsControl.Items.Refresh();
		}
	}

	private void OnRoutedEvent2(object sender, RoutedEventArgs e)
	{
		if ((base.DataContext as GMXAddGameVMsModel).GMXStoredSettingsGamesVMs.All((DisableCore0Model disableCore0Mo16) => !disableCore0Mo16.IsChecked))
		{
			GameProfile.IsEnabled = false;
			GameProfile.DataContext = null;
		}
	}

	private void DeleteProfileButton_Click(object sender, RoutedEventArgs e)
	{
		foreach (DisableCore0Model gMXStoredSettingsGamesVM in (base.DataContext as GMXAddGameVMsModel).GMXStoredSettingsGamesVMs)
		{
			gMXStoredSettingsGamesVM.IsChecked = false;
		}
		GameProfile.IsEnabled = false;
		if (sender is Button button && button.DataContext is DisableCore0Model disableCore0Model)
		{
			IsAddedModelHandler.ApplyDisableCore0Model(disableCore0Model);
			ResetState();
		}
	}

	private async void AddAppsButton2_Click(object sender, RoutedEventArgs e)
	{
		try
		{
			await VisualUtils.GoDark(MainMenuGrid);
			VisualUtils.MakeCollapsed(MainMenuGrid);
			VisualUtils.MakeVisible(AppsAddGrid);
			await VisualUtils.GoVisible(AppsAddGrid);
		}
		catch (Exception exception)
		{
			AppLogger.Error("[GameModeX] AddAppsButton_Click failed to navigate to apps add grid", exception);
		}
	}

	private async void AppChooseContinueButton_Click(object sender, RoutedEventArgs e)
	{
		try
		{
			await VisualUtils.GoDark(AppsAddGrid);
			VisualUtils.MakeCollapsed(AppsAddGrid);
			VisualUtils.MakeVisible(MainMenuGrid);
			await VisualUtils.GoVisible(MainMenuGrid);
		}
		catch (Exception exception)
		{
			AppLogger.Error("[GameModeX] AppChooseContinueButton_Click failed to return from apps add grid", exception);
		}
	}

	private void ChooseAppButton_Click(object sender, RoutedEventArgs e)
	{
		OpenFileDialog openFileDialog = new OpenFileDialog
		{
			Filter = "Exe Files (*.exe)|*.exe|All Files (*.*)|*.*",
			InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
			Title = LocalizationService.GetString("GMXChooseAppExe")
		};
		if (openFileDialog.ShowDialog().GetValueOrDefault())
		{
			string fileName = openFileDialog.FileName;
			string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(fileName);
			IsAddedModel isAddedModel = new IsAddedModel
			{
				Name = fileNameWithoutExtension,
				ExeName = Path.GetFileName(fileName),
				ExeDir = fileName,
				IsAdded = true
			};
			IsAddedModelHandler.ApplyIsAddedModel(isAddedModel);
			ManuallyAddedGamesItemsControl.Items.Add(isAddedModel);
			IsAddedModelHandler.RunAction();
		}
	}

	private void StartGMXButton_Click(object sender, RoutedEventArgs e)
	{
		StartGMXButton.IsEnabled = false;
		try
		{
			ProcessUtilsHelper.LaunchProcessString(Path.Combine(AppSettings.Stored.GetGMXInstallLocation(), "GameModeX.exe"));
		}
		catch (Exception exception)
		{
			AppLogger.Error("[GameModeX] StartGMXButton_Click failed to start GMX", exception);
		}
		finally
		{
			StartGMXButton.IsEnabled = true;
		}
	}

	private static void CleanupResources()
	{
		Process[] processesByName;
		try
		{
			processesByName = Process.GetProcessesByName("GameModeX");
		}
		catch (Exception exception)
		{
			AppLogger.Error("[GameModeX] Failed to find GMX before changing a hotkey", exception);
			return;
		}
		Process[] array = processesByName;
		foreach (Process process in array)
		{
			try
			{
				process.Kill();
			}
			catch (Exception exception2)
			{
				AppLogger.Error("[GameModeX] Failed to stop GMX before changing a hotkey", exception2);
			}
			finally
			{
				process.Dispose();
			}
		}
	}

	private async void DeleteGMXButton_Click(object sender, RoutedEventArgs e)
	{
		try
		{
			DeleteGMXButton.Content = LocalizationService.GetString("Deleting");
			DeleteGMXButton.IsEnabled = false;
			Process[] processesByName = Process.GetProcessesByName("GameModeX");
			if (ByteHelper.CreateBoolean2(processesByName))
			{
				processesByName.First().Kill();
			}
			await System.Threading.Tasks.Task.Delay(500);
			string path = Path.Combine(AppSettings.Stored.GetGMXInstallLocation(), "GameModeX.exe");
			if (File.Exists(path))
			{
				File.Delete(path);
			}
			AppSettings.Stored.SetGMXInstallLocation("NotInstalled");
			string path2 = Path.Combine(WmiQueryHelper7.GetText(), "Microsoft", "Windows", "Start Menu", "Programs", "Startup", "GameModeX.lnk");
			if (File.Exists(path2))
			{
				File.Delete(path2);
			}
			ProcessUtilsHelper.LaunchProcess3("reg delete \"HKCU\\SOFTWARE\\GameModeX\" /f");
			ProcessUtilsHelper.LaunchProcess3("reg delete \"HKCU\\SOFTWARE\\BoosterX\" /v \"GMXInstallLocation\" /f");
			ProcessUtilsHelper.LaunchProcess3("schtasks /Delete /TN \"GameModeX\" /F");
			DeleteGMXButton.Content = LocalizationService.GetString("Delete");
			DeleteGMXButton.IsEnabled = true;
			VisualUtils.TextChange(InstallingText, LocalizationService.GetString("InstallLocation"));
			await VisualUtils.GoDark(InstallAnimationStack2);
			await VisualUtils.GoVisible(InstallAnimationStack);
			_isEnabled = false;
			InstallButton.IsEnabled = true;
			InstallButton.Content = LocalizationService.GetString("install");
			ProgressBar.Value = 0.0;
			base.DataContext = (_gMXAddGameVMsModel = new GMXAddGameVMsModel(this));
			RunAction2();
		}
		catch (Exception exception)
		{
			AppLogger.Error("[GameModeX] DeleteGMXButton_Click failed during GMX uninstallation", exception);
		}
	}

	private async void BackButton_Click(object sender, RoutedEventArgs e)
	{
		try
		{
			if (GameAddGrid.Visibility != 0 && AppsAddGrid.Visibility != 0)
			{
				BoosterX.Core.NavigationService.GetInstance().Navigate<AppfeaturesPage>(BoosterX.Core.NavigationService.GetInstance().GetFrame(), flag: false);
				return;
			}
			await VisualUtils.GoDark(GameAddGrid);
			VisualUtils.MakeCollapsed(GameAddGrid);
			await VisualUtils.GoDark(AppsAddGrid);
			VisualUtils.MakeCollapsed(AppsAddGrid);
			VisualUtils.MakeVisible(MainMenuGrid);
			await VisualUtils.GoVisible(MainMenuGrid);
		}
		catch (Exception exception)
		{
			AppLogger.Error("[GameModeX] BackButton_Click failed during navigation", exception);
		}
	}

	private void GameDelayHK_PreviewTextInput(object sender, TextCompositionEventArgs e)
	{
		if (!Validate(e.Text) && GameDelayHK.Text.Length >= 3)
		{
			e.Handled = true;
		}
	}

	private bool Validate(string value)
	{
		int result;
		return int.TryParse(value, out result);
	}

	private void AnimateLayout()
	{
		DoubleAnimation doubleAnimation = new DoubleAnimation
		{
			Duration = TimeSpan.FromSeconds(2.0),
			To = 100.0,
			AccelerationRatio = 0.5,
			DecelerationRatio = 0.5
		};
		Timeline.SetDesiredFrameRate(doubleAnimation, 60);
		ProgressBar.BeginAnimation(RangeBase.ValueProperty, doubleAnimation);
	}
}
