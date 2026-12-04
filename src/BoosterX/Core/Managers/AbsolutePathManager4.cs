using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Globalization;
using System.Linq;
using BoosterX.Modules.Common.Utils.GameFinder;

namespace BoosterX.Core;

internal sealed class AbsolutePathManager4
{
	private AbsolutePath _absolutePath;

	private DefaultValueRecord4 _defaultValueRecord4;

	private UInt64Manager _uInt64Manager = UInt64Manager.GetInstance();

	private bool _flag;

	private bool _flag2;

	private DateTimeOffset _dateTimeOffset = CoreUtility33.Timestamp;

	private DateTimeOffset _dateTimeOffset2 = CoreUtility33.Timestamp;

	private IReadOnlyDictionary<DefaultValueRecord5, DefaultValueRecordManager> _readOnlyDictionary = ImmutableDictionary<DefaultValueRecord5, DefaultValueRecordManager>.Empty;

	private static readonly ValueRecord4 _valueRecord4 = "content";

	private static readonly ValueRecord4 _valueRecord42 = "downloads";

	public AbsolutePath GetAbsolutePath()
	{
		return _absolutePath;
	}

	public void SetAbsolutePath(AbsolutePath absolutePath)
	{
		_absolutePath = absolutePath;
	}

	public DefaultValueRecord4 GetDefaultValueRecord4()
	{
		return _defaultValueRecord4;
	}

	public void SetDefaultValueRecord4(DefaultValueRecord4 defaultValueRecord4)
	{
		_defaultValueRecord4 = defaultValueRecord4;
	}

	public UInt64Manager GetUInt64Manager()
	{
		return _uInt64Manager;
	}

	public void SetUInt64Manager(UInt64Manager uInt64Manager)
	{
		_uInt64Manager = uInt64Manager;
	}

	public bool GetFlag()
	{
		return _flag;
	}

	public void SetFlag(bool enabled)
	{
		_flag = enabled;
	}

	public bool GetFlag2()
	{
		return _flag2;
	}

	public void SetFlagBoolean(bool enabled)
	{
		_flag2 = enabled;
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

	public IReadOnlyDictionary<DefaultValueRecord5, DefaultValueRecordManager> GetReadOnlyDictionary()
	{
		return _readOnlyDictionary;
	}

	public void SetReadOnlyDictionary(IReadOnlyDictionary<DefaultValueRecord5, DefaultValueRecordManager> map)
	{
		_readOnlyDictionary = map;
	}

	public BoosterX.Core.ValueModel<AbsolutePathManager4> GetValueModel()
	{
		return AppWorkshopHelper.ResolveValueModel(GetAbsolutePath());
	}

	public AbsolutePath GetAbsolutePath2()
	{
		return GetAbsolutePath().CreateAbsolutePath2().CreateAbsolutePath(_valueRecord4).CreateAbsolutePathString(GetDefaultValueRecord4().Value.ToString(CultureInfo.InvariantCulture));
	}

	public AbsolutePath GetAbsolutePath3()
	{
		return GetAbsolutePath().CreateAbsolutePath2().CreateAbsolutePath(_valueRecord42).CreateAbsolutePathString(GetDefaultValueRecord4().Value.ToString(CultureInfo.InvariantCulture));
	}

	public bool IsValidAbsolutePathManager4(AbsolutePathManager4 absolutePathManager4)
	{
		if (absolutePathManager4 == null)
		{
			return false;
		}
		if (GetDefaultValueRecord4() != absolutePathManager4.GetDefaultValueRecord4())
		{
			return false;
		}
		if (GetUInt64Manager() != absolutePathManager4.GetUInt64Manager())
		{
			return false;
		}
		if (GetFlag() != absolutePathManager4.GetFlag())
		{
			return false;
		}
		if (GetFlag2() != absolutePathManager4.GetFlag2())
		{
			return false;
		}
		if (GetDateTimeOffset() != absolutePathManager4.GetDateTimeOffset())
		{
			return false;
		}
		if (GetDateTimeOffset2() != absolutePathManager4.GetDateTimeOffset2())
		{
			return false;
		}
		if (!GetReadOnlyDictionary().SequenceEqual(absolutePathManager4.GetReadOnlyDictionary()))
		{
			return false;
		}
		return true;
	}

	public override int GetHashCode()
	{
		Int32Data int32Data = default(Int32Data);
		int32Data.RunAction(GetDefaultValueRecord4());
		int32Data.RunAction(GetUInt64Manager());
		int32Data.RunAction(GetFlag());
		int32Data.RunAction(GetFlag2());
		int32Data.RunAction(GetDateTimeOffset());
		int32Data.RunAction(GetDateTimeOffset2());
		int32Data.RunAction(GetReadOnlyDictionary());
		return int32Data.GetNumber();
	}
}
