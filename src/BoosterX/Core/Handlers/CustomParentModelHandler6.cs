using System;
using System.Collections.Generic;

namespace BoosterX.Core;

internal sealed class CustomParentModelHandler6 : ParentModelHandler6
{
	private List<ParentModelHandler6> _items;

	public CustomParentModelHandler6(BoosterXOptionKind22 boosterXOptionKind22)
		: base(boosterXOptionKind22)
	{
		SetList(new List<ParentModelHandler6>());
	}

	public List<ParentModelHandler6> GetList()
	{
		return _items;
	}

	public void SetList(List<ParentModelHandler6> items)
	{
		_items = items;
	}

	public override bool IsValidParentModel(ParentModel parentModel, ParentModel parentModel2, TimeSpanEntry timeSpanEntry)
	{
		switch (_boosterXOptionKind22)
		{
		default:
			throw new ArgumentOutOfRangeException();
		case (BoosterXOptionKind22)9:
			foreach (ParentModelHandler6 item in GetList())
			{
				if (item.IsValidParentModel(parentModel, parentModel2, timeSpanEntry))
				{
					return true;
				}
			}
			return false;
		case (BoosterXOptionKind22)8:
			foreach (ParentModelHandler6 item2 in GetList())
			{
				if (!item2.IsValidParentModel(parentModel, parentModel2, timeSpanEntry))
				{
					return false;
				}
			}
			return true;
		}
	}
}
