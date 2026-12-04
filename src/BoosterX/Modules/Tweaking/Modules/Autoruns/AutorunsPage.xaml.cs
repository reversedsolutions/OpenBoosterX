using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media.Animation;
using System.Windows.Threading;
using BoosterX.Core;
using BoosterX.Modules.AppFeatures.Modules.StoreX;
using BoosterX.Modules.Common.Utils.UI;
using BoosterX.UI;
using Microsoft.Win32;
using PIManagerX;

namespace BoosterX.Modules.Tweaking.Modules.Autoruns;

public sealed partial class AutorunsPage : Page
{
	private readonly DispatcherTimer _timer;

	private string _text = string.Empty;

	private bool _isEnabled = true;















	private bool _isEnabled2;

	public AutorunsPage()
	{
		InitializeComponent();
		_timer = new DispatcherTimer
		{
			Interval = TimeSpan.FromMilliseconds(500.0)
		};
		_timer.Tick += OnTick;
		RunAction(enabled: false);
	}

	private void RunAction(bool enabled)
	{
		UpdateAsync(enabled).ApplyTask(flag: false);
	}

	private async Task UpdateAsync(bool enabled)
	{
		await VisualUtils.GoDark(MainScrollViewver);
		RefreshButton.IsEnabled = false;
		base.DataContext = null;
		base.DataContext = AutoRunsControllerService.ResolveAllAutorunsItem(enabled);
		await AutoRunsControllerService.UpdateAsync();
		CleanupResources(_text);
		RefreshButton.IsEnabled = true;
		await VisualUtils.GoVisible(MainScrollViewver);
	}

	private void OnTick(object sender, EventArgs e)
	{
		_timer.Stop();
		CleanupResources(_text);
	}

	private void SearchTextBox_GotFocus(object sender, RoutedEventArgs e)
	{
		if (SearchTextBox.Text == LocalizationService.GetString("Search"))
		{
			SearchTextBox.Text = string.Empty;
		}
	}

	private void SearchTextBox_LostFocus(object sender, RoutedEventArgs e)
	{
		if (SearchTextBox.Text == string.Empty)
		{
			SearchTextBox.Text = LocalizationService.GetString("Search");
		}
	}

	private void SearchTextBox_TextChanged(object sender, TextChangedEventArgs e)
	{
		if (ClearSearchButton != null)
		{
			bool flag = !string.IsNullOrWhiteSpace(SearchTextBox.Text) && SearchTextBox.Text != LocalizationService.GetString("Search");
			ClearSearchButton.IsHitTestVisible = flag;
			ClearSearchButton.BeginAnimation(UIElement.OpacityProperty, new DoubleAnimation
			{
				To = (flag ? 1 : 0),
				Duration = TimeSpan.FromMilliseconds(200.0),
				EasingFunction = new CircleEase
				{
					EasingMode = ((!flag) ? EasingMode.EaseOut : EasingMode.EaseIn)
				}
			});
		}
	}

	private void SearchTextBox_KeyUp(object sender, KeyEventArgs e)
	{
		if (e.Key == Key.Escape)
		{
			RunAction2();
			return;
		}
		_text = SearchTextBox.Text;
		AllRadioButton.IsChecked = true;
		_timer.Stop();
		_timer.Start();
	}

	private void ClearSearchButton_Click(object sender, RoutedEventArgs e)
	{
		RunAction2();
	}

	private void RunAction2()
	{
		_timer.Stop();
		_text = string.Empty;
		SearchTextBox.Text = LocalizationService.GetString("Search");
		CleanupResources(string.Empty);
	}

	private void CleanupResources(string value)
	{
		if (!(base.DataContext is AutoRunsControllerService.AllAutorunsItem allAutorunsItem))
		{
			return;
		}
		string text;
		if (value != null)
		{
			text = value.Trim();
			if (text != null)
			{
				goto IL_0025;
			}
		}
		text = string.Empty;
		goto IL_0025;
		IL_0025:
		string text2 = text;
		foreach (AutorunVMService allAutorun in allAutorunsItem.AllAutoruns)
		{
			bool flag = string.IsNullOrEmpty(text2) || Validate(allAutorun.Name, text2) || Validate(allAutorun.NameClean, text2) || Validate(allAutorun.ARPath, text2) || Validate(allAutorun.Description, text2) || Validate(allAutorun.Runs, text2) || Validate(allAutorun.Type.ToString(), text2);
			allAutorun.SearchVisibility = ((!flag) ? Visibility.Collapsed : Visibility.Visible);
		}
		allAutorunsItem.RunAction2();
	}

	private static bool IsValidAutorunVMService(AutorunVMService autorunVMService)
	{
		return autorunVMService.SearchVisibility == Visibility.Visible;
	}

	private static bool Validate(string value, string text)
	{
		if (value == null)
		{
			return false;
		}
		return value.IndexOf(text, StringComparison.OrdinalIgnoreCase) >= 0;
	}

	private void RefreshButton_Click(object sender, RoutedEventArgs e)
	{
		RunAction(enabled: true);
	}

	private async void EnableAllButton_Click(object sender, RoutedEventArgs e)
	{
		try
		{
			await AutoRunsControllerService.CleanupResourcesAsync();
		}
		catch (Exception exception)
		{
			AppLogger.Error("[AutoRunsPage] EnableAllButton_Click failed during autoruns enable all operation", exception);
		}
	}

	public async void OptimalButton_Click(object sender, RoutedEventArgs e)
	{
		try
		{
			if (LicenseStateStore.IsProActive())
			{
				await AutoRunsControllerService.CleanupResourcesAsync2();
			}
		}
		catch (Exception exception)
		{
			AppLogger.Error("[AutoRunsPage] OptimalButton_Click failed during autoruns optimal configuration apply", exception);
		}
	}

	private async void DisableAllButton_Click(object sender, RoutedEventArgs e)
	{
		try
		{
			await AutoRunsControllerService.CleanupResourcesAsync3();
		}
		catch (Exception exception)
		{
			AppLogger.Error("[AutoRunsPage] DisableAllButton_Click failed during autoruns disable all operation", exception);
		}
	}

	private void AllRadioButton_Checked(object sender, RoutedEventArgs e)
	{
		if (_isEnabled)
		{
			_isEnabled = false;
			return;
		}
		BoosterX.UI.FileMode? fileMode = null;
		if (sender is FrameworkElement frameworkElement && frameworkElement.Tag is string value && Enum.TryParse<BoosterX.UI.FileMode>(value, out var result))
		{
			fileMode = result;
		}
		ApplyFileMode(fileMode);
	}

	private void ApplyFileMode(BoosterX.UI.FileMode? fileMode)
	{
		if (base.DataContext is AutoRunsControllerService.AllAutorunsItem allAutorunsItem)
		{
			allAutorunsItem.ApplyFileMode(fileMode);
		}
	}

	private void MainScrollViewver_Drop(object sender, DragEventArgs e)
	{
		if (!e.Data.GetDataPresent(DataFormats.FileDrop))
		{
			return;
		}
		string[] array = (string[])e.Data.GetData(DataFormats.FileDrop);
		foreach (string text in array)
		{
			string[] array2 = text.Split('\\');
			string text2 = array2[array2.Length - 1];
			if (!text2.EndsWith("lnk") && !text2.EndsWith("url"))
			{
				PManagerX.IShellLink obj = (PManagerX.IShellLink)new PManagerX.ShellLink();
				obj.SetDescription("Created by BoosterX");
				obj.SetPath(text);
				PManagerX.IPersistFile persistFile = (PManagerX.IPersistFile)obj;
				string[] array3 = text2.Split('.');
				persistFile.Save(Path.Combine(DisabledDevicesService.Text3 + "\\Microsoft\\Windows\\Start Menu\\Programs\\Startup\\", array3[0] + ".lnk"), fRemember: false);
			}
			else
			{
				File.Copy(text, DisabledDevicesService.Text3 + "\\Microsoft\\Windows\\Start Menu\\Programs\\Startup\\" + text2, overwrite: true);
			}
		}
		RefreshButton_Click(sender, e);
	}

	private void AddAutorunButton_Click(object sender, RoutedEventArgs e)
	{
		OpenFileDialog openFileDialog = new OpenFileDialog
		{
			Multiselect = true,
			Filter = "All files (*.*)|*.*",
			InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
			Title = LocalizationService.GetString("ChooseFile")
		};
		if (openFileDialog.ShowDialog().GetValueOrDefault())
		{
			string[] fileNames = openFileDialog.FileNames;
			foreach (string text in fileNames)
			{
				string[] array = text.Split('\\');
				string text2 = array[array.Length - 1];
				if (!text2.EndsWith("lnk") && !text2.EndsWith("url"))
				{
					PManagerX.IShellLink obj = (PManagerX.IShellLink)new PManagerX.ShellLink();
					obj.SetDescription("Created by BoosterX");
					obj.SetPath(text);
					PManagerX.IPersistFile persistFile = (PManagerX.IPersistFile)obj;
					string[] array2 = text2.Split('.');
					persistFile.Save(Path.Combine(DisabledDevicesService.Text3 + "\\Microsoft\\Windows\\Start Menu\\Programs\\Startup\\", array2[0] + ".lnk"), fRemember: false);
				}
				else
				{
					File.Copy(text, DisabledDevicesService.Text3 + "\\Microsoft\\Windows\\Start Menu\\Programs\\Startup\\" + text2, overwrite: true);
				}
			}
		}
		RefreshButton_Click(sender, e);
	}

}
