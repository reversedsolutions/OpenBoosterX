using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using BoosterX.Core;
using BoosterX.Modules.Common.Utils.UI;

namespace BoosterX.Modules.AppFeatures.Modules.Cs2.Views.AutoexecEditor;

public sealed partial class AutoexecEditor : Page
{
	private ProfilesModel _profilesModel = new ProfilesModel();

	private string _text;

	private List<CommandModel2> _list = new List<CommandModel2>();

	private List<CommandDto> _list2 = new List<CommandDto>();

	private List<CommandModel5> _list3 = new List<CommandModel5>();

	private List<CommandDto2> _list4 = new List<CommandDto2>();

	private static CoreItem25 _coreItem25 = new CoreItem25();







	private bool _isEnabled;

	public AutoexecEditor()
	{
		InitializeComponent();
		base.Loaded += OnRoutedEvent;
	}

	public string GetText()
	{
		return _text;
	}

	public void SetText(string value)
	{
		_text = value;
	}

	private void OnRoutedEvent(object sender, RoutedEventArgs e)
	{
		base.DataContext = _profilesModel;
		AEGenButton.IsChecked = true;
	}

	private void ConfigTextBox_KeyUp(object sender, KeyEventArgs e)
	{
		SaveButton.IsEnabled = ConfigTextBox.Text != GetText();
	}

	private void SaveButton_Click(object sender, RoutedEventArgs e)
	{
		try
		{
			FileStream fileStream = new FileStream(_profilesModel.SelectedProfile.Autoexec.FilePath, FileMode.Create, FileAccess.ReadWrite, FileShare.ReadWrite);
			try
			{
				StreamWriter streamWriter = new StreamWriter(fileStream);
				try
				{
					streamWriter.Write(ConfigTextBox.Text);
				}
				finally
				{
					((IDisposable)streamWriter).Dispose();
				}
			}
			finally
			{
				((IDisposable)fileStream).Dispose();
			}
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[AutoexecEditor] Failed to save autoexec config file during save operation", exception);
		}
		SaveButton.IsEnabled = false;
	}

	private async Task UpdateUiAsync()
	{
		try
		{
			await base.Dispatcher.Invoke((Func<Task>)UpdateAsync);
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("Failed to hide grids in autoexec editor", exception);
		}
		AutoexecGrid.Visibility = Visibility.Collapsed;
		RawEditGrid.Visibility = Visibility.Collapsed;
	}

	private async void AEGenButton_Checked(object sender, RoutedEventArgs e)
	{
		await UpdateUiAsync();
		VisualUtils.MakeVisible(AutoexecGrid);
		await VisualUtils.GoVisible(AutoexecGrid);
	}

	private async void OnChecked(object sender, RoutedEventArgs e)
	{
		await UpdateUiAsync();
		VisualUtils.MakeVisible(RawEditGrid);
		SaveButton.IsEnabled = false;
		try
		{
			SetText(File.ReadAllText(_profilesModel.SelectedProfile.Autoexec.FilePath));
			ConfigTextBox.Text = GetText();
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("Failed to load autoexec config for raw editing", exception);
		}
		await VisualUtils.GoVisible(RawEditGrid);
	}

	private void AddEntry()
	{
		if (_list2.Count == 0)
		{
			_list2 = _coreItem25.Compute<List<CommandDto>>("BoosterX.Resources.Data.Json.CSGOJsons.CsgoRunCvars.json");
		}
		foreach (CommandDto item in _list2)
		{
			_list.Add(new CommandModel2(item));
		}
	}

	private void AddEntry2()
	{
		if (_list4.Count == 0)
		{
			_list4 = _coreItem25.Compute<List<CommandDto2>>("BoosterX.Resources.Data.Json.CSGOJsons.CsgoSettingsCvars.json");
		}
		foreach (CommandDto2 item in _list4)
		{
			_list3.Add(new CommandModel5(item));
		}
	}

	private async Task UpdateAsync()
	{
		if (AutoexecGrid.Visibility == Visibility.Visible)
		{
			await VisualUtils.GoDark(AutoexecGrid);
		}
		if (RawEditGrid.Visibility == Visibility.Visible)
		{
			await VisualUtils.GoDark(RawEditGrid);
		}
	}
}
