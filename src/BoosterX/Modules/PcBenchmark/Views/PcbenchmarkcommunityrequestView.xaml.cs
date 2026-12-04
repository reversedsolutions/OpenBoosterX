using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using BoosterX.Core;

namespace BoosterX.Modules.PcBenchmark.Views;

public sealed partial class PcbenchmarkcommunityrequestView : UserControl
{
	private bool _isEnabled;

	public PcbenchmarkcommunityrequestView()
	{
		InitializeComponent();
	}

	private void OnClick(object sender, RoutedEventArgs e)
	{
		string text = default(string);
		int num;
		if (sender is FrameworkElement frameworkElement)
		{
			text = frameworkElement.Tag as string;
			num = ((text != null) ? 1 : 0);
		}
		else
		{
			num = 0;
		}
		bool flag;
		if (!(flag = num == 0))
		{
			bool flag2;
			switch (text)
			{
			default:
				flag2 = false;
				break;
			case "https://discord.gg/boosterx":
			case "https://t.me/boosterx_support_bot":
			case "mailto:support@boosterx.org":
				flag2 = true;
				break;
			}
			flag = !flag2;
		}
		if (flag)
		{
			return;
		}
		try
		{
			Process.Start(new ProcessStartInfo(text)
			{
				UseShellExecute = true
			});
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[PCBenchmark] Could not open the support channel.", exception);
		}
	}

}
