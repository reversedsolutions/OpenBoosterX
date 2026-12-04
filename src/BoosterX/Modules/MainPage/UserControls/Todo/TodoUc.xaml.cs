using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;

namespace BoosterX.Modules.MainPage.UserControls.Todo;

public sealed partial class TodoUc : UserControl
{
	private bool _isEnabled;

	public TodoUc()
	{
		InitializeComponent();
		base.DataContext = new TodoViewModel();
	}

}
