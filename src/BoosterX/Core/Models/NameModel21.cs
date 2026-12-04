using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Globalization;
using System.Linq;
using System.Text;
using BoosterX.Modules.Common.Utils.GameFinder;

namespace BoosterX.Core;

internal sealed class NameModel21
{
	private AbsolutePath _absolutePath;

	private DefaultValueRecord4 _defaultValueRecord4;

	private NameKind4 _nameKind4;

	private NameKind2 _nameKind2;

	private AbsolutePath _absolutePath2;

	private DateTimeOffset _dateTimeOffset = CoreUtility33.Timestamp;

	private UInt64Manager _uInt64Manager = UInt64Manager.GetInstance();

	private UInt64Manager _uInt64Manager2 = UInt64Manager.GetInstance();

	private DefaultValueRecord3 _defaultValueRecord3 = DefaultValueRecord3.DefaultValue;

	private SteamId _steamId = SteamId.SteamId2;

	private uint _uInt32;

	private UInt64Manager _uInt64Manager3 = UInt64Manager.GetInstance();

	private UInt64Manager _uInt64Manager4 = UInt64Manager.GetInstance();

	private UInt64Manager _uInt64Manager5 = UInt64Manager.GetInstance();

	private UInt64Manager _uInt64Manager6 = UInt64Manager.GetInstance();

	private DefaultValueRecord3 _defaultValueRecord32 = DefaultValueRecord3.DefaultValue;

	private NameKind3 _nameKind3;

	private NameKind5 _nameKind5;

	private DateTimeOffset _dateTimeOffset2 = CoreUtility33.Timestamp;

	private bool _flag;

	private IReadOnlyDictionary<DefaultValueRecord, DefaultValueRecordManager2> _readOnlyDictionary = ImmutableDictionary<DefaultValueRecord, DefaultValueRecordManager2>.Empty;

	private IReadOnlyDictionary<DefaultValueRecord, ValueRecord4> _readOnlyDictionary2 = ImmutableDictionary<DefaultValueRecord, ValueRecord4>.Empty;

	private IReadOnlyDictionary<DefaultValueRecord, DefaultValueRecord4> _readOnlyDictionary3 = ImmutableDictionary<DefaultValueRecord, DefaultValueRecord4>.Empty;

	private IReadOnlyDictionary<string, string> _readOnlyDictionary4 = ImmutableDictionary<string, string>.Empty;

	private IReadOnlyDictionary<string, string> _readOnlyDictionary5 = ImmutableDictionary<string, string>.Empty;

	private static readonly ValueRecord4 _valueRecord4 = "common";

	private static readonly ValueRecord4 _valueRecord42 = "shadercache";

	private static readonly ValueRecord4 _valueRecord43 = "workshop";

	private static readonly ValueRecord4 _valueRecord44 = "compatdata";

	public string Name { get; set; }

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

	public NameKind4 GetNameKind4()
	{
		return _nameKind4;
	}

	public void SetNameKind4(NameKind4 nameKind4)
	{
		_nameKind4 = nameKind4;
	}

	public NameKind2 GetNameKind2()
	{
		return _nameKind2;
	}

	public void SetNameKind2(NameKind2 nameKind2)
	{
		_nameKind2 = nameKind2;
	}

	public AbsolutePath GetAbsolutePath2()
	{
		return _absolutePath2;
	}

	public void SetAbsolutePath2(AbsolutePath absolutePath)
	{
		_absolutePath2 = absolutePath;
	}

	public DateTimeOffset GetDateTimeOffset()
	{
		return _dateTimeOffset;
	}

	public void SetDateTimeOffset(DateTimeOffset timestamp)
	{
		_dateTimeOffset = timestamp;
	}

	public UInt64Manager GetUInt64Manager()
	{
		return _uInt64Manager;
	}

	public void SetUInt64Manager(UInt64Manager uInt64Manager)
	{
		_uInt64Manager = uInt64Manager;
	}

	public UInt64Manager GetUInt64Manager2()
	{
		return _uInt64Manager2;
	}

	public void SetUInt64Manager2(UInt64Manager uInt64Manager)
	{
		_uInt64Manager2 = uInt64Manager;
	}

	public DefaultValueRecord3 GetDefaultValueRecord3()
	{
		return _defaultValueRecord3;
	}

	public void SetDefaultValueRecord3(DefaultValueRecord3 defaultValueRecord3)
	{
		_defaultValueRecord3 = defaultValueRecord3;
	}

	public SteamId GetSteamId()
	{
		return _steamId;
	}

	public void SetSteamId(SteamId steamId)
	{
		_steamId = steamId;
	}

	public uint GetUInt32()
	{
		return _uInt32;
	}

	public void SetUInt32(uint value)
	{
		_uInt32 = value;
	}

	public UInt64Manager GetUInt64Manager3()
	{
		return _uInt64Manager3;
	}

	public void SetUInt64Manager3(UInt64Manager uInt64Manager)
	{
		_uInt64Manager3 = uInt64Manager;
	}

	public UInt64Manager GetUInt64Manager4()
	{
		return _uInt64Manager4;
	}

	public void SetUInt64Manager4(UInt64Manager uInt64Manager)
	{
		_uInt64Manager4 = uInt64Manager;
	}

	public UInt64Manager GetUInt64Manager5()
	{
		return _uInt64Manager5;
	}

	public void SetUInt64Manager5(UInt64Manager uInt64Manager)
	{
		_uInt64Manager5 = uInt64Manager;
	}

	public UInt64Manager GetUInt64Manager6()
	{
		return _uInt64Manager6;
	}

	public void SetUInt64Manager6(UInt64Manager uInt64Manager)
	{
		_uInt64Manager6 = uInt64Manager;
	}

	public DefaultValueRecord3 GetDefaultValueRecord32()
	{
		return _defaultValueRecord32;
	}

	public void SetDefaultValueRecord32(DefaultValueRecord3 defaultValueRecord3)
	{
		_defaultValueRecord32 = defaultValueRecord3;
	}

	public NameKind3 GetNameKind3()
	{
		return _nameKind3;
	}

	public void SetNameKind3(NameKind3 nameKind3)
	{
		_nameKind3 = nameKind3;
	}

	public NameKind5 GetNameKind5()
	{
		return _nameKind5;
	}

	public void SetNameKind5(NameKind5 nameKind5)
	{
		_nameKind5 = nameKind5;
	}

	public DateTimeOffset GetDateTimeOffset2()
	{
		return _dateTimeOffset2;
	}

	public void SetDateTimeOffset2(DateTimeOffset timestamp)
	{
		_dateTimeOffset2 = timestamp;
	}

	public bool GetFlag()
	{
		return _flag;
	}

	public void SetFlag(bool enabled)
	{
		_flag = enabled;
	}

	public IReadOnlyDictionary<DefaultValueRecord, DefaultValueRecordManager2> GetReadOnlyDictionary()
	{
		return _readOnlyDictionary;
	}

	public void SetReadOnlyDictionary(IReadOnlyDictionary<DefaultValueRecord, DefaultValueRecordManager2> map)
	{
		_readOnlyDictionary = map;
	}

	public IReadOnlyDictionary<DefaultValueRecord, ValueRecord4> GetReadOnlyDictionary2()
	{
		return _readOnlyDictionary2;
	}

	public void SetReadOnlyDictionary2(IReadOnlyDictionary<DefaultValueRecord, ValueRecord4> map)
	{
		_readOnlyDictionary2 = map;
	}

	public IReadOnlyDictionary<DefaultValueRecord, DefaultValueRecord4> GetReadOnlyDictionary3()
	{
		return _readOnlyDictionary3;
	}

	public void SetReadOnlyDictionary3(IReadOnlyDictionary<DefaultValueRecord, DefaultValueRecord4> map)
	{
		_readOnlyDictionary3 = map;
	}

	public IReadOnlyDictionary<string, string> GetReadOnlyDictionary4()
	{
		return _readOnlyDictionary4;
	}

	public void SetReadOnlyDictionary4(IReadOnlyDictionary<string, string> map)
	{
		_readOnlyDictionary4 = map;
	}

	public IReadOnlyDictionary<string, string> GetReadOnlyDictionary5()
	{
		return _readOnlyDictionary5;
	}

	public void SetReadOnlyDictionary5(IReadOnlyDictionary<string, string> map)
	{
		_readOnlyDictionary5 = map;
	}

	public BoosterX.Core.ValueModel<NameModel21> GetValueModel()
	{
		return AppStateHelper.ResolveValueModel(GetAbsolutePath());
	}

	public AbsolutePath GetAbsolutePath3()
	{
		return GetAbsolutePath().CreateAbsolutePath2().CreateAbsolutePath(_valueRecord43).CreateAbsolutePathString("appworkshop_" + GetDefaultValueRecord4().Value.ToString(CultureInfo.InvariantCulture) + ".acf");
	}

	public IReadOnlyDictionary<DefaultValueRecord4, DefaultValueRecordManager2> GetReadOnlyDictionary6()
	{
		return GetReadOnlyDictionary().Where((KeyValuePair<DefaultValueRecord, DefaultValueRecordManager2> keyValuePair3) => keyValuePair3.Value.GetDefaultValueRecord4() != DefaultValueRecord4.DefaultValue).ToDictionary((KeyValuePair<DefaultValueRecord, DefaultValueRecordManager2> keyValuePair4) => keyValuePair4.Value.GetDefaultValueRecord4(), (KeyValuePair<DefaultValueRecord, DefaultValueRecordManager2> keyValuePair5) => keyValuePair5.Value);
	}

	public string GetText()
	{
		return GetDefaultValueRecord3().GetText();
	}

	public string GetText2()
	{
		if (!(GetDefaultValueRecord32() == DefaultValueRecord3.DefaultValue))
		{
			return GetDefaultValueRecord32().GetText();
		}
		return null;
	}

	public AbsolutePath ResolveAbsolutePath(AbsolutePath absolutePath)
	{
		return SteamLibraryLocator.ResolveAbsolutePath2(absolutePath, GetSteamId()).CreateAbsolutePathString(GetDefaultValueRecord4().Value.ToString(CultureInfo.InvariantCulture));
	}

	public AbsolutePath GetAbsolutePath4()
	{
		return GetAbsolutePath().CreateAbsolutePath2().CreateAbsolutePath(_valueRecord42).CreateAbsolutePathString(GetDefaultValueRecord4().Value.ToString(CultureInfo.InvariantCulture));
	}

	public AbsolutePath GetAbsolutePath5()
	{
		return GetAbsolutePath().CreateAbsolutePath2().CreateAbsolutePath(_valueRecord44).CreateAbsolutePathString(GetDefaultValueRecord4().Value.ToString(CultureInfo.InvariantCulture));
	}

	public bool Matches(NameModel21 nameModel21)
	{
		if (nameModel21 == null)
		{
			return false;
		}
		if (GetDefaultValueRecord4() != nameModel21.GetDefaultValueRecord4())
		{
			return false;
		}
		if (GetNameKind4() != nameModel21.GetNameKind4())
		{
			return false;
		}
		if (!string.Equals(Name, nameModel21.Name, StringComparison.Ordinal))
		{
			return false;
		}
		if (GetNameKind2() != nameModel21.GetNameKind2())
		{
			return false;
		}
		if (GetAbsolutePath2() != nameModel21.GetAbsolutePath2())
		{
			return false;
		}
		if (GetDateTimeOffset() != nameModel21.GetDateTimeOffset())
		{
			return false;
		}
		if (GetUInt64Manager() != nameModel21.GetUInt64Manager())
		{
			return false;
		}
		if (GetUInt64Manager2() != nameModel21.GetUInt64Manager2())
		{
			return false;
		}
		if (GetDefaultValueRecord3() != nameModel21.GetDefaultValueRecord3())
		{
			return false;
		}
		if (GetSteamId() != nameModel21.GetSteamId())
		{
			return false;
		}
		if (GetUInt32() != nameModel21.GetUInt32())
		{
			return false;
		}
		if (GetUInt64Manager3() != nameModel21.GetUInt64Manager3())
		{
			return false;
		}
		if (GetUInt64Manager4() != nameModel21.GetUInt64Manager4())
		{
			return false;
		}
		if (GetUInt64Manager5() != nameModel21.GetUInt64Manager5())
		{
			return false;
		}
		if (GetUInt64Manager6() != nameModel21.GetUInt64Manager6())
		{
			return false;
		}
		if (GetDefaultValueRecord32() != nameModel21.GetDefaultValueRecord32())
		{
			return false;
		}
		if (GetNameKind3() != nameModel21.GetNameKind3())
		{
			return false;
		}
		if (GetNameKind5() != nameModel21.GetNameKind5())
		{
			return false;
		}
		if (GetDateTimeOffset2() != nameModel21.GetDateTimeOffset2())
		{
			return false;
		}
		if (GetFlag() != nameModel21.GetFlag())
		{
			return false;
		}
		if (!GetReadOnlyDictionary().SequenceEqual(nameModel21.GetReadOnlyDictionary()))
		{
			return false;
		}
		if (!GetReadOnlyDictionary2().SequenceEqual(nameModel21.GetReadOnlyDictionary2()))
		{
			return false;
		}
		if (!GetReadOnlyDictionary3().SequenceEqual(nameModel21.GetReadOnlyDictionary3()))
		{
			return false;
		}
		if (!GetReadOnlyDictionary4().SequenceEqual(nameModel21.GetReadOnlyDictionary4()))
		{
			return false;
		}
		if (!GetReadOnlyDictionary5().SequenceEqual(nameModel21.GetReadOnlyDictionary5()))
		{
			return false;
		}
		return true;
	}

	public override int GetHashCode()
	{
		Int32Data int32Data = default(Int32Data);
		int32Data.RunAction(GetAbsolutePath());
		int32Data.RunAction(GetDefaultValueRecord4());
		int32Data.RunAction((int)GetNameKind4());
		int32Data.RunAction(Name);
		int32Data.RunAction((int)GetNameKind2());
		int32Data.RunAction(GetAbsolutePath2());
		int32Data.RunAction(GetDateTimeOffset());
		int32Data.RunAction(GetUInt64Manager());
		int32Data.RunAction(GetUInt64Manager2());
		int32Data.RunAction(GetDefaultValueRecord3());
		int32Data.RunAction(GetSteamId());
		int32Data.RunAction(GetUInt32());
		int32Data.RunAction(GetUInt64Manager3());
		int32Data.RunAction(GetUInt64Manager4());
		int32Data.RunAction(GetUInt64Manager5());
		int32Data.RunAction(GetUInt64Manager6());
		int32Data.RunAction(GetDefaultValueRecord32());
		int32Data.RunAction((int)GetNameKind3());
		int32Data.RunAction((int)GetNameKind5());
		int32Data.RunAction(GetDateTimeOffset2());
		int32Data.RunAction(GetFlag());
		int32Data.RunAction(GetReadOnlyDictionary());
		int32Data.RunAction(GetReadOnlyDictionary2());
		int32Data.RunAction(GetReadOnlyDictionary3());
		int32Data.RunAction(GetReadOnlyDictionary4());
		int32Data.RunAction(GetReadOnlyDictionary5());
		return int32Data.GetNumber();
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder("{ ");
		stringBuilder.Append(string.Format("{0} = {1}, ", "AppId", GetDefaultValueRecord4()));
		stringBuilder.Append("Name = " + Name + ", ");
		stringBuilder.Append(string.Format("{0} = {1}", "InstallationDirectory", GetAbsolutePath2()));
		stringBuilder.Append(" }");
		return stringBuilder.ToString();
	}
}
