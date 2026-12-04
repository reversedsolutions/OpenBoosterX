using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using BoosterX.Core;

namespace BoosterX.Modules.Tweaking.Modules;

public sealed partial class CustomizationPage : Page
{







	private bool _isEnabled;

	public CustomizationPage()
	{
		InitializeComponent();
		PageHelper.ApplyPageAsync(this, UpdateButton, flag2: false);
	}

	private void UpdateButton_Click(object sender, RoutedEventArgs e)
	{
		PageHelper.ApplyPageAsync(this, UpdateButton, flag2: true);
	}

	public async void checkallbtn_Click(object sender, RoutedEventArgs e)
	{
		try
		{
			await PageHelper.ApplyPageAsync2(this);
		}
		catch (Exception exception)
		{
			AppLogger.Error("[CustomizationPage] checkallbtn_Click failed to apply best settings", exception);
		}
	}

	private async void revertbtn_Click(object sender, RoutedEventArgs e)
	{
		try
		{
			await PageHelper.ApplyPageAsync3(this);
		}
		catch (Exception exception)
		{
			AppLogger.Error("[CustomizationPage] revertbtn_Click failed to apply default settings", exception);
		}
	}

	public async void sredbtn_Click(object sender, RoutedEventArgs e)
	{
		try
		{
			await PageHelper.ApplyPageAsync4(this);
		}
		catch (Exception exception)
		{
			AppLogger.Error("[CustomizationPage] sredbtn_Click failed to apply optimal settings", exception);
		}
	}

}
