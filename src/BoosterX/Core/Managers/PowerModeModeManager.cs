using System;
using System.Collections.Generic;

namespace BoosterX.Core;

internal sealed class PowerModeModeManager
{
	private PowerModeMode _powerModeMode;

	private string _text;

	private Guid _guid;

	private Guid? _nullable;

	private Guid? _nullable2;

	private Guid? _nullable3;

	private AcMode _acMode;

	public PowerModeMode GetPowerModeMode()
	{
		return _powerModeMode;
	}

	public void SetPowerModeMode(PowerModeMode powerModeMode)
	{
		_powerModeMode = powerModeMode;
	}

	public string GetText()
	{
		return _text;
	}

	public void SetText(string value)
	{
		_text = value;
	}

	public Guid GetGuid()
	{
		return _guid;
	}

	public void SetGuid(Guid id)
	{
		_guid = id;
	}

	public Guid? GetNullable()
	{
		return _nullable;
	}

	public void SetGuid2(Guid? id)
	{
		_nullable = id;
	}

	public Guid? GetNullable2()
	{
		return _nullable2;
	}

	public void SetGuid3(Guid? id)
	{
		_nullable2 = id;
	}

	public Guid? GetNullable3()
	{
		return _nullable3;
	}

	public void SetGuid4(Guid? id)
	{
		_nullable3 = id;
	}

	public AcMode GetAcMode()
	{
		return _acMode;
	}

	public void SetAcMode(AcMode acMode)
	{
		_acMode = acMode;
	}

	internal static bool TryGetValue(IReadOnlyDictionary<string, string> map, out PowerModeModeManager powerModeModeManager)
	{
		powerModeModeManager = null;
		string value;
		PowerModeMode result;
		PowerModeMode powerModeMode = ((!map.TryGetValue("method", out value) || !Enum.TryParse<PowerModeMode>(value, out result)) ? PowerModeMode.PowerMode : result);
		if (map.TryGetValue("scheme", out var value2) && Guid.TryParse(value2, out var result2) && map.TryGetValue("source", out var value3) && Enum.TryParse<AcMode>(value3, out var result3))
		{
			Guid? guid = ResolveGuid(map, "temporaryScheme", flag2: false);
			if (powerModeMode == PowerModeMode.EppTemporaryScheme && !guid.HasValue)
			{
				return false;
			}
			PowerModeModeManager powerModeModeManager2 = new PowerModeModeManager();
			powerModeModeManager2.SetPowerModeMode(powerModeMode);
			powerModeModeManager2.SetText(map.TryGetValue("phase", out var value4) ? value4 : "Legacy");
			powerModeModeManager2.SetGuid(result2);
			powerModeModeManager2.SetGuid2(guid);
			powerModeModeManager2.SetGuid3(ResolveGuid(map, "ac", flag2: true));
			powerModeModeManager2.SetGuid4(ResolveGuid(map, "dc", flag2: true));
			powerModeModeManager2.SetAcMode(result3);
			powerModeModeManager = powerModeModeManager2;
			if (powerModeMode != PowerModeMode.EppTemporaryScheme)
			{
				if (result3 != 0)
				{
					return powerModeModeManager.GetNullable3().HasValue;
				}
				return powerModeModeManager.GetNullable2().HasValue;
			}
			return true;
		}
		return false;
	}

	private static Guid? ResolveGuid(IReadOnlyDictionary<string, string> map, string text, bool flag2)
	{
		if (map.TryGetValue(text, out var value) && Guid.TryParse(value, out var result))
		{
			if (result == Guid.Empty && !flag2)
			{
				return null;
			}
			return result;
		}
		return null;
	}
}
