using System;
using BoosterX.Core;

namespace BoosterX.Modules.AppFeatures.Modules.GameModeX;

internal sealed class ExeNameModel : RegistryStorageService
{
	private string _text2;

	public string ExeName
	{
		get
		{
			return RegistryStorageService.ReadString("ExeName", GetText());
		}
		set
		{
			RegistryStorageService.WriteString("ExeName", value.ToString(), GetText());
		}
	}

	public string FoundIn
	{
		get
		{
			return RegistryStorageService.ReadString("FoundIn", GetText());
		}
		set
		{
			RegistryStorageService.WriteString("FoundIn", value.ToString(), GetText());
		}
	}

	public string Affinity
	{
		get
		{
			return RegistryStorageService.ReadString("Affinity", GetText());
		}
		set
		{
			RegistryStorageService.WriteString("Affinity", value.ToString(), GetText());
		}
	}

	public string LaunchDelay
	{
		get
		{
			return RegistryStorageService.ReadString("LaunchDelay", GetText());
		}
		set
		{
			RegistryStorageService.WriteString("LaunchDelay", value.ToString(), GetText());
		}
	}

	public bool? DisableDWM
	{
		get
		{
			if (RegistryStorageService.ReadString("DisableDWM", GetText()) == string.Empty)
			{
				return null;
			}
			return Convert.ToBoolean(RegistryStorageService.ReadString("DisableDWM", GetText()));
		}
		set
		{
			RegistryStorageService.WriteString("DisableDWM", value.ToString(), GetText());
		}
	}

	public bool? DisableExplorer
	{
		get
		{
			if (RegistryStorageService.ReadString("DisableExplorer", GetText()) == string.Empty)
			{
				return null;
			}
			return Convert.ToBoolean(RegistryStorageService.ReadString("DisableExplorer", GetText()));
		}
		set
		{
			RegistryStorageService.WriteString("DisableExplorer", value.ToString(), GetText());
		}
	}

	public bool? UseGlobalProfile
	{
		get
		{
			if (RegistryStorageService.ReadString("UseGlobalProfile", GetText()) == string.Empty)
			{
				return null;
			}
			return Convert.ToBoolean(RegistryStorageService.ReadString("UseGlobalProfile", GetText()));
		}
		set
		{
			RegistryStorageService.WriteString("UseGlobalProfile", value.ToString(), GetText());
		}
	}

	public bool? ThreadCompatibility
	{
		get
		{
			if (RegistryStorageService.ReadString("UseGlobalProfile", GetText()) == string.Empty)
			{
				return null;
			}
			return Convert.ToBoolean(RegistryStorageService.ReadString("ThreadCompatibility", GetText()));
		}
		set
		{
			RegistryStorageService.WriteString("ThreadCompatibility", value.ToString(), GetText());
		}
	}

	public ExeNameModel(string value)
	{
		SetText(value);
	}

	public string GetText()
	{
		return "GameModeX\\Games\\" + GetText2();
	}

	public string GetText2()
	{
		return _text2;
	}

	public void SetText(string value)
	{
		_text2 = value;
	}

	public string GetText3()
	{
		return RegistryStorageService.ReadString("GamePath", GetText());
	}

	public void RunAction(string value)
	{
		RegistryStorageService.WriteString("GamePath", value.ToString(), GetText());
	}
}
