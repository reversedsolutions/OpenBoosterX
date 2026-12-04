using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;

namespace BoosterX.Modules.MainPage.UserControls;

public sealed partial class SocialUc : UserControl
{

	private bool _isEnabled;

	public SocialUc()
	{
		InitializeComponent();
	}

	private void DiscordButton_Click(object sender, RoutedEventArgs e)
	{
		Process.Start("https://discord.gg/boosterx");
	}

	private void OnRoutedEvent(object sender, RoutedEventArgs e)
	{
		Process.Start("www.youtube.com/iosiph");
	}

	private void OnRoutedEvent2(object sender, RoutedEventArgs e)
	{
		Process.Start("www.vk.com/ios1phvk");
	}

}
