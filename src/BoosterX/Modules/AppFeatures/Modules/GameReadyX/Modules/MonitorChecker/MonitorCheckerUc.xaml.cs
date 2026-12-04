using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using BoosterX.Core;
using PIManagerX;

namespace BoosterX.Modules.AppFeatures.Modules.GameReadyX.Modules.MonitorChecker;

public sealed partial class MonitorCheckerUc : UserControl, IBoosterXService2
{
	private bool _flag;

	private bool _isEnabled;

	public MonitorCheckerUc()
	{
		InitializeComponent();
		base.Loaded += OnRoutedEvent;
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

	public void SetFlag(bool enabled)
	{
		_flag = enabled;
	}

	public void RunAction()
	{
		List<MonitorNameModel> list = PManagerX.GetMonitors().Select(CreateMonitorNameModel).ToList();
		MonitorsItemsControl.ItemsSource = list;
		SetFlag(list.Any((MonitorNameModel monitorNameMod3) => monitorNameMod3.HasProblem));
		AllGoodPanel.Visibility = (Validate() ? Visibility.Collapsed : Visibility.Visible);
		AttentionNeededPanel.Visibility = ((!Validate()) ? Visibility.Collapsed : Visibility.Visible);
	}

	private void OnRoutedEvent(object sender, RoutedEventArgs e)
	{
		RunAction();
	}

	private MonitorNameModel CreateMonitorNameModel(PManagerX.MonitorModel monitorModel, int count)
	{
		return new MonitorNameModel(monitorModel, count + 1, this);
	}
}
