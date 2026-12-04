using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using BoosterX.Modules.Tweaking.Modules.Nvidia;

namespace BoosterX.Modules.Backup.UserControls;

public sealed partial class HistoryelementUc : UserControl
{




	private bool _isEnabled;

	public HistoryelementUc()
	{
		InitializeComponent();
		base.Loaded += OnRoutedEvent;
		base.DataContextChanged += OnDependencyPropertyChanged;
	}

	private void OnRoutedEvent(object sender, RoutedEventArgs e)
	{
		RunAction();
	}

	private void OnDependencyPropertyChanged(object sender, DependencyPropertyChangedEventArgs e)
	{
		RunAction();
	}

	private void RunAction()
	{
		if (base.IsLoaded && base.DataContext is HistoryService historyService)
		{
			historyService.RunAction3();
		}
	}

}
