using System.Collections.Generic;
using System.Linq;
using BoosterX.UI;

namespace BoosterX.Core;

internal sealed class StableIdModelManager
{
	private StableIdModel _stableIdModel;

	private readonly List<KindModel> _list = new List<KindModel>();

	private readonly List<ProcessIdModel2> _list2 = new List<ProcessIdModel2>();

	private readonly List<KeyModel4> _list3 = new List<KeyModel4>();

	private readonly List<StableIdModel> _list4 = new List<StableIdModel>();

	private bool _flag;

	public StableIdModel GetStableIdModel()
	{
		return _stableIdModel;
	}

	public void SetStableIdModel(StableIdModel stableIdModel)
	{
		_stableIdModel = stableIdModel;
	}

	public List<KindModel> GetList()
	{
		return _list;
	}

	public List<ProcessIdModel2> GetList2()
	{
		return _list2;
	}

	public List<KeyModel4> GetList3()
	{
		return _list3;
	}

	public List<StableIdModel> GetList4()
	{
		return _list4;
	}

	public bool GetFlag()
	{
		return _flag;
	}

	public void SetFlag(bool enabled)
	{
		_flag = enabled;
	}

	public int CreateInt32()
	{
		return GetList().Count(delegate(KindModel kindModel3)
		{
			ProcessMode kind = kindModel3.Kind;
			return (uint)kind <= 1u;
		});
	}

	public long CreateInt64()
	{
		return GetList().Sum((KindModel kindModel4) => kindModel4.GetNumber());
	}

	public ulong CreateUInt64()
	{
		return GetList().Aggregate(0uL, (ulong value5, KindModel kindModel5P1) => value5 + kindModel5P1.GetUInt64());
	}

	public int CalculateValue()
	{
		return GetList2().Count;
	}

	public bool Validate()
	{
		if (!GetList4().Any((StableIdModel stableIdModel6) => stableIdModel6?.IsUninstallable ?? false))
		{
			return GetStableIdModel()?.IsUninstallable ?? false;
		}
		return true;
	}

	public bool Validate2()
	{
		return GetList3().Count > 0;
	}

	public bool Validate3()
	{
		if (GetList3().Count != 0)
		{
			return GetList3().Any((KeyModel4 keyModel47) => keyModel47.IsEnabled);
		}
		return true;
	}
}
