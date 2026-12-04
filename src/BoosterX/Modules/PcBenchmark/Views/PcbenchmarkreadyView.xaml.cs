using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;

namespace BoosterX.Modules.PcBenchmark.Views;

public sealed partial class PcbenchmarkreadyView : UserControl
{
	private bool _isEnabled;

	public PcbenchmarkreadyView()
	{
		InitializeComponent();
	}

}
