using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;

namespace BoosterX.Modules.Common.UserControls.ThreadUc;

public sealed partial class Threaducsmall : CheckBox
{
	private bool _isEnabled;

	public Threaducsmall()
	{
		InitializeComponent();
	}

}
