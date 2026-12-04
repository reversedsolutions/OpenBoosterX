using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using BoosterX.Core;
using Microsoft.Win32;

namespace BoosterX.Modules.Tweaking.Modules.WinServices.UserControls;

public sealed partial class WinServiceUc : UserControl
{
	private WinServiceWrapperViewModelService _winServiceWrapperViewModelService;








	private bool _isEnabled;

	public WinServiceUc()
	{
		base.DataContextChanged += OnDependencyPropertyChanged;
		InitializeComponent();
	}

	public WinServiceWrapperViewModelService GetWinServiceWrapperViewModelService()
	{
		return _winServiceWrapperViewModelService;
	}

	public void SetWinServiceWrapperViewModelService(WinServiceWrapperViewModelService input)
	{
		_winServiceWrapperViewModelService = input;
	}

	private void OnDependencyPropertyChanged(object sender, DependencyPropertyChangedEventArgs e)
	{
		if (e.NewValue is WinServiceWrapperViewModelService winServiceWrapperViewModelService)
		{
			SetWinServiceWrapperViewModelService(winServiceWrapperViewModelService);
			RunAction();
		}
	}

	private void RunAction()
	{
		DescriptionBorder.Visibility = ((!GetWinServiceWrapperViewModelService().ShowDescription) ? Visibility.Collapsed : Visibility.Visible);
	}

	private void OnClick(object sender, RoutedEventArgs e)
	{
		GetWinServiceWrapperViewModelService().ShowChildList = !GetWinServiceWrapperViewModelService().ShowChildList;
		e.Handled = true;
	}

	private void OnClick_2(object sender, RoutedEventArgs e)
	{
		ProcessUtilsHelper.LaunchProcess3("taskkill /F /IM regedit.exe");
		Registry.SetValue("HKEY_CURRENT_USER\\Software\\Microsoft\\Windows\\CurrentVersion\\Applets\\Regedit", "LastKey", "HKEY_LOCAL_MACHINE\\SYSTEM\\CurrentControlSet\\Services\\" + GetWinServiceWrapperViewModelService().ServiceName);
		ProcessUtilsHelper.LaunchProcess6("regedit");
	}

	private void OnClick_3(object sender, RoutedEventArgs e)
	{
		GetWinServiceWrapperViewModelService().IsUserChecked = false;
	}

	private void OnPreviewMouseDown(object sender, MouseButtonEventArgs e)
	{
		GetWinServiceWrapperViewModelService().IsUserChecked = true;
	}

	private void ChildGridForSizeAlignment_SizeChanged(object sender, SizeChangedEventArgs e)
	{
		if (ChildGridForSizeAlignment.ActualWidth >= 900.0)
		{
			Grid.SetColumn(StartupAndStatusStackPanel, 1);
			Grid.SetColumnSpan(StartupAndStatusStackPanel, 1);
			Grid.SetRow(StartupAndStatusStackPanel, 0);
		}
		else
		{
			Grid.SetColumn(StartupAndStatusStackPanel, 0);
			Grid.SetColumnSpan(StartupAndStatusStackPanel, 3);
			Grid.SetRow(StartupAndStatusStackPanel, 1);
		}
	}

	private void NameCheckBox_Checked(object sender, RoutedEventArgs e)
	{
		GetWinServiceWrapperViewModelService().ShowDescription = !GetWinServiceWrapperViewModelService().ShowDescription;
		RunAction();
		e.Handled = true;
	}

}
