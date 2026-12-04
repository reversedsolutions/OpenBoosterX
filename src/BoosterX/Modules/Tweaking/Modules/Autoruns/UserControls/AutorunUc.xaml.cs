using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using BoosterX.Core;
using BoosterX.UI;
using Microsoft.Win32;

namespace BoosterX.Modules.Tweaking.Modules.Autoruns.UserControls;

public sealed partial class AutorunUc : UserControl
{

	private bool _isEnabled;

	public AutorunUc()
	{
		InitializeComponent();
	}

	private void OnClick(object sender, RoutedEventArgs e)
	{
		AutorunVMService autorunVMService = (AutorunVMService)base.DataContext;
		switch (((AutorunVMService)base.DataContext).Type)
		{
		case FileMode.File:
			if (LicenseStateStore.IsProActive())
			{
				ProcessUtilsHelper.LaunchProcess6("explorer \"" + autorunVMService.ARPath + "\"");
			}
			break;
		case FileMode.Task:
			ProcessUtilsHelper.LaunchProcess6("control schedtasks");
			break;
		case FileMode.Registry:
		case FileMode.Service:
			ProcessUtilsHelper.LaunchProcess3("taskkill /F /IM regedit.exe");
			Registry.SetValue("HKEY_CURRENT_USER\\Software\\Microsoft\\Windows\\CurrentVersion\\Applets\\Regedit", "LastKey", autorunVMService.ARPath);
			ProcessUtilsHelper.LaunchProcess6("regedit");
			break;
		}
	}

	private void OnRoutedEvent(object sender, RoutedEventArgs e)
	{
		((AutorunVMService)base.DataContext).NewStatus = null;
	}

	private void OnClick_2(object sender, RoutedEventArgs e)
	{
		AutorunVMService autorunVMService = (AutorunVMService)base.DataContext;
		if (autorunVMService != null || !autorunVMService.Runs.IsNullOrEmptyOrLiteralNull())
		{
			string arguments = "/select, " + autorunVMService.Runs;
			Process.Start("explorer.exe", arguments);
		}
	}

	private void OnRoutedEvent2(object sender, RoutedEventArgs e)
	{
	}

	private void OnRoutedEvent3(object sender, RoutedEventArgs e)
	{
	}

}
