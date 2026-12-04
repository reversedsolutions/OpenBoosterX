using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using BoosterX.Internal.Json;

namespace BoosterX.Core;

internal class IsReadOnlyModel<T> : IEnumerable, IList, IEnumerable<T>, ICollection<T>, ICollection, IIsReadOnlyModel
{
	private readonly IList _list;

	private readonly ICollection<T> _collection;

	private object _state;

	public virtual int Count
	{
		get
		{
			if (_collection != null)
			{
				return _collection.Count;
			}
			return _list.Count;
		}
	}

	public virtual bool IsReadOnly
	{
		get
		{
			if (_collection != null)
			{
				return _collection.IsReadOnly;
			}
			return _list.IsReadOnly;
		}
	}

	object IList.this[int index]
	{
		get
		{
			if (_collection != null)
			{
				throw new InvalidOperationException("Wrapped ICollection<T> does not support indexer.");
			}
			return _list[index];
		}
		set
		{
			if (_collection != null)
			{
				throw new InvalidOperationException("Wrapped ICollection<T> does not support indexer.");
			}
			RunAction(value);
			_list[index] = (T)value;
		}
	}

	bool IList.IsFixedSize
	{
		get
		{
			if (_collection != null)
			{
				return _collection.IsReadOnly;
			}
			return _list.IsFixedSize;
		}
	}

	bool ICollection.IsSynchronized => false;

	object ICollection.SyncRoot
	{
		get
		{
			if (_state == null)
			{
				Interlocked.CompareExchange(ref _state, new object(), null);
			}
			return _state;
		}
	}

	public object Value => ((object)_collection) ?? ((object)_list);

	public IsReadOnlyModel(IList list)
	{
		ValidationUtils.ArgumentNotNull(list, "list");
		if (list is ICollection<T> collection)
		{
			_collection = collection;
		}
		else
		{
			_list = list;
		}
	}

	public IsReadOnlyModel(ICollection<T> items)
	{
		ValidationUtils.ArgumentNotNull(items, "list");
		_collection = items;
	}

	public virtual void Add(T item)
	{
		if (_collection != null)
		{
			_collection.Add(item);
		}
		else
		{
			_list.Add(item);
		}
	}

	void ICollection<T>.Add(T item)
	{

		this.Add(item);
	}

	public virtual void Clear()
	{
		if (_collection != null)
		{
			_collection.Clear();
		}
		else
		{
			_list.Clear();
		}
	}

	void IList.Clear()
	{

		this.Clear();
	}

	void ICollection<T>.Clear()
	{

		this.Clear();
	}

	public virtual bool Contains(T item)
	{
		if (_collection != null)
		{
			return _collection.Contains(item);
		}
		return _list.Contains(item);
	}

	bool ICollection<T>.Contains(T item)
	{

		return this.Contains(item);
	}

	public virtual void CopyTo(T[] items, int count)
	{
		if (_collection != null)
		{
			_collection.CopyTo(items, count);
		}
		else
		{
			_list.CopyTo(items, count);
		}
	}

	void ICollection<T>.CopyTo(T[] items, int count)
	{

		this.CopyTo(items, count);
	}

	public virtual bool Remove(T item)
	{
		if (_collection != null)
		{
			return _collection.Remove(item);
		}
		bool num = _list.Contains(item);
		if (num)
		{
			_list.Remove(item);
		}
		return num;
	}

	bool ICollection<T>.Remove(T item)
	{

		return this.Remove(item);
	}

	public virtual IEnumerator<T> GetEnumerator()
	{
		IEnumerable<T> collection = _collection;
		return (collection ?? _list.Cast<T>()).GetEnumerator();
	}

	IEnumerator<T> IEnumerable<T>.GetEnumerator()
	{

		return this.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		IEnumerable collection = _collection;
		return (collection ?? _list).GetEnumerator();
	}

	int IList.Add(object value)
	{
		RunAction(value);
		Add((T)value);
		return Count - 1;
	}

	bool IList.Contains(object value)
	{
		if (Validate(value))
		{
			return Contains((T)value);
		}
		return false;
	}

	int IList.IndexOf(object value)
	{
		if (_collection != null)
		{
			throw new InvalidOperationException("Wrapped ICollection<T> does not support IndexOf.");
		}
		if (Validate(value))
		{
			return _list.IndexOf((T)value);
		}
		return -1;
	}

	void IList.RemoveAt(int value)
	{
		if (_collection != null)
		{
			throw new InvalidOperationException("Wrapped ICollection<T> does not support RemoveAt.");
		}
		_list.RemoveAt(value);
	}

	void IList.Insert(int value, object target)
	{
		if (_collection != null)
		{
			throw new InvalidOperationException("Wrapped ICollection<T> does not support Insert.");
		}
		RunAction(target);
		_list.Insert(value, (T)target);
	}

	void IList.Remove(object value)
	{
		if (Validate(value))
		{
			Remove((T)value);
		}
	}

	void ICollection.CopyTo(Array array, int count)
	{
		CopyTo((T[])array, count);
	}

	private static void RunAction(object value)
	{
		if (!Validate(value))
		{
			throw new ArgumentException("The value '{0}' is not of type '{1}' and cannot be used in this generic collection.".FormatTextString(CultureInfo.InvariantCulture, value, typeof(T)), "value");
		}
	}

	private static bool Validate(object value)
	{
		if (!(value is T) && (value != null || (typeof(T).IsValidType10() && !ReflectionUtils.IsValidType3(typeof(T)))))
		{
			return false;
		}
		return true;
	}
}
