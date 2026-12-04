using System.Globalization;

namespace BoosterX.Core;

internal sealed class DefaultValueRecordManager2
{
	private DefaultValueRecord _defaultValueRecord;

	private DefaultValueRecord2 _defaultValueRecord2;

	private UInt64Manager _uInt64Manager = UInt64Manager.GetInstance();

	private DefaultValueRecord4 _defaultValueRecord4 = DefaultValueRecord4.DefaultValue;

	public DefaultValueRecord GetDefaultValueRecord()
	{
		return _defaultValueRecord;
	}

	public void SetDefaultValueRecord(DefaultValueRecord defaultValueRecord)
	{
		_defaultValueRecord = defaultValueRecord;
	}

	public DefaultValueRecord2 GetDefaultValueRecord2()
	{
		return _defaultValueRecord2;
	}

	public void SetDefaultValueRecord2(DefaultValueRecord2 defaultValueRecord2)
	{
		_defaultValueRecord2 = defaultValueRecord2;
	}

	public UInt64Manager GetUInt64Manager()
	{
		return _uInt64Manager;
	}

	public void SetUInt64Manager(UInt64Manager uInt64Manager)
	{
		_uInt64Manager = uInt64Manager;
	}

	public DefaultValueRecord4 GetDefaultValueRecord4()
	{
		return _defaultValueRecord4;
	}

	public void SetDefaultValueRecord4(DefaultValueRecord4 defaultValueRecord4)
	{
		_defaultValueRecord4 = defaultValueRecord4;
	}

	public string GetText()
	{
		return "https://steamdb.info/depot/" + GetDefaultValueRecord().Value.ToString(CultureInfo.InvariantCulture);
	}

	public string GetText2()
	{
		return GetDefaultValueRecord2().FormatText(GetDefaultValueRecord());
	}
}
