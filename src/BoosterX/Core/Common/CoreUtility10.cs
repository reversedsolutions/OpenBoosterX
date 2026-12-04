using System;

namespace BoosterX.Core;

internal static class CoreUtility10
{
	internal static bool IsValidIMarker(IMarker marker)
	{
		if (marker == null)
		{
			return true;
		}
		try
		{
			VersionModel12 versionModel = marker.GetVersionModel12();
			return versionModel != null && (versionModel.Version != 1 || (versionModel.CommandAttempted && versionModel.RebootRequired));
		}
		catch (Exception)
		{
			return true;
		}
	}
}
