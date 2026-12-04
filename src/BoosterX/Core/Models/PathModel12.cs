using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using BoosterX.Modules.Common.Utils.GameFinder;

namespace BoosterX.Core;

internal sealed class PathModel12
{
	private UInt64Manager _uInt64Manager = UInt64Manager.GetInstance();

	private IReadOnlyDictionary<DefaultValueRecord4, UInt64Manager> _readOnlyDictionary = ImmutableDictionary<DefaultValueRecord4, UInt64Manager>.Empty;

	public static readonly ValueRecord4 ValueRecord4 = "steamapps";

	public AbsolutePath Path { get; set; }

	public string Label { get; set; } = string.Empty;


	public UInt64Manager GetUInt64Manager()
	{
		return _uInt64Manager;
	}

	public void SetUInt64Manager(UInt64Manager uInt64Manager)
	{
		_uInt64Manager = uInt64Manager;
	}

	public IReadOnlyDictionary<DefaultValueRecord4, UInt64Manager> GetReadOnlyDictionary()
	{
		return _readOnlyDictionary;
	}

	public void SetReadOnlyDictionary(IReadOnlyDictionary<DefaultValueRecord4, UInt64Manager> map)
	{
		_readOnlyDictionary = map;
	}

	public UInt64Manager GetUInt64Manager2()
	{
		return GetReadOnlyDictionary().Values.ResolveUInt64Manager();
	}

	public UInt64Manager GetUInt64Manager3()
	{
		return GetUInt64Manager() - GetUInt64Manager2();
	}

	public IEnumerable<AbsolutePath> GetAbsolutePath()
	{
		AbsolutePath absolutePath = Path.CreateAbsolutePath(ValueRecord4);
		if (!absolutePath.Validate())
		{
			return Enumerable.Empty<AbsolutePath>();
		}
		return absolutePath.ResolveAbsolutePath("*.acf", flag: false);
	}

	public bool Matches(PathModel12 pathModel12)
	{
		if (pathModel12 == null)
		{
			return false;
		}
		if (!Path.Equals(pathModel12.Path))
		{
			return false;
		}
		if (!Label.Equals(pathModel12.Label, StringComparison.Ordinal))
		{
			return false;
		}
		if (!GetUInt64Manager().Equals(pathModel12.GetUInt64Manager()))
		{
			return false;
		}
		if (!GetReadOnlyDictionary().SequenceEqual(pathModel12.GetReadOnlyDictionary()))
		{
			return false;
		}
		return true;
	}

	public override int GetHashCode()
	{
		Int32Data int32Data = default(Int32Data);
		int32Data.RunAction(Path);
		int32Data.RunAction(Label);
		int32Data.RunAction(GetUInt64Manager());
		int32Data.RunAction(GetReadOnlyDictionary());
		return int32Data.GetNumber();
	}

	public override string ToString()
	{
		return Path.GetText3();
	}
}
