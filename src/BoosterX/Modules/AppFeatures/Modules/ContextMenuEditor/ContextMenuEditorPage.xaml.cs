using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using BoosterX.Core;

namespace BoosterX.Modules.AppFeatures.Modules.ContextMenuEditor;

public sealed partial class ContextMenuEditorPage : Page
{
	private readonly ContextMenuEditorViewModel _contextMenuEditorViewModel;

	private bool _isEnabled;




	private bool _isEnabled2;

	public ContextMenuEditorPage()
	{
		InitializeComponent();
		base.DataContext = (_contextMenuEditorViewModel = new ContextMenuEditorViewModel());
	}

	private async void OnLoaded(object sender, RoutedEventArgs e)
	{
		if (!_isEnabled)
		{
			_isEnabled = true;
			await _contextMenuEditorViewModel.UpdateAsync3();
		}
	}

	private void BackButton_Click(object sender, RoutedEventArgs e)
	{
		BoosterX.Core.NavigationService.GetInstance().Navigate<AppfeaturesPage>(BoosterX.Core.NavigationService.GetInstance().GetFrame(), flag: false);
	}

}
