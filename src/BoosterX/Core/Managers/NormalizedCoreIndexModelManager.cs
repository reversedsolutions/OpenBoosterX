using System;
using System.Collections.Generic;
using System.Linq;

namespace BoosterX.Core;

internal sealed class NormalizedCoreIndexModelManager
{
	private IReadOnlyList<NormalizedCoreIndexModel> _items = Array.Empty<NormalizedCoreIndexModel>();

	private IReadOnlyList<Int64Handler5> _readOnlyList2 = Array.Empty<Int64Handler5>();

	private string _text;

	private bool _flag;

	private string _text2;

	private string _text3;

	public IReadOnlyList<NormalizedCoreIndexModel> GetReadOnlyList()
	{
		return _items;
	}

	public void SetNormalizedCoreIndexModel(IReadOnlyList<NormalizedCoreIndexModel> items)
	{
		_items = items;
	}

	public IReadOnlyList<Int64Handler5> GetReadOnlyList2()
	{
		return _readOnlyList2;
	}

	public void SetInt64Handler5(IReadOnlyList<Int64Handler5> items)
	{
		_readOnlyList2 = items;
	}

	public string GetText()
	{
		return _text;
	}

	public void SetText(string value)
	{
		_text = value;
	}

	public bool GetFlag()
	{
		return _flag;
	}

	public void SetFlag(bool enabled)
	{
		_flag = enabled;
	}

	public string GetText2()
	{
		return _text2;
	}

	public void SetTextString(string value)
	{
		_text2 = value;
	}

	public string GetText3()
	{
		return _text3;
	}

	public void SetText2(string value)
	{
		_text3 = value;
	}

	public IReadOnlyList<GroupModel> CreateGroupModel()
	{
		return GetReadOnlyList().SelectMany((NormalizedCoreIndexModel normalizedCore3) => normalizedCore3.LogicalProcessors).ToArray();
	}

	public bool TryGetValue(uint value, out NormalizedCoreIndexModel normalizedCoreIndexModel)
	{
		if (!GetFlag())
		{
			normalizedCoreIndexModel = null;
			return false;
		}
		normalizedCoreIndexModel = GetReadOnlyList().FirstOrDefault((NormalizedCoreIndexModel normalizedCore5) => normalizedCore5.LogicalProcessors.Any((GroupModel groupModel6) => groupModel6.ApicId == value));
		return normalizedCoreIndexModel != null;
	}
}
