using PIManagerX;

namespace BoosterX.Core;

internal sealed class SystemManagerService3
{
	public static void RunAction(bool enabled)
	{
		PManagerX.SystemParametersInfo(4163u, 0u, enabled, 3u);
		PManagerX.SystemParametersInfo(4159u, 0u, enabled, 3u);
		PManagerX.SystemParametersInfo(4119u, 0u, enabled, 3u);
		PManagerX.SystemParametersInfo(4099u, 0u, enabled, 3u);
		PManagerX.SystemParametersInfo(4101u, 0u, enabled, 3u);
		PManagerX.ANIMATIONINFO pvParam = new PManagerX.ANIMATIONINFO(0);
		PManagerX.SystemParametersInfo(73u, pvParam.cbSize, ref pvParam, 3u);
	}
}
