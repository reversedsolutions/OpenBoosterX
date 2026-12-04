using System;

namespace BoosterX.Core;

internal sealed class DefaultValueRecordManager
{
	private DefaultValueRecord5 _defaultValueRecord5;

	private UInt64Manager _uInt64Manager;

	private DefaultValueRecord6 _defaultValueRecord6;

	private DateTimeOffset _dateTimeOffset = CoreUtility33.Timestamp;

	private DateTimeOffset _dateTimeOffset2 = CoreUtility33.Timestamp;

	private SteamId _steamId;

	public DefaultValueRecord5 GetDefaultValueRecord5()
	{
		return _defaultValueRecord5;
	}

	public void SetDefaultValueRecord5(DefaultValueRecord5 defaultValueRecord5)
	{
		_defaultValueRecord5 = defaultValueRecord5;
	}

	public UInt64Manager GetUInt64Manager()
	{
		return _uInt64Manager;
	}

	public void SetUInt64Manager(UInt64Manager uInt64Manager)
	{
		_uInt64Manager = uInt64Manager;
	}

	public DefaultValueRecord6 GetDefaultValueRecord6()
	{
		return _defaultValueRecord6;
	}

	public void SetDefaultValueRecord6(DefaultValueRecord6 defaultValueRecord6)
	{
		_defaultValueRecord6 = defaultValueRecord6;
	}

	public DateTimeOffset GetDateTimeOffset()
	{
		return _dateTimeOffset;
	}

	public void SetDateTimeOffset(DateTimeOffset timestamp)
	{
		_dateTimeOffset = timestamp;
	}

	public DateTimeOffset GetDateTimeOffset2()
	{
		return _dateTimeOffset2;
	}

	public void SetDateTimeOffset2(DateTimeOffset timestamp)
	{
		_dateTimeOffset2 = timestamp;
	}

	public SteamId GetSteamId()
	{
		return _steamId;
	}

	public void SetSteamId(SteamId steamId)
	{
		_steamId = steamId;
	}

	public string GetText()
	{
		return GetDefaultValueRecord5().GetText();
	}
}
