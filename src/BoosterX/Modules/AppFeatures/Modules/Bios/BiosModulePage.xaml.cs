using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using BoosterX.Core;
using Microsoft.Win32;

namespace BoosterX.Modules.AppFeatures.Modules.Bios;

public sealed partial class BiosModulePage : Page
{
	private readonly BiosService2 _biosService2;

	private bool _isEnabled;









	private bool _isEnabled2;

	public BiosModulePage()
	{
		InitializeComponent();
		base.DataContext = (_biosService2 = BiosServiceHelper2.GetBiosService2());
		base.Loaded += OnRoutedEvent;
	}

	private async void OnRoutedEvent(object sender, RoutedEventArgs e)
	{
		RunAction();
		if (!_isEnabled)
		{
			_isEnabled = true;
			await _biosService2.UpdateAsync3();
		}
	}

	private void OnSelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		if (sender is ComboBox comboBox && comboBox.IsLoaded && comboBox.IsDropDownOpen)
		{
			string value = comboBox.Tag as string;
			if (!string.IsNullOrWhiteSpace(value))
			{
				string text = comboBox.SelectedItem as string;
				_biosService2.RemoveEntry(value, text);
			}
		}
	}

	private void OnLostFocus(object sender, RoutedEventArgs e)
	{
		if (sender is TextBox textBox)
		{
			string value = textBox.Tag as string;
			if (!string.IsNullOrWhiteSpace(value))
			{
				string text = textBox.Text?.Trim();
				_biosService2.RemoveEntry(value, text);
			}
		}
	}

	private void OnRoutedEvent2(object sender, RoutedEventArgs e)
	{
		if (sender is TextBox textBox && Matches(textBox.Text))
		{
			textBox.Clear();
		}
	}

	private void OnKeyEvent(object sender, KeyEventArgs e)
	{
		if (e != null && e.Key == Key.Escape && sender is TextBox textBox)
		{
			textBox.Clear();
			Keyboard.ClearFocus();
		}
	}

	private void OnRoutedEvent3(object sender, RoutedEventArgs e)
	{
		if (sender is TextBox textBox && string.IsNullOrWhiteSpace(textBox.Text))
		{
			textBox.Text = GetText2();
		}
	}

	private void BackButton_Click(object sender, RoutedEventArgs e)
	{
		BoosterX.Core.NavigationService.GetInstance().Navigate<AppfeaturesPage>(BoosterX.Core.NavigationService.GetInstance().GetFrame(), flag: false);
	}

	private async void ImportButton_Click(object sender, RoutedEventArgs e)
	{
		OpenFileDialog openFileDialog = new OpenFileDialog
		{
			Title = LocalizationService.GetString("BiosDialogSelectFile"),
			Filter = LocalizationService.GetString("BiosDialogTextFileFilter"),
			InitialDirectory = GetText(),
			CheckFileExists = true,
			CheckPathExists = true,
			Multiselect = false
		};
		if (openFileDialog.ShowDialog().GetValueOrDefault())
		{
			if (_biosService2.IsEditorMode)
			{
				await _biosService2.UpdateAsync5(openFileDialog.FileName);
			}
			else
			{
				await _biosService2.ResetStateAsync(openFileDialog.FileName);
			}
		}
	}

	private async void ImportFirmwareButton_Click(object sender, RoutedEventArgs e)
	{
		OpenFileDialog openFileDialog = new OpenFileDialog
		{
			Title = LocalizationService.GetString("BiosSchemaDialogTitle"),
			Filter = LocalizationService.GetString("BiosSchemaDialogFilter"),
			InitialDirectory = GetText(),
			CheckFileExists = true,
			CheckPathExists = true,
			Multiselect = false
		};
		if (openFileDialog.ShowDialog().GetValueOrDefault())
		{
			await _biosService2.UpdateAsyncString(openFileDialog.FileName);
		}
	}

	private async void ExportButton_Click(object sender, RoutedEventArgs e)
	{
		SaveFileDialog saveFileDialog = new SaveFileDialog
		{
			Title = LocalizationService.GetString("BiosDialogSaveExport"),
			Filter = LocalizationService.GetString("BiosDialogTextFileFilter"),
			InitialDirectory = GetText(),
			FileName = "bios-export.txt",
			DefaultExt = ".txt",
			AddExtension = true,
			OverwritePrompt = true
		};
		if (saveFileDialog.ShowDialog().GetValueOrDefault())
		{
			await _biosService2.UpdateAsync4(saveFileDialog.FileName);
		}
	}

	private async void EditorSaveButton_Click(object sender, RoutedEventArgs e)
	{
		SaveFileDialog saveFileDialog = new SaveFileDialog
		{
			Title = LocalizationService.GetString("BiosDialogSaveFile"),
			Filter = LocalizationService.GetString("BiosDialogTextFileFilter"),
			InitialDirectory = GetText(),
			FileName = "bios-import.txt",
			DefaultExt = ".txt",
			AddExtension = true,
			OverwritePrompt = true
		};
		if (saveFileDialog.ShowDialog().GetValueOrDefault())
		{
			await _biosService2.UpdateAsync6(saveFileDialog.FileName);
		}
	}

	private static string GetText()
	{
		string baseDirectory = AppDomain.CurrentDomain.BaseDirectory;
		if (!string.IsNullOrWhiteSpace(baseDirectory) && Directory.Exists(baseDirectory))
		{
			return baseDirectory;
		}
		return Environment.CurrentDirectory;
	}

	private static string GetText2()
	{
		return LocalizationService.GetString("Search");
	}

	private void RunAction()
	{
		if (string.IsNullOrWhiteSpace(_biosService2.SearchQuery))
		{
			_biosService2.SearchQuery = GetText2();
		}
	}

	private static bool Matches(string value)
	{
		if (!string.IsNullOrWhiteSpace(value) && !string.IsNullOrWhiteSpace(GetText2()))
		{
			return string.Equals(value.Trim(), GetText2().Trim(), StringComparison.OrdinalIgnoreCase);
		}
		return false;
	}

}
