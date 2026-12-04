using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;

namespace BoosterX.Modules.AppFeatures.Modules.Cs2;

public sealed partial class CS2Page : Page
{






	private bool _isEnabled;

	public CS2Page()
	{
		InitializeComponent();
		base.DataContext = new Cs2ViewModel(CS2Frame);
	}

}
