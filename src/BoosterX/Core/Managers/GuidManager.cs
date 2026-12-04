using System;
using System.Collections.Generic;
using System.Linq;
using BoosterX.UI;

namespace BoosterX.Core;

internal sealed class GuidManager
{
	private Guid _guid;

	private IReadOnlyList<StatusModel2> _items = Array.Empty<StatusModel2>();

	private bool _flag;

	private bool _flag2;

	public Guid GetGuid()
	{
		return _guid;
	}

	public void SetGuid(Guid id)
	{
		_guid = id;
	}

	public IReadOnlyList<StatusModel2> GetReadOnlyList()
	{
		return _items;
	}

	public void SetStatusModel2(IReadOnlyList<StatusModel2> items)
	{
		_items = items;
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

	public bool Validate()
	{
		if (GetReadOnlyList().Count > 0)
		{
			return GetReadOnlyList().All((StatusModel2 statusModel23) => statusModel23.Status == BoosterX.UI.BlockedMode.Accepted);
		}
		return false;
	}

	internal IReadOnlyList<CoreController10> GetCoreController10()
	{
		return StatusModelHelper2.ResolveCoreController10(GetReadOnlyList());
	}

	internal bool Validate2()
	{
		if (GetReadOnlyList().Any((StatusModel2 statusModel24) => statusModel24.Status == BoosterX.UI.BlockedMode.Accepted))
		{
			return !Validate();
		}
		return false;
	}
}
