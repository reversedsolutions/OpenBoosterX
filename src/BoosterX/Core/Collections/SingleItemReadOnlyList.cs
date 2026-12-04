using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BoosterX.Core;

internal sealed class SingleItemReadOnlyList<T> : IEnumerable, IList, IEnumerable<T>, IReadOnlyCollection<T>, IReadOnlyList<T>, ICollection<T>, IList<T>, ICollection
{
	[CompilerGenerated]
	private sealed class Enumerator : IDisposable, IEnumerator, IEnumerator<T>
	{
		private readonly T _value;

		private bool isEnabled;

		object IEnumerator.Current => _value;

		T IEnumerator<T>.Current => _value;

		public Enumerator(T item1)
		{
			_value = item1;
		}

		bool IEnumerator.MoveNext()
		{
			if (!isEnabled)
			{
				isEnabled = true;
				return true;
			}
			return false;
		}

		void IEnumerator.Reset()
		{
			isEnabled = false;
		}

		void IDisposable.Dispose()
		{
		}
	}

	private readonly T __value;

	int ICollection.Count => 1;

	bool ICollection.IsSynchronized => false;

	object ICollection.SyncRoot => this;

	object IList.this[int index]
	{
		get
		{
			if (index != 0)
			{
				throw new IndexOutOfRangeException();
			}
			return __value;
		}
		set
		{
			throw new NotSupportedException();
		}
	}

	bool IList.IsFixedSize => true;

	bool IList.IsReadOnly => true;

	int IReadOnlyCollection<T>.Count => 1;

	T IReadOnlyList<T>.this[int index]
	{
		get
		{
			if (index != 0)
			{
				throw new IndexOutOfRangeException();
			}
			return __value;
		}
	}

	int ICollection<T>.Count => 1;

	bool ICollection<T>.IsReadOnly => true;

	T IList<T>.this[int index]
	{
		get
		{
			if (index != 0)
			{
				throw new IndexOutOfRangeException();
			}
			return __value;
		}
		set
		{
			throw new NotSupportedException();
		}
	}

	public SingleItemReadOnlyList(T item)
	{
		__value = item;
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return new Enumerator(__value);
	}

	void ICollection.CopyTo(Array array, int count)
	{
		array.SetValue(__value, count);
	}

	int IList.Add(object value)
	{
		throw new NotSupportedException();
	}

	void IList.Clear()
	{
		throw new NotSupportedException();
	}

	bool IList.Contains(object value)
	{
		return EqualityComparer<T>.Default.Equals(__value, (T)value);
	}

	int IList.IndexOf(object value)
	{
		if (!EqualityComparer<T>.Default.Equals(__value, (T)value))
		{
			return -1;
		}
		return 0;
	}

	void IList.Insert(int value, object target)
	{
		throw new NotSupportedException();
	}

	void IList.Remove(object value)
	{
		throw new NotSupportedException();
	}

	void IList.RemoveAt(int value)
	{
		throw new NotSupportedException();
	}

	IEnumerator<T> IEnumerable<T>.GetEnumerator()
	{
		return new Enumerator(__value);
	}

	void ICollection<T>.Add(T item)
	{
		throw new NotSupportedException();
	}

	void ICollection<T>.Clear()
	{
		throw new NotSupportedException();
	}

	bool ICollection<T>.Contains(T item)
	{
		return EqualityComparer<T>.Default.Equals(__value, item);
	}

	void ICollection<T>.CopyTo(T[] items, int count)
	{
		items[count] = __value;
	}

	bool ICollection<T>.Remove(T item)
	{
		throw new NotSupportedException();
	}

	int IList<T>.IndexOf(T item)
	{
		if (!EqualityComparer<T>.Default.Equals(__value, item))
		{
			return -1;
		}
		return 0;
	}

	void IList<T>.Insert(int value, T item2)
	{
		throw new NotSupportedException();
	}

	void IList<T>.RemoveAt(int value)
	{
		throw new NotSupportedException();
	}
}
