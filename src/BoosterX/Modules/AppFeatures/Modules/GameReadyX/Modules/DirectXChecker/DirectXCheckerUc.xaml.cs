using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using BoosterX.Core;

namespace BoosterX.Modules.AppFeatures.Modules.GameReadyX.Modules.DirectXChecker;

public sealed partial class DirectXCheckerUc : UserControl, IBoosterXService2
{
	private PackagesModel4 _packagesModel4;

	private bool _isEnabled;

	private bool _flag;

	private bool _isEnabled2;

	public DirectXCheckerUc()
	{
		InitializeComponent();
		base.Loaded += DirectXCheckerUC_Loaded;
		base.Unloaded += OnRoutedEvent;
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

	private async void DirectXCheckerUC_Loaded(object sender, RoutedEventArgs e)
	{
		try
		{
			if (_packagesModel4 == null)
			{
				_packagesModel4 = new PackagesModel4();
				base.DataContext = _packagesModel4;
			}
			_packagesModel4.PropertyChanged -= OnPropertyChanged;
			_packagesModel4.PropertyChanged += OnPropertyChanged;
			RunAction(_packagesModel4.HasProblem);
			try
			{
				if (_isEnabled)
				{
					await _packagesModel4.ResetStateAsync();
					return;
				}
				await _packagesModel4.UpdateAsync3();
				_isEnabled = true;
			}
			catch
			{
			}
		}
		catch (Exception exception)
		{
			AppLogger.Error("[DirectXCheckerUC] DirectXCheckerUC_Loaded failed during control initialization", exception);
		}
	}

	private void OnRoutedEvent(object sender, RoutedEventArgs e)
	{
		if (_packagesModel4 != null)
		{
			_packagesModel4.PropertyChanged -= OnPropertyChanged;
		}
	}

	private void OnPropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "HasProblem")
		{
			RunAction(_packagesModel4.HasProblem);
		}
	}

	private void RunAction(bool enabled)
	{
		SetFlag(enabled);
		AttentionNeededPanel.Visibility = ((!enabled) ? Visibility.Collapsed : Visibility.Visible);
		AllGoodPanel.Visibility = (enabled ? Visibility.Collapsed : Visibility.Visible);
	}

}
