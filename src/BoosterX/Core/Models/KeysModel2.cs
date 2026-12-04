using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using BoosterX.Internal.Json;

namespace BoosterX.Core;

internal sealed class KeysModel2<T, T1> : IEnumerable, IDictionary<T, T1>, ICollection<KeyValuePair<T, T1>>, IEnumerable<KeyValuePair<T, T1>>, IDictionary, ICollection, IKeysModel
{
	[CompilerGenerated]
	private struct Enumerator<T2, T3> : IEnumerator, IDictionaryEnumerator
	{
		private readonly IEnumerator<KeyValuePair<T2, T3>> enumerator;

		public System.Collections.DictionaryEntry Entry => (System.Collections.DictionaryEntry)Current;

		public object Key => Entry.Key;

		public object Value => Entry.Value;

		public object Current => new System.Collections.DictionaryEntry(enumerator.Current.Key, enumerator.Current.Value);

		public Enumerator(IEnumerator<KeyValuePair<T2, T3>> enumerator4)
		{
			ValidationUtils.ArgumentNotNull(enumerator4, "e");
			enumerator = enumerator4;
		}

		public bool MoveNext()
		{
			return enumerator.MoveNext();
		}

		bool IEnumerator.MoveNext()
		{

			return this.MoveNext();
		}

		public void Reset()
		{
			enumerator.Reset();
		}

		void IEnumerator.Reset()
		{

			this.Reset();
		}
	}

	private readonly IDictionary _dictionary;

	private readonly IDictionary<T, T1> _cache;

	private readonly IReadOnlyDictionary<T, T1> _readOnlyDictionary;

	private object _state;

	public ICollection<T> Keys
	{
		get
		{
			if (_dictionary != null)
			{
				return _dictionary.Keys.Cast<T>().ToList();
			}
			if (_readOnlyDictionary != null)
			{
				return _readOnlyDictionary.Keys.ToList();
			}
			return GetDictionary().Keys;
		}
	}

	public ICollection<T1> Values
	{
		get
		{
			if (_dictionary != null)
			{
				return _dictionary.Values.Cast<T1>().ToList();
			}
			if (_readOnlyDictionary != null)
			{
				return _readOnlyDictionary.Values.ToList();
			}
			return GetDictionary().Values;
		}
	}

	public T1 this[T item]
	{
		get
		{
			if (_dictionary != null)
			{
				return (T1)_dictionary[item];
			}
			if (_readOnlyDictionary != null)
			{
				return _readOnlyDictionary[item];
			}
			return GetDictionary()[item];
		}
		set
		{
			if (_dictionary != null)
			{
				_dictionary[item] = value;
				return;
			}
			if (_readOnlyDictionary != null)
			{
				throw new NotSupportedException();
			}
			GetDictionary()[item] = value;
		}
	}

	public int Count
	{
		get
		{
			if (_dictionary != null)
			{
				return _dictionary.Count;
			}
			if (_readOnlyDictionary != null)
			{
				return _readOnlyDictionary.Count;
			}
			return GetDictionary().Count;
		}
	}

	public bool IsReadOnly
	{
		get
		{
			if (_dictionary != null)
			{
				return _dictionary.IsReadOnly;
			}
			if (_readOnlyDictionary != null)
			{
				return true;
			}
			return GetDictionary().IsReadOnly;
		}
	}

	object IDictionary.this[object key]
	{
		get
		{
			if (_dictionary != null)
			{
				return _dictionary[key];
			}
			if (_readOnlyDictionary != null)
			{
				return _readOnlyDictionary[(T)key];
			}
			return GetDictionary()[(T)key];
		}
		set
		{
			if (_dictionary != null)
			{
				_dictionary[key] = value;
				return;
			}
			if (_readOnlyDictionary != null)
			{
				throw new NotSupportedException();
			}
			GetDictionary()[(T)key] = (T1)value;
		}
	}

	bool IDictionary.IsFixedSize
	{
		get
		{
			if (_cache != null)
			{
				return false;
			}
			if (_readOnlyDictionary != null)
			{
				return true;
			}
			return _dictionary.IsFixedSize;
		}
	}

	ICollection IDictionary.Keys
	{
		get
		{
			if (_cache != null)
			{
				return _cache.Keys.ToList();
			}
			if (_readOnlyDictionary != null)
			{
				return _readOnlyDictionary.Keys.ToList();
			}
			return _dictionary.Keys;
		}
	}

	ICollection IDictionary.Values
	{
		get
		{
			if (_cache != null)
			{
				return _cache.Values.ToList();
			}
			if (_readOnlyDictionary != null)
			{
				return _readOnlyDictionary.Values.ToList();
			}
			return _dictionary.Values;
		}
	}

	bool ICollection.IsSynchronized
	{
		get
		{
			if (_dictionary != null)
			{
				return _dictionary.IsSynchronized;
			}
			return false;
		}
	}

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

	public object Value
	{
		get
		{
			if (_dictionary != null)
			{
				return _dictionary;
			}
			if (_readOnlyDictionary != null)
			{
				return _readOnlyDictionary;
			}
			return GetDictionary();
		}
	}

	public KeysModel2(IDictionary dictionary)
	{
		ValidationUtils.ArgumentNotNull(dictionary, "dictionary");
		_dictionary = dictionary;
	}

	public KeysModel2(IDictionary<T, T1> map)
	{
		ValidationUtils.ArgumentNotNull(map, "dictionary");
		_cache = map;
	}

	public KeysModel2(IReadOnlyDictionary<T, T1> map)
	{
		ValidationUtils.ArgumentNotNull(map, "dictionary");
		_readOnlyDictionary = map;
	}

	internal IDictionary<T, T1> GetDictionary()
	{
		return _cache;
	}

	public void Add(T item, T1 item2)
	{
		if (_dictionary != null)
		{
			_dictionary.Add(item, item2);
			return;
		}
		if (_cache == null)
		{
			throw new NotSupportedException();
		}
		_cache.Add(item, item2);
	}

	void IDictionary<T, T1>.Add(T item, T1 item2)
	{

		this.Add(item, item2);
	}

	public bool ContainsKey(T item)
	{
		if (_dictionary != null)
		{
			return _dictionary.Contains(item);
		}
		if (_readOnlyDictionary != null)
		{
			return _readOnlyDictionary.ContainsKey(item);
		}
		return GetDictionary().ContainsKey(item);
	}

	bool IDictionary<T, T1>.ContainsKey(T item)
	{

		return this.ContainsKey(item);
	}

	public bool Remove(T item)
	{
		if (_dictionary != null)
		{
			if (_dictionary.Contains(item))
			{
				_dictionary.Remove(item);
				return true;
			}
			return false;
		}
		if (_readOnlyDictionary != null)
		{
			throw new NotSupportedException();
		}
		return GetDictionary().Remove(item);
	}

	bool IDictionary<T, T1>.Remove(T item)
	{

		return this.Remove(item);
	}

	public bool TryGetValue(T item, out T1 item2)
	{
		if (_dictionary != null)
		{
			if (!_dictionary.Contains(item))
			{
				item2 = default(T1);
				return false;
			}
			item2 = (T1)_dictionary[item];
			return true;
		}
		if (_readOnlyDictionary != null)
		{
			throw new NotSupportedException();
		}
		return GetDictionary().TryGetValue(item, out item2);
	}

	bool IDictionary<T, T1>.TryGetValue(T item, out T1 item2)
	{

		return this.TryGetValue(item, out item2);
	}

	public void Add(KeyValuePair<T, T1> keyValuePair)
	{
		if (_dictionary != null)
		{
			((IList)_dictionary).Add(keyValuePair);
			return;
		}
		if (_readOnlyDictionary != null)
		{
			throw new NotSupportedException();
		}
		_cache?.Add(keyValuePair);
	}

	void ICollection<KeyValuePair<T, T1>>.Add(KeyValuePair<T, T1> keyValuePair)
	{

		this.Add(keyValuePair);
	}

	public void Clear()
	{
		if (_dictionary != null)
		{
			_dictionary.Clear();
			return;
		}
		if (_readOnlyDictionary != null)
		{
			throw new NotSupportedException();
		}
		GetDictionary().Clear();
	}

	void ICollection<KeyValuePair<T, T1>>.Clear()
	{

		this.Clear();
	}

	void IDictionary.Clear()
	{

		this.Clear();
	}

	public bool Contains(KeyValuePair<T, T1> keyValuePair)
	{
		if (_dictionary != null)
		{
			return ((IList)_dictionary).Contains(keyValuePair);
		}
		if (_readOnlyDictionary != null)
		{
			return _readOnlyDictionary.Contains(keyValuePair);
		}
		return GetDictionary().Contains(keyValuePair);
	}

	bool ICollection<KeyValuePair<T, T1>>.Contains(KeyValuePair<T, T1> keyValuePair)
	{

		return this.Contains(keyValuePair);
	}

	public void CopyTo(KeyValuePair<T, T1>[] keyValuePairArray, int count)
	{
		if (_dictionary != null)
		{
			foreach (System.Collections.DictionaryEntry item in _dictionary)
			{
				keyValuePairArray[count++] = new KeyValuePair<T, T1>((T)item.Key, (T1)item.Value);
			}
			return;
		}
		if (_readOnlyDictionary != null)
		{
			throw new NotSupportedException();
		}
		GetDictionary().CopyTo(keyValuePairArray, count);
	}

	void ICollection<KeyValuePair<T, T1>>.CopyTo(KeyValuePair<T, T1>[] keyValuePairArray, int count)
	{

		this.CopyTo(keyValuePairArray, count);
	}

	public bool Remove(KeyValuePair<T, T1> keyValuePair)
	{
		if (_dictionary != null)
		{
			if (_dictionary.Contains(keyValuePair.Key))
			{
				if (object.Equals(_dictionary[keyValuePair.Key], keyValuePair.Value))
				{
					_dictionary.Remove(keyValuePair.Key);
					return true;
				}
				return false;
			}
			return true;
		}
		if (_readOnlyDictionary != null)
		{
			throw new NotSupportedException();
		}
		return GetDictionary().Remove(keyValuePair);
	}

	bool ICollection<KeyValuePair<T, T1>>.Remove(KeyValuePair<T, T1> keyValuePair)
	{

		return this.Remove(keyValuePair);
	}

	public IEnumerator<KeyValuePair<T, T1>> GetEnumerator()
	{
		if (_dictionary != null)
		{
			return _dictionary.Cast<System.Collections.DictionaryEntry>().Select((System.Collections.DictionaryEntry dictionaryEntr3) => new KeyValuePair<T, T1>((T)dictionaryEntr3.Key, (T1)dictionaryEntr3.Value)).GetEnumerator();
		}
		if (_readOnlyDictionary != null)
		{
			return _readOnlyDictionary.GetEnumerator();
		}
		return GetDictionary().GetEnumerator();
	}

	IEnumerator<KeyValuePair<T, T1>> IEnumerable<KeyValuePair<T, T1>>.GetEnumerator()
	{

		return this.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	void IDictionary.Add(object value, object target)
	{
		if (_dictionary != null)
		{
			_dictionary.Add(value, target);
			return;
		}
		if (_readOnlyDictionary != null)
		{
			throw new NotSupportedException();
		}
		GetDictionary().Add((T)value, (T1)target);
	}

	IDictionaryEnumerator IDictionary.GetEnumerator()
	{
		if (_dictionary != null)
		{
			return _dictionary.GetEnumerator();
		}
		if (_readOnlyDictionary != null)
		{
			return new Enumerator<T, T1>(_readOnlyDictionary.GetEnumerator());
		}
		return new Enumerator<T, T1>(GetDictionary().GetEnumerator());
	}

	bool IDictionary.Contains(object value)
	{
		if (_cache != null)
		{
			return _cache.ContainsKey((T)value);
		}
		if (_readOnlyDictionary != null)
		{
			return _readOnlyDictionary.ContainsKey((T)value);
		}
		return _dictionary.Contains(value);
	}

	public void Remove(object value)
	{
		if (_dictionary != null)
		{
			_dictionary.Remove(value);
			return;
		}
		if (_readOnlyDictionary != null)
		{
			throw new NotSupportedException();
		}
		GetDictionary().Remove((T)value);
	}

	void IDictionary.Remove(object value)
	{

		this.Remove(value);
	}

	void ICollection.CopyTo(Array array, int count)
	{
		if (_dictionary != null)
		{
			_dictionary.CopyTo(array, count);
			return;
		}
		if (_readOnlyDictionary != null)
		{
			throw new NotSupportedException();
		}
		GetDictionary().CopyTo((KeyValuePair<T, T1>[])array, count);
	}
}
