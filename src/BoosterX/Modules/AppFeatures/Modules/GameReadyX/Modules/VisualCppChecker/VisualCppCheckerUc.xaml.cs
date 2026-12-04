using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using BoosterX.Core;

namespace BoosterX.Modules.AppFeatures.Modules.GameReadyX.Modules.VisualCppChecker;

public sealed partial class VisualCppCheckerUc : UserControl, IBoosterXService2
{
	private PackagesModel _packagesModel;

	private bool _isEnabled;

	private bool _flag;

	private bool _isEnabled2;

	public VisualCppCheckerUc()
	{
		InitializeComponent();
		base.Loaded += OnRoutedEvent;
		base.Unloaded += OnRoutedEvent2;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool Validate()
	{
		return _flag;
	}

	bool IBoosterXService2.Validate()
	{

		return this.Validate();
	}

	private void SetFlag(bool enabled)
	{
		_flag = enabled;
	}

	private async void OnRoutedEvent(object sender, RoutedEventArgs e)
	{
		if (_packagesModel == null)
		{
			_packagesModel = new PackagesModel();
			base.DataContext = _packagesModel;
		}
		_packagesModel.PropertyChanged -= OnPropertyChanged;
		_packagesModel.PropertyChanged += OnPropertyChanged;
		RunAction(_packagesModel.HasProblem);
		try
		{
			if (_isEnabled)
			{
				await _packagesModel.ResetStateAsync();
				return;
			}
			await _packagesModel.UpdateAsync3();
			_isEnabled = true;
		}
		catch
		{
		}
	}

	private void OnRoutedEvent2(object sender, RoutedEventArgs e)
	{
		if (_packagesModel != null)
		{
			_packagesModel.PropertyChanged -= OnPropertyChanged;
		}
	}

	private void OnPropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "HasProblem")
		{
			RunAction(_packagesModel.HasProblem);
		}
	}

	private void RunAction(bool enabled)
	{
		SetFlag(enabled);
		AttentionNeededPanel.Visibility = ((!enabled) ? Visibility.Collapsed : Visibility.Visible);
		AllGoodPanel.Visibility = (enabled ? Visibility.Collapsed : Visibility.Visible);
	}

}
