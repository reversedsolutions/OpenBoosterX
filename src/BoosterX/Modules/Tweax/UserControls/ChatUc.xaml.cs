using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Markup;
using BoosterX.Core;
using Markdig.Wpf;

namespace BoosterX.Modules.Tweax.UserControls;

public sealed partial class ChatUc : UserControl
{



	private bool _isEnabled;

	public ChatUc()
	{
		InitializeComponent();
	}

	private void ModuleMarkdown_Click(object sender, RoutedEventArgs e)
	{
		e.Handled = true;
	}

	private void OnExecuted(object sender, ExecutedRoutedEventArgs e)
	{
		e.Handled = true;
		if (!TryGetValue(e.Parameter as string, out var uri))
		{
			return;
		}
		try
		{
			Process.Start(new ProcessStartInfo(uri.AbsoluteUri)
			{
				UseShellExecute = true
			});
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[TweaX] Could not open web link.", exception);
		}
	}

	internal static bool TryGetValue(string value, out Uri uri)
	{
		if (Uri.TryCreate(value, UriKind.Absolute, out uri) && (uri.Scheme == Uri.UriSchemeHttps || uri.Scheme == Uri.UriSchemeHttp))
		{
			return !string.IsNullOrEmpty(uri.Host);
		}
		return false;
	}

	private void OnExecuted_2(object sender, ExecutedRoutedEventArgs e)
	{
		OnExecuted(sender, e);
	}

	private async void RenewButton_Click(object sender, RoutedEventArgs e)
	{
		((TweaxPage)(await NavigationService.GetInstance().UpdateUiAsyncType(typeof(TweaxPage)))).ApplyModulesModel3(base.DataContext as ModulesModel);
	}

	private void StopButton_Click(object sender, RoutedEventArgs e)
	{
		(base.DataContext as ModulesModel)?.GetAction()?.Invoke();
	}

}
