using Microsoft.Win32;

namespace BoosterX.Core;

internal sealed class ChangingAffinityService : NameModel16
{
	private AffinityModelModel _affinityModelModel;

	public ChangingAffinityService(AffinityModelModel affinityModelModel)
	{
		_affinityModelModel = affinityModelModel;
	}

	internal string GetText2()
	{
		return _affinityModelModel.Path;
	}

	protected override void DeletePath(object value)
	{
		RunAction2("ChangingAffinity");
		if ((string)value == "default")
		{
			RunAction2("DefaultAffinity");
			RegistryService3.WriteRegistryValue("HKLM\\SYSTEM\\CurrentControlSet\\Enum\\" + GetText2() + "\\Device Parameters\\Interrupt Management\\Affinity Policy", "DevicePolicy", "Null", RegistryValueKind.DWord, flag4: true);
			RegistryService3.WriteRegistryValue("HKLM\\SYSTEM\\CurrentControlSet\\Enum\\" + GetText2() + "\\Device Parameters\\Interrupt Management\\Affinity Policy", "AssignmentSetOverride", "Null", RegistryValueKind.Binary, flag4: true);
		}
		else
		{
			RunAction2("ChangingAffinity");
			string text = WmiQueryService4.FormatTextString(value.ToString());
			RegistryService3.WriteRegistryValue("HKLM\\SYSTEM\\CurrentControlSet\\Enum\\" + GetText2() + "\\Device Parameters\\Interrupt Management\\Affinity Policy", "DevicePolicy", "4", RegistryValueKind.DWord, flag4: true);
			RegistryService3.WriteRegistryValue("HKLM\\SYSTEM\\CurrentControlSet\\Enum\\" + GetText2() + "\\Device Parameters\\Interrupt Management\\Affinity Policy", "AssignmentSetOverride", text, RegistryValueKind.Binary, flag4: true);
		}
	}
}
