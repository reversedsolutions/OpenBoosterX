using System.Collections.Generic;
using System.Linq;
using System.Text;
using BoosterX.Modules.Common.Utils.GameFinder;

namespace BoosterX.Core;

internal sealed class AbsolutePathManager3
{
	private AbsolutePath _absolutePath;

	private SteamId _steamId;

	private IReadOnlyDictionary<DefaultValueRecord4, DefaultValueRecordManager3> _readOnlyDictionary;

	private AbsolutePath? _nullable;

	public AbsolutePath GetAbsolutePath()
	{
		return _absolutePath;
	}

	public void SetAbsolutePath(AbsolutePath absolutePath)
	{
		_absolutePath = absolutePath;
	}

	public SteamId GetSteamId()
	{
		return _steamId;
	}

	public void SetSteamId(SteamId steamId)
	{
		_steamId = steamId;
	}

	public IReadOnlyDictionary<DefaultValueRecord4, DefaultValueRecordManager3> GetReadOnlyDictionary()
	{
		return _readOnlyDictionary;
	}

	public void SetReadOnlyDictionary(IReadOnlyDictionary<DefaultValueRecord4, DefaultValueRecordManager3> map)
	{
		_readOnlyDictionary = map;
	}

	public AbsolutePath? GetNullable()
	{
		return _nullable;
	}

	public void SetNullable(AbsolutePath? absolutePath)
	{
		_nullable = absolutePath;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder("{ ");
		stringBuilder.Append($"ConfigPath = {GetAbsolutePath()}, ");
		stringBuilder.Append($"User = {GetSteamId()}");
		stringBuilder.Append(" }");
		return stringBuilder.ToString();
	}

	public bool IsValidAbsolutePathManager3(AbsolutePathManager3 absolutePathManager3)
	{
		if (absolutePathManager3 == null)
		{
			return false;
		}
		if (GetSteamId() != absolutePathManager3.GetSteamId())
		{
			return false;
		}
		if (!GetReadOnlyDictionary().SequenceEqual(absolutePathManager3.GetReadOnlyDictionary()))
		{
			return false;
		}
		if (GetNullable() != absolutePathManager3.GetNullable())
		{
			return false;
		}
		return true;
	}

	public override int GetHashCode()
	{
		Int32Data int32Data = default(Int32Data);
		int32Data.RunAction(GetSteamId());
		int32Data.RunAction(GetReadOnlyDictionary());
		int32Data.RunAction(GetNullable());
		return int32Data.GetNumber();
	}
}
