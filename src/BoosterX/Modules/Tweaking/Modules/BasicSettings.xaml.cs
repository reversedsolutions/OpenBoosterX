using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using BoosterX.Core;
using BoosterX.Modules.Common.Utils.UI;

namespace BoosterX.Modules.Tweaking.Modules;

public sealed partial class BasicSettings : Page
{

















	private bool _isEnabled;

	public BasicSettings()
	{
		InitializeComponent();
		PageHelper.ApplyPageAsync(this, UpdateButton, flag2: false);
		if (BackEndService.IsEnabled20)
		{
			RunAction();
		}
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
			AppLogger.Error("[BasicSettings] checkallbtn_Click failed to apply best settings", exception);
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
			AppLogger.Error("[BasicSettings] revertbtn_Click failed to apply default settings", exception);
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
			AppLogger.Error("[BasicSettings] sredbtn_Click failed to apply optimal settings", exception);
		}
	}

	private void RunAction()
	{
		UpdateAsync().ApplyTask(flag: false);
	}

	private async Task UpdateAsync()
	{
		LearnGrid.Visibility = Visibility.Visible;
		await Task.Delay(300);
		VisualUtils.MakeVisible(Tip1);
		await VisualUtils.GoVisible(Tip1, TimeSpan.FromSeconds(0.4));
		VisualUtils.MakeVisible(LearnOutline1);
		await VisualUtils.GoVisible(LearnOutline1, TimeSpan.FromSeconds(0.4));
	}

	private async void OnClick(object sender, RoutedEventArgs e)
	{
		try
		{
			BackEndService.IsEnabled20 = false;
			VisualUtils.GoDarkNoWait(LearnGrid);
			VisualUtils.MakeCollapsed(LearnGrid);
			await VisualUtils.GoDark(LearnOutline1);
			VisualUtils.MakeCollapsed(LearnOutline1);
			await VisualUtils.GoDark(LearnOutline2);
			VisualUtils.MakeCollapsed(LearnOutline2);
			VisualUtils.MakeCollapsed(LearnGrid);
		}
		catch (Exception exception)
		{
			AppLogger.Error("[BasicSettings] StopLearnButton_Click failed during learn mode stop operation", exception);
		}
	}

	private async void Tip1ContinueButton_Click(object sender, RoutedEventArgs e)
	{
		try
		{
			await VisualUtils.GoDark(LearnOutline1);
			VisualUtils.MakeCollapsed(LearnOutline1);
			await VisualUtils.GoDark(Tip1);
			VisualUtils.MakeCollapsed(Tip1);
			VisualUtils.MakeVisible(Tip2);
			await VisualUtils.GoVisible(Tip2, TimeSpan.FromSeconds(0.4));
			VisualUtils.MakeVisible(LearnOutline2);
			await VisualUtils.GoVisible(LearnOutline2, TimeSpan.FromSeconds(0.4));
		}
		catch (Exception exception)
		{
			AppLogger.Error("[BasicSettings] Tip1ContinueButton_Click failed during learn mode tip progression", exception);
		}
	}

	private async void Tip2ContinueButton_Click(object sender, RoutedEventArgs e)
	{
		try
		{
			BackEndService.IsEnabled20 = false;
			await VisualUtils.GoDark(LearnOutline2);
			VisualUtils.MakeCollapsed(LearnOutline2);
			await VisualUtils.GoDark(Tip2);
			VisualUtils.MakeCollapsed(Tip2);
			VisualUtils.MakeVisible(Tip3);
			await VisualUtils.GoVisible(Tip3, TimeSpan.FromSeconds(0.4));
		}
		catch (Exception exception)
		{
			AppLogger.Error("[BasicSettings] Tip2ContinueButton_Click failed during tip navigation", exception);
		}
	}

}
