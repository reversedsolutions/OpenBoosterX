using System;
using System.Collections.Generic;
using System.Linq;

namespace BoosterX.Core;

internal class TitleModelEntry
{
	private IList<TitleModel5> _items;

	public TitleModelEntry()
	{
		SetList(new List<TitleModel5>());
	}

	public IList<TitleModel5> GetList()
	{
		return _items;
	}

	protected void SetList(IList<TitleModel5> items)
	{
		_items = items;
	}

	public virtual TitleModel5 ResolveTitleModel5(string value)
	{
		TitleModel5 titleModel54 = GetList().SingleOrDefault((TitleModel5 titleModel52) => string.Equals(titleModel52.Id, value, StringComparison.Ordinal));
		if (titleModel54 == null)
		{
			titleModel54 = GetList().SingleOrDefault((TitleModel5 titleModel53) => string.Equals(titleModel53.GetText4(), value, StringComparison.Ordinal));
		}
		return titleModel54;
	}
}
