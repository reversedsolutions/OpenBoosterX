using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Markup;
using BoosterX.Core;

namespace BoosterX.Modules.MainPage.Modules.About;

public sealed partial class AboutPage : Page
{


	private bool _isEnabled;

	public AboutPage()
	{
		InitializeComponent();
		VersionRun.Text = ProcessService.GetText2();
	}

	private void BackButton_Click(object sender, RoutedEventArgs e)
	{
		BoosterX.Core.NavigationService.GetInstance().Navigate<MainPage>(BoosterX.Core.NavigationService.GetInstance().GetFrame(), flag: false);
	}

	private void OnClick(object sender, RoutedEventArgs e)
	{
		if (sender is FrameworkElement frameworkElement && frameworkElement.Tag is string uriString && Uri.TryCreate(uriString, UriKind.Absolute, out var result) && !(result.Scheme != Uri.UriSchemeHttps))
		{
			try
			{
				Process.Start(new ProcessStartInfo(result.AbsoluteUri)
				{
					UseShellExecute = true
				});
				return;
			}
			catch (Exception exception)
			{
				AppLogger.Error("[AboutPage] Failed to open external link: " + result.AbsoluteUri, exception);
				return;
			}
		}
		AppLogger.Error("[AboutPage] The external link is missing or invalid.");
	}

}
