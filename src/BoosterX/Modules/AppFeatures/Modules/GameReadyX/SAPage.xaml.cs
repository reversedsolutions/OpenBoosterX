using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;

namespace BoosterX.Modules.AppFeatures.Modules.GameReadyX;

public sealed partial class SAPage : Page
{

	private bool _isEnabled;

	public SAPage()
	{
		InitializeComponent();
		base.DataContext = new SaViewModel();
	}

}
