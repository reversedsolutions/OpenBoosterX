using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using BoosterX.Core;
using BoosterX.Modules.AppFeatures.Modules.Cs2.Views.AutoexecEditor;
using BoosterX.Modules.Common.Utils.UI;

namespace BoosterX.Modules.AppFeatures.Modules.Cs2.UserControls;

public sealed partial class CsgoSettingsCommandsUc : UserControl
{




	private bool _isEnabled;

	public CsgoSettingsCommandsUc()
	{
		InitializeComponent();
	}

	private void OwnValue_GotFocus(object sender, RoutedEventArgs e)
	{
		if (OwnValue.Text == LocalizationService.GetString("EnterOwnValue"))
		{
			OwnValue.Text = string.Empty;
		}
	}

	private void OwnValue_LostFocus(object sender, RoutedEventArgs e)
	{
		if (OwnValue.Text == string.Empty)
		{
			OwnValue.Text = LocalizationService.GetString("EnterOwnValue");
		}
	}

	private void DefaultCheckBox_Click(object sender, RoutedEventArgs e)
	{
		((ProfilesModel)NavigationService.GetInstance().GetList().First((Page page3) => page3.GetType() == typeof(AutoexecEditor))
			.DataContext).SelectedProfile.Autoexec.AddEntry(new NameModel7(NameCheckBox.Content.ToString(), OwnValue.Text));
		VisualUtils.TextChange(StatusTextBlock, LocalizationService.GetString("added"), VisualUtils.mainColor);
	}

}
