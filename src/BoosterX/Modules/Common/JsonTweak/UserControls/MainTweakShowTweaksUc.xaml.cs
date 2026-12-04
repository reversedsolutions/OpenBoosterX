using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using BoosterX.Core;
using Microsoft.Win32;

namespace BoosterX.Modules.Common.JsonTweak.UserControls;

public sealed partial class MainTweakShowTweaksUc : UserControl
{
	private CancellationTokenSource _cts;

	private CurrentValueTextModel _currentValueTextModel;






	private bool _isEnabled;

	public MainTweakShowTweaksUc()
	{
		InitializeComponent();
		base.Loaded += OnRoutedEvent;
		base.Unloaded += OnRoutedEvent2;
		base.DataContextChanged += OnDependencyPropertyChanged;
	}

	private void ReadOnlyDetails_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
	{
		RunAction();
	}

	private void RunAction()
	{
		CurrentValueTextModel currentValueTextModel = ((!base.IsLoaded || !ReadOnlyDetails.IsVisible) ? null : (base.DataContext as CurrentValueTextModel));
		if (currentValueTextModel != _currentValueTextModel)
		{
			CancelOperation();
			if (currentValueTextModel != null)
			{
				_currentValueTextModel = currentValueTextModel;
				_cts = new CancellationTokenSource();
				CleanupResourcesAsync(currentValueTextModel, _cts).ApplyTask(flag: false);
			}
		}
	}

	private async Task CleanupResourcesAsync(CurrentValueTextModel currentValueTextModel, CancellationTokenSource cancellationTokenSource)
	{
		try
		{
			await currentValueTextModel.RunSynchronizedAsync(cancellationTokenSource.Token);
		}
		finally
		{
			if (_cts == cancellationTokenSource)
			{
				_cts = null;
			}
			cancellationTokenSource.Dispose();
		}
	}

	private void CancelOperation()
	{
		_cts?.Cancel();
		_cts = null;
		_currentValueTextModel?.RunAction2();
		_currentValueTextModel = null;
	}

	private void OnClick(object sender, RoutedEventArgs e)
	{
		CurrentValueTextModel currentValueTextModel = (CurrentValueTextModel)base.DataContext;
		if (!currentValueTextModel.Validate2())
		{
			return;
		}
		TweakTypeDto tweakType = currentValueTextModel._tweakType;
		if (!(tweakType.TweakType == "REG") && !(tweakType.TweakType == "REG_SZ") && !(tweakType.TweakType == "REG_BINARY") && !(tweakType.TweakType == "REG_EXPAND_SZ") && !(tweakType.TweakType == "REG_MULTI_SZ"))
		{
			if (tweakType.TweakType == "BAT")
			{
				ProcessUtilsHelper.LaunchProcess6("cmd");
			}
			else if (tweakType.TweakType == "TASK")
			{
				ProcessUtilsHelper.LaunchProcess6("control schedtasks");
			}
			else if (tweakType.TweakType == "DEVICE")
			{
				ProcessUtilsHelper.LaunchProcess6("devmgmt.msc");
			}
			else if (tweakType.TweakType == "WEVTUTIL")
			{
				ProcessUtilsHelper.LaunchProcess6("eventvwr.msc");
			}
		}
		else
		{
			ProcessUtilsHelper.LaunchProcess3("taskkill /F /IM regedit.exe");
			Registry.SetValue("HKEY_CURRENT_USER\\Software\\Microsoft\\Windows\\CurrentVersion\\Applets\\Regedit", "LastKey", tweakType.Path);
			ProcessUtilsHelper.LaunchProcess6("regedit");
		}
	}

	private void OnRoutedEvent(object sender, RoutedEventArgs e)
	{
		RunAction();
	}

	private void OnRoutedEvent2(object sender, RoutedEventArgs e)
	{
		CancelOperation();
	}

	private void OnDependencyPropertyChanged(object sender, DependencyPropertyChangedEventArgs e)
	{
		RunAction();
	}
}
