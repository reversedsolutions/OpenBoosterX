using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using BoosterX.Core;

namespace BoosterX.Modules.AppFeatures.Modules.GameReadyX.Modules.RegistryChecker;

public sealed partial class RegistryCheckerUc : UserControl, IBoosterXService2
{
	private readonly RecommendationsModel _recommendationsModel = new RecommendationsModel();

	private bool _isEnabled;

	public RegistryCheckerUc()
	{
		InitializeComponent();
		base.DataContext = _recommendationsModel;
		base.Loaded += OnRoutedEvent;
		base.Loaded += OnRoutedEvent2;
		base.Unloaded += OnRoutedEvent3;
	}

	[SpecialName]
	public bool Validate()
	{
		return _recommendationsModel.HasProblem;
	}

	bool IBoosterXService2.Validate()
	{

		return this.Validate();
	}

	private async void OnRoutedEvent(object sender, RoutedEventArgs e)
	{
		try
		{
			await _recommendationsModel.ResetStateAsync();
		}
		catch (Exception exception)
		{
			AppLogger.Error("[GameReadyX] Registry analysis failed", exception);
		}
	}

	private void UpdateUi()
	{
		base.Dispatcher.BeginInvoke(new Action(RunAction));
	}

	private void OnRoutedEvent2(object sender, RoutedEventArgs e)
	{
		ClientConfigManifestService.GetInstance().Subscribe(UpdateUi);
	}

	private void OnRoutedEvent3(object sender, RoutedEventArgs e)
	{
		ClientConfigManifestService.GetInstance().Unsubscribe(UpdateUi);
	}

	private void RunAction()
	{
		if (base.IsLoaded)
		{
			OnRoutedEvent(this, new RoutedEventArgs());
		}
	}
}
