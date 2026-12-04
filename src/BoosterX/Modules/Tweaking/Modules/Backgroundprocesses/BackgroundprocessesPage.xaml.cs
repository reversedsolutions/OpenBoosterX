using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using BoosterX.Core;

namespace BoosterX.Modules.Tweaking.Modules.Backgroundprocesses;

public sealed partial class BackgroundprocessesPage : Page
{
	private readonly TweakingStateViewModel4 _tweakingStateViewModel4 = new TweakingStateViewModel4();






















	private bool _isEnabled;

	public BackgroundprocessesPage()
	{
		InitializeComponent();
		base.DataContext = _tweakingStateViewModel4;
		base.Loaded += OnRoutedEvent;
		base.Unloaded += OnRoutedEvent2;
	}

	private void OnRoutedEvent(object sender, RoutedEventArgs e)
	{
		TweakingModeControllerService.GetInstance().Subscribe(RunAction);
		_tweakingStateViewModel4.CleanupResourcesAsync().ApplyTask(flag: false);
		UpdateAsync(enabled: false).ApplyTask(flag: false);
	}

	private void OnRoutedEvent2(object sender, RoutedEventArgs e)
	{
		TweakingModeControllerService.GetInstance().Unsubscribe(RunAction);
		_tweakingStateViewModel4.CancelOperation();
	}

	private void RunAction()
	{
		_tweakingStateViewModel4.CleanupResourcesAsync().ApplyTask(flag: false);
	}

	private void RefreshButton_Click(object sender, RoutedEventArgs e)
	{
		UpdateAsync(enabled: true).ApplyTask(flag: false);
	}

	private void DefaultButton_Click(object sender, RoutedEventArgs e)
	{
		_tweakingStateViewModel4.CleanupResources();
	}

	private void SortingCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		if (base.IsLoaded && sender is ComboBox comboBox && comboBox.SelectedItem is ComboBoxItem comboBoxItem)
		{
			SortMode sortMode = comboBoxItem.Name switch
			{
				"SortingComboItemMemory" => (SortMode)3, 
				"SortingComboItemBackground" => (SortMode)1, 
				"SortingComboItemName" => (SortMode)0, 
				_ => (SortMode)2, 
			};
			_tweakingStateViewModel4.ApplySortModeAsync(sortMode).ApplyTask(flag: false);
		}
	}

	private void ProcessesTab_Checked(object sender, RoutedEventArgs e)
	{
		if (base.IsLoaded)
		{
			_tweakingStateViewModel4.ApplyTweakingStateKind3((TweakingStateKind3)0);
		}
	}

	private void ServicesTab_Checked(object sender, RoutedEventArgs e)
	{
		if (base.IsLoaded)
		{
			_tweakingStateViewModel4.ApplyTweakingStateKind3((TweakingStateKind3)1);
		}
	}

	private void ServiceSortingCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		if (base.IsLoaded && sender is ComboBox comboBox && comboBox.SelectedItem is ComboBoxItem comboBoxItem)
		{
			TweakingStateKind2 tweakingStateKind = ((comboBoxItem.Name == "ServiceSortingComboItemMemory") ? ((TweakingStateKind2)1) : ((TweakingStateKind2)0));
			TweakingStateKind2 tweakingStateKind2 = tweakingStateKind;
			_tweakingStateViewModel4.ApplyTweakingStateKind2(tweakingStateKind2);
		}
	}

	private void OnSelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		if (base.IsLoaded && sender is ComboBox comboBox && comboBox.SelectedItem is ComboBoxItem comboBoxItem)
		{
			_tweakingStateViewModel4.ApplyTweakingStateKind((comboBoxItem.Name == "ServiceScopeComboItemAll") ? ((TweakingStateKind)1) : ((TweakingStateKind)0));
		}
	}

	private void OnSelectionChanged_2(object sender, SelectionChangedEventArgs e)
	{
		if (base.IsLoaded && sender is ComboBox comboBox && comboBox.SelectedItem is ComboBoxItem comboBoxItem)
		{
			_tweakingStateViewModel4.CleanupResourcesBoolean(comboBoxItem.Name != "ServiceNameComboItemReal");
		}
	}

	private async Task UpdateAsync(bool enabled)
	{
		try
		{
			RefreshButton.IsEnabled = false;
			DefaultButton.IsEnabled = false;
			await (enabled ? _tweakingStateViewModel4.RefreshAsync() : _tweakingStateViewModel4.UpdateAsync4());
		}
		finally
		{
			RefreshButton.IsEnabled = true;
			DefaultButton.IsEnabled = true;
		}
	}

}
