using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using BoosterX.Core;

namespace BoosterX.Modules.Tweaking.Modules.Networkadapter;

public sealed partial class NetworkAdapterPage : Page
{







	private bool _isEnabled;

	public NetworkAdapterPage()
	{
		InitializeComponent();
		base.DataContext = NetworkAdapterControllerService.ResolveNetworkAdaptersVMService(enabled: false);
	}

}
