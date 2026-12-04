using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using BoosterX.Core;

namespace BoosterX.Modules.Tweaking.Modules.Bios;

public sealed partial class BiosTweakingPage : Page
{
	private readonly BiostweakingViewModel _biostweakingViewModel;

	private bool _isEnabled;






	private bool _isEnabled2;

	public BiosTweakingPage()
	{
		InitializeComponent();
		base.DataContext = (_biostweakingViewModel = new BiostweakingViewModel());
		base.Loaded += OnRoutedEvent;
	}

	internal static async Task UpdateAsync()
	{
		if (await BoosterX.Core.NavigationService.GetInstance().UpdateUiAsync(typeof(BiosTweakingPage)) is BiostweakingViewModel biostweakingViewModel)
		{
			await biostweakingViewModel.ReloadAsync();
		}
	}

	private async void OnRoutedEvent(object sender, RoutedEventArgs e)
	{
		if (!_isEnabled)
		{
			_isEnabled = true;
			await _biostweakingViewModel.ReloadAsync();
		}
	}

	private void ValueComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		if (!(sender is ComboBox comboBox) || !comboBox.IsLoaded || (e.RemovedItems.Count == 0 && e.AddedItems.Count == 1))
		{
			return;
		}
		string value = comboBox.Tag as string;
		if (!string.IsNullOrWhiteSpace(value))
		{
			if (comboBox.SelectedItem is string text && !string.IsNullOrWhiteSpace(text))
			{
				_biostweakingViewModel.RunActionString(value, text);
			}
			else
			{
				_biostweakingViewModel.RunAction2(value);
			}
		}
	}

}
