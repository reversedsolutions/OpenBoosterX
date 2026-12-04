using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using BoosterX.Internal.Json;

namespace BoosterX.Core;

internal struct ItemRecord<T> : IEnumerable, IEnumerable<T>, BoosterX.Core.ItemModel<T>, IEquatable<BoosterX.Core.ItemRecord<T>> where T : ParentModel
{
	public static readonly BoosterX.Core.ItemRecord<T> ItemRecord2 = new BoosterX.Core.ItemRecord<T>(Enumerable.Empty<T>());

	private readonly IEnumerable<T> _enumerable;

	public BoosterX.Core.ItemModel<ParentModel> this[object key]
	{
		get
		{
			if (_enumerable == null)
			{
				return BoosterX.Core.ItemRecord<ParentModel>.ItemRecord2;
			}
			return new BoosterX.Core.ItemRecord<ParentModel>(_enumerable.Compute2<T, ParentModel>(key));
		}
	}

	public ItemRecord(IEnumerable<T> items)
	{
		ValidationUtils.ArgumentNotNull(items, "enumerable");
		_enumerable = items;
	}

	public IEnumerator<T> GetEnumerator()
	{
		return ((IEnumerable<T>)(_enumerable ?? ((object)ItemRecord2))).GetEnumerator();
	}

	IEnumerator<T> IEnumerable<T>.GetEnumerator()
	{

		return this.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	public bool Equals(BoosterX.Core.ItemRecord<T> itemRecord)
	{
		return object.Equals(_enumerable, itemRecord._enumerable);
	}

	bool IEquatable<BoosterX.Core.ItemRecord<T>>.Equals(BoosterX.Core.ItemRecord<T> itemRecord)
	{

		return this.Equals(itemRecord);
	}

	public override bool Equals(object value)
	{
		if (value is BoosterX.Core.ItemRecord<T> itemRecord)
		{
			return Equals(itemRecord);
		}
		return false;
	}

	public override int GetHashCode()
	{
		if (_enumerable == null)
		{
			return 0;
		}
		return _enumerable.GetHashCode();
	}
}
