using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;

namespace BoosterX.Modules.MainPage.Modules.Login;

public sealed partial class LoginPage : Page
{
	private bool _isEnabled;

	public LoginPage()
	{
		InitializeComponent();
	}

}
