using System;
using System.Collections.Generic;
using System.Linq;

namespace BoosterX.Core;

internal sealed class GuidManager4
{
	private Guid _guid;

	private string _text;

	private Guid? _nullable;

	private Guid? _nullable2;

	private IReadOnlyList<TitleModel> _items = Array.Empty<TitleModel>();

	public Guid GetGuid()
	{
		return _guid;
	}

	public void SetGuid(Guid id)
	{
		_guid = id;
	}

	public string GetText()
	{
		return _text;
	}

	public void SetText(string value)
	{
		_text = value;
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

	public IReadOnlyList<TitleModel> GetReadOnlyList()
	{
		return _items;
	}

	public void SetTitleModel(IReadOnlyList<TitleModel> items)
	{
		_items = items;
	}

	public TitleModel CreateTitleModel(string value)
	{
		return GetReadOnlyList().FirstOrDefault((TitleModel titleModel2) => string.Equals(titleModel2.GetText(), value, StringComparison.Ordinal));
	}

	public bool CreateBoolean(TitleKind2 titleKind2)
	{
		return GetReadOnlyList().Any((TitleModel titleModel4) => titleModel4.Validate() && (titleModel4.GetTitleKind2() & titleKind2) != 0);
	}
}
