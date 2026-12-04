using System;
using System.Management;
using Microsoft.Win32;

namespace BoosterX.Core;

internal sealed class WmiQueryService3 : NameModel16
{
	private IsSelectedDefaultModel _isSelectedDefaultModel;

	private IsEnabledModel2 _isEnabledModel2;

	internal WmiQueryService3(IsSelectedDefaultModel isSelectedDefaultModel, IsEnabledModel2 isEnabledModel2)
	{
		_isSelectedDefaultModel = isSelectedDefaultModel;
		_isEnabledModel2 = isEnabledModel2;
	}

	internal string GetText2()
	{
		return _isEnabledModel2.GetText();
	}

	internal string GetText3()
	{
		return _isEnabledModel2.GetText3();
	}

	protected override void DeletePath(object value)
	{
		RunAction2(LocalizationService.GetString("Changing") + " \"" + LocalizationService.GetString(_isSelectedDefaultModel.DisplayName) + "\"", (ProcessOption)0);
		string text = ((_isSelectedDefaultModel.Values != null) ? _isSelectedDefaultModel.SelectedRaw : _isSelectedDefaultModel.CustomValue);
		if (string.IsNullOrEmpty(text))
		{
			return;
		}
		if (!string.IsNullOrEmpty(_isEnabledModel2.GetText3()))
		{
			RegistryService3.WriteRegistryValue("HKEY_LOCAL_MACHINE\\" + _isEnabledModel2.GetText3(), _isSelectedDefaultModel.Name, text, RegistryValueKind.String, flag4: false);
		}
		else
		{
			try
			{
				string pathString = "MSFT_NetAdapterAdvancedPropertySettingData.InstanceID=\"" + _isEnabledModel2.GetText() + "\",RegistryKeyword=\"" + _isSelectedDefaultModel.Name + "\"";
				dynamic val = new ManagementObject("root/StandardCimv2", pathString, null);
				using ((IDisposable)val)
				{
					val["RegistryValue"] = text;
					val.Put();
				}
			}
			catch (Exception innerException)
			{
				throw new InvalidOperationException("Failed to configure adapter " + _isEnabledModel2.GetText() + ": " + _isSelectedDefaultModel.Name, innerException);
			}
		}
		lock (BackEndService.State)
		{
			if (!BackEndService.List4.Exists(Matches))
			{
				BackEndService.List4.Add(_isEnabledModel2.GetText());
			}
		}
	}

	private bool Matches(string value)
	{
		return string.Equals(value, _isEnabledModel2.GetText(), StringComparison.OrdinalIgnoreCase);
	}
}
