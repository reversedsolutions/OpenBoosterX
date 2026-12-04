using System;
using PIManagerX;

namespace BoosterX.Core;

internal static class SystemManagerHelper3
{
	public static bool TryGetValue(out GuidManager3 guidManager3, out string text)
	{
		guidManager3 = null;
		if (TryGetValue4(out var acMode) && SystemManagerHelper12.TryGetValue(out var id))
		{
			bool isUserConfiguredPowerModeAvailable = PPowerManager.IsUserConfiguredPowerModeAvailable;
			Guid id2;
			string text2;
			Guid? guid = (TryGetValueAcMode(AcMode.Ac, out id2, out text2) ? new Guid?(id2) : null);
			Guid id3;
			Guid? guid2 = (TryGetValueAcMode(AcMode.Dc, out id3, out text2) ? new Guid?(id3) : null);
			GuidManager3 guidManager4 = new GuidManager3();
			guidManager4.SetGuid(id);
			guidManager4.SetGuid2(guid);
			guidManager4.SetGuid3(guid2);
			guidManager4.SetAcMode(acMode);
			guidManager4.SetFlag(isUserConfiguredPowerModeAvailable && guid.HasValue && guid2.HasValue);
			guidManager3 = guidManager4;
			text = null;
			return true;
		}
		text = "Не удалось сохранить исходную схему или источник питания.";
		return false;
	}

	public static bool TryGetValueAcMode(AcMode acMode, out Guid id, out string text2)
	{
		id = Guid.Empty;
		uint userConfiguredPowerMode = PPowerManager.GetUserConfiguredPowerMode(acMode == AcMode.Ac, out id);
		text2 = ((userConfiguredPowerMode == 0) ? null : $"PowerGetUserConfigured{acMode}PowerMode вернул {userConfiguredPowerMode}.");
		return userConfiguredPowerMode == 0;
	}

	public static bool TryGetValue2(AcMode acMode, Guid id, out string text2)
	{
		uint num = PPowerManager.SetUserConfiguredPowerMode(acMode == AcMode.Ac, id);
		text2 = ((num == 0) ? null : $"PowerSetUserConfigured{acMode}PowerMode вернул {num}.");
		return num == 0;
	}

	public static bool TryGetValue3(AcMode acMode, Guid id, out string text2)
	{
		if (TryGetValueAcMode(acMode, out var id2, out text2) && id2 == id)
		{
			return true;
		}
		if (TryGetValue2(acMode, id, out text2) && TryGetValueAcMode(acMode, out var id3, out text2))
		{
			if (id3 == id)
			{
				return true;
			}
			text2 = "Windows не подтвердила восстановленный Power Mode.";
			return false;
		}
		return false;
	}

	public static bool TryGetValue4(out AcMode acMode)
	{
		acMode = AcMode.Ac;
		bool flag;
		if (!(flag = !BoosterXWin32.GetSystemPowerStatus(out var systemPowerStatus)))
		{
			byte acLineStatus = systemPowerStatus.AcLineStatus;
			bool flag2 = (uint)acLineStatus <= 1u;
			flag = !flag2;
		}
		if (flag)
		{
			return false;
		}
		acMode = ((systemPowerStatus.AcLineStatus != 1) ? AcMode.Dc : AcMode.Ac);
		return true;
	}
}
