using System.Security.Principal;

namespace BoosterX.Core;

public sealed class CoreItem40
{
	private static bool _boolean;

	static CoreItem40()
	{
		_boolean = new WindowsPrincipal(WindowsIdentity.GetCurrent()).IsInRole(WindowsBuiltInRole.Administrator);
	}

	public static bool GetBoolean()
	{
		return _boolean;
	}
}
