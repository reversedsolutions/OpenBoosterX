using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;

namespace BoosterX.Modules.Common.UserControls.Loading;

public sealed partial class Loadingelementssmall : UserControl
{

	private bool _isEnabled;

	public Loadingelementssmall()
	{
		InitializeComponent();
		AddEntry();
	}

	private void AddEntry()
	{
		for (int i = 0; i <= 10; i++)
		{
			ItemsCon.Items.Add(new object());
		}
	}

}
