using BoosterX.Core;

namespace BoosterX.Modules.AppFeatures.Modules.GameModeX;

internal sealed class ExeNameModel2 : RegistryStorageService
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

	public string ExeDir
	{
		get
		{
			return RegistryStorageService.ReadString("ExeDir", GetText());
		}
		set
		{
			RegistryStorageService.WriteString("ExeDir", value.ToString(), GetText());
		}
	}

	public ExeNameModel2(string value)
	{
		SetText(value);
	}

	public string GetText()
	{
		return "GameModeX\\Apps\\" + GetText2();
	}

	public string GetText2()
	{
		return _text2;
	}

	public void SetText(string value)
	{
		_text2 = value;
	}
}
