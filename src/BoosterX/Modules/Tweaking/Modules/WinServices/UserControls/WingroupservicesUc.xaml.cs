using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using BoosterX.Core;

namespace BoosterX.Modules.Tweaking.Modules.WinServices.UserControls;

public sealed partial class WingroupservicesUc : UserControl
{
	private ServicesViewGroupNameViewModel __value;




	private bool _isEnabled;

	public WingroupservicesUc()
	{
		InitializeComponent();
		base.DataContextChanged += OnDependencyPropertyChanged;
	}

	private void OnDependencyPropertyChanged(object sender, DependencyPropertyChangedEventArgs e)
	{
		if (e.NewValue is ServicesViewGroupNameViewModel _value)
		{
			__value = _value;
		}
	}

}
