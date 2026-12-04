using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using PIManagerX;

namespace BoosterX.Core;

[ExcludeFromCodeCoverage]
internal sealed class SystemManagerService2 : ISystemManager2
{
	public string GetText()
	{
		if (!PManagerX.GetVolumeInformationW("C:\\", null, 0, out var volumeSerialNumber, out var _, out var _, null, 0))
		{
			throw new BoosterXException11("GetVolumeInformationW returned false", null);
		}
		return volumeSerialNumber.ToString("X", CultureInfo.InvariantCulture);
	}

	string ISystemManager2.GetText()
	{

		return this.GetText();
	}

	public string GetText2()
	{
		return WmiQueryHelper10.QueryWmi("Win32_BaseBoard", "Manufacturer");
	}

	string ISystemManager2.GetText2()
	{

		return this.GetText2();
	}

	public string GetText3()
	{
		return WmiQueryHelper10.QueryWmi("Win32_BaseBoard", "SerialNumber");
	}

	string ISystemManager2.GetText3()
	{

		return this.GetText3();
	}

	public string GetText4()
	{
		return WmiQueryHelper10.QueryWmi("Win32_BIOS", "Manufacturer");
	}

	string ISystemManager2.GetText4()
	{

		return this.GetText4();
	}

	public string GetText5()
	{
		return WmiQueryHelper10.QueryWmi("Win32_BIOS", "SerialNumber");
	}

	string ISystemManager2.GetText5()
	{

		return this.GetText5();
	}

	public string GetText6()
	{
		return WmiQueryHelper10.QueryWmi("Win32_VideoController", "PNPDeviceId");
	}

	string ISystemManager2.GetText6()
	{

		return this.GetText6();
	}

	public string GetText7()
	{
		return WmiQueryHelper10.QueryWmi("Win32_Processor", "Manufacturer");
	}

	string ISystemManager2.GetText7()
	{

		return this.GetText7();
	}

	public string GetText8()
	{
		return WmiQueryHelper10.QueryWmi("Win32_Processor", "ProcessorId");
	}

	string ISystemManager2.GetText8()
	{

		return this.GetText8();
	}

	public string GetText9()
	{
		return WmiQueryHelper10.QueryWmi("Win32_Processor", "Name");
	}

	string ISystemManager2.GetText9()
	{

		return this.GetText9();
	}
}
