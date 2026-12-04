using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using BoosterX.Modules.Tweaking;

namespace BoosterX.Core;

public sealed class TweakQueueManager : ITweakQueue
{
	public struct RequiresProEntry
	{
		private IBoosterXService4 _boosterXService4;

		private object __value;

		private bool _flag;

		public bool RequiresPro { get; set; }

		public readonly IBoosterXService4 GetBoosterXService4()
		{
			return _boosterXService4;
		}

		public void SetBoosterXService4(IBoosterXService4 boosterXService4)
		{
			_boosterXService4 = boosterXService4;
		}

		public readonly object GetValue()
		{
			return __value;
		}

		public void SetValue(object value)
		{
			__value = value;
		}

		public readonly bool GetFlag()
		{
			return _flag;
		}

		public void SetFlag(bool enabled)
		{
			_flag = enabled;
		}
	}

	public delegate void TypeHandler(Type type, string text, bool flag2);

	public delegate void EventCallback();

	public delegate void EventCallback2();

	private static readonly object _syncRoot = new object();

	private static TweakQueueManager _tweakQueueManager;

	private readonly Dictionary<Type, Dictionary<string, RequiresProEntry>> _cache = new Dictionary<Type, Dictionary<string, RequiresProEntry>>();

	public readonly object State = new object();

	private static readonly string _name = "default";

	private TypeHandler _typeHandler;

	private EventCallback2 _eventCallback2;

	private EventCallback _eventCallback;

	private object _state = new object();

	private TweakQueueManager()
	{
	}

	public static TweakQueueManager GetInstance()
	{
		lock (_syncRoot)
		{
			return _tweakQueueManager ?? (_tweakQueueManager = new TweakQueueManager());
		}
	}

	public void Subscribe(TypeHandler typeHandler)
	{
		TypeHandler typeHandler2 = _typeHandler;
		TypeHandler typeHandler3;
		do
		{
			typeHandler3 = typeHandler2;
			TypeHandler value = (TypeHandler)Delegate.Combine(typeHandler3, typeHandler);
			typeHandler2 = Interlocked.CompareExchange(ref _typeHandler, value, typeHandler3);
		}
		while ((object)typeHandler2 != typeHandler3);
	}

	public void Unsubscribe(TypeHandler typeHandler)
	{
		TypeHandler typeHandler2 = _typeHandler;
		TypeHandler typeHandler3;
		do
		{
			typeHandler3 = typeHandler2;
			TypeHandler value = (TypeHandler)Delegate.Remove(typeHandler3, typeHandler);
			typeHandler2 = Interlocked.CompareExchange(ref _typeHandler, value, typeHandler3);
		}
		while ((object)typeHandler2 != typeHandler3);
	}

	public void SubscribeEventCallback2(EventCallback2 eventCallback2)
	{
		EventCallback2 eventCallback3 = _eventCallback2;
		EventCallback2 eventCallback4;
		do
		{
			eventCallback4 = eventCallback3;
			EventCallback2 value = (EventCallback2)Delegate.Combine(eventCallback4, eventCallback2);
			eventCallback3 = Interlocked.CompareExchange(ref _eventCallback2, value, eventCallback4);
		}
		while ((object)eventCallback3 != eventCallback4);
	}

	public void UnsubscribeEventCallback2(EventCallback2 eventCallback2)
	{
		EventCallback2 eventCallback3 = _eventCallback2;
		EventCallback2 eventCallback4;
		do
		{
			eventCallback4 = eventCallback3;
			EventCallback2 value = (EventCallback2)Delegate.Remove(eventCallback4, eventCallback2);
			eventCallback3 = Interlocked.CompareExchange(ref _eventCallback2, value, eventCallback4);
		}
		while ((object)eventCallback3 != eventCallback4);
	}

	public void SubscribeEventCallback(EventCallback eventCallback)
	{
		EventCallback eventCallback2 = _eventCallback;
		EventCallback eventCallback3;
		do
		{
			eventCallback3 = eventCallback2;
			EventCallback value = (EventCallback)Delegate.Combine(eventCallback3, eventCallback);
			eventCallback2 = Interlocked.CompareExchange(ref _eventCallback, value, eventCallback3);
		}
		while ((object)eventCallback2 != eventCallback3);
	}

	public void UnsubscribeEventCallback(EventCallback eventCallback)
	{
		EventCallback eventCallback2 = _eventCallback;
		EventCallback eventCallback3;
		do
		{
			eventCallback3 = eventCallback2;
			EventCallback value = (EventCallback)Delegate.Remove(eventCallback3, eventCallback);
			eventCallback2 = Interlocked.CompareExchange(ref _eventCallback, value, eventCallback3);
		}
		while ((object)eventCallback2 != eventCallback3);
	}

	public bool ContainsItem<T>() where T : IBoosterXService4, new()
	{
		throw new NotImplementedException();
	}

	public bool ContainsItem2<T>() where T : IBoosterXService4, new()
	{
		throw new NotImplementedException();
	}

	public bool Validate<T>(string value) where T : IBoosterXService4, new()
	{
		throw new NotImplementedException();
	}

	public void RunAction()
	{
		throw new NotImplementedException();
	}

	void ITweakQueue.RunAction()
	{

		this.RunAction();
	}

	public T Compute<T>() where T : class, IBoosterXService4, new()
	{
		return Compute2<T>();
	}

	public T Compute2<T>() where T : class, IBoosterXService4, new()
	{
		return Compute4<T>(_name);
	}

	public T Compute3<T>(Func<T> selector, string text, bool flag2, bool flag3) where T : class, IBoosterXService4
	{
		return ComputeString(_name, selector, text, flag2, flag3);
	}

	public bool Validate2<T>() where T : class, IBoosterXService4
	{
		return ValidateString<T>(_name);
	}

	public T ComputeString<T>(string value, Func<T> selector, object obj2, bool flag3, bool flag4) where T : class, IBoosterXService4
	{
		Type typeFromHandle = typeof(T);
		T result;
		lock (State)
		{
			if (!_cache.ContainsKey(typeFromHandle))
			{
				_cache.Add(typeFromHandle, new Dictionary<string, RequiresProEntry>());
			}
			Dictionary<string, RequiresProEntry> dictionary = _cache[typeFromHandle];
			RequiresProEntry value2 = default(RequiresProEntry);
			value2.SetBoosterXService4(selector());
			value2.SetValue(obj2);
			value2.RequiresPro = flag3;
			value2.SetFlag(flag4);
			dictionary[value] = value2;
			result = _cache[typeFromHandle][value].GetBoosterXService4() as T;
		}
		RunAction2();
		ApplyType(typeFromHandle, value, flag2: true);
		return result;
	}

	public void RunAction2()
	{
		lock (_state)
		{
			_eventCallback2?.Invoke();
		}
	}

	public RequiresProEntry? ResolveRequiresProEntry<T>(string value) where T : class, IBoosterXService4
	{
		RequiresProEntry value2;
		lock (State)
		{
			Type typeFromHandle = typeof(T);
			if (!_cache.ContainsKey(typeFromHandle))
			{
				return null;
			}
			if (!_cache[typeFromHandle].ContainsKey(value))
			{
				return null;
			}
			value2 = _cache[typeFromHandle][value];
		}
		return value2;
	}

	public T Compute4<T>(string value) where T : class, IBoosterXService4
	{
		lock (State)
		{
			return ResolveRequiresProEntry<T>(value)?.GetBoosterXService4() as T;
		}
	}

	public object Compute5<T>(string value) where T : class, IBoosterXService4
	{
		lock (State)
		{
			return ResolveRequiresProEntry<T>(value)?.GetValue();
		}
	}

	public bool ValidateString<T>(string value) where T : class, IBoosterXService4
	{
		return ContainsItemType(typeof(T), value);
	}

	public bool ContainsItemType(Type type, string text)
	{
		bool result;
		lock (State)
		{
			if (!_cache.ContainsKey(type))
			{
				return false;
			}
			Dictionary<string, RequiresProEntry> dictionary = _cache[type];
			if (!dictionary.ContainsKey(text))
			{
				return false;
			}
			result = dictionary.Remove(text);
			if (dictionary.Count == 0)
			{
				_cache.Remove(type);
			}
		}
		RunAction2();
		ApplyType(type, text, flag2: true);
		return result;
	}

	public int CalculateValue(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return 0;
		}
		Type typeFromHandle = typeof(JsonTweakService);
		List<string> list;
		lock (State)
		{
			if (!_cache.TryGetValue(typeFromHandle, out var value2) || value2.Count == 0)
			{
				return 0;
			}
			list = value2.Where((KeyValuePair<string, RequiresProEntry> keyValuePair2) => keyValuePair2.Value.GetBoosterXService4() is JsonTweakService jsonTweakService && string.Equals(jsonTweakService.GetIsEditableDto()?.Name, value, StringComparison.Ordinal)).Select((KeyValuePair<string, RequiresProEntry> keyValuePair5) => keyValuePair5.Key).ToList();
			foreach (string item in list)
			{
				value2.Remove(item);
			}
			if (value2.Count == 0)
			{
				_cache.Remove(typeFromHandle);
			}
		}
		if (list.Count == 0)
		{
			return 0;
		}
		RunAction2();
		foreach (string item2 in list)
		{
			ApplyType(typeFromHandle, item2, flag2: true);
		}
		return list.Count;
	}

	public void RemoveEntry(List<string> items)
	{
		if (items != null && items.Count() == 0)
		{
			return;
		}
		Type typeFromHandle = typeof(JsonTweakService);
		foreach (string item in items)
		{
			lock (State)
			{
				if (!_cache.ContainsKey(typeFromHandle))
				{
					continue;
				}
				Dictionary<string, RequiresProEntry> dictionary = _cache[typeFromHandle];
				if (!dictionary.ContainsKey(item))
				{
					continue;
				}
				dictionary.Remove(item);
				if (dictionary.Count == 0)
				{
					_cache.Remove(typeFromHandle);
				}
				goto IL_008d;
			}
			IL_008d:
			ApplyType(typeFromHandle, item, flag2: true);
		}
		RunAction2();
	}

	public void RemoveEntry2<T>()
	{
		Type typeFromHandle = typeof(T);
		lock (State)
		{
			_cache.Remove(typeFromHandle);
		}
		RunAction2();
	}

	private void ApplyType(Type type, string text, bool flag2)
	{
		_typeHandler?.Invoke(type, text, flag2);
	}

	public Dictionary<Type, Dictionary<string, RequiresProEntry>> GetDictionary()
	{
		lock (State)
		{
			return _cache.ToDictionary((KeyValuePair<Type, Dictionary<string, RequiresProEntry>> keyValuePair6) => keyValuePair6.Key, (KeyValuePair<Type, Dictionary<string, RequiresProEntry>> keyValuePair7) => new Dictionary<string, RequiresProEntry>(keyValuePair7.Value));
		}
	}

	public void RunAction3()
	{
		ResetState(null);
	}

	public void ResetState(Dictionary<Type, Dictionary<string, RequiresProEntry>> map)
	{
		BackEndService.List6.Clear();
		BackEndService.List3.Clear();
		BackEndService.Text2 = string.Empty;
		BackEndService.Count = 0;
		lock (State)
		{
			_cache.Clear();
			if (map != null)
			{
				foreach (KeyValuePair<Type, Dictionary<string, RequiresProEntry>> item in map.Where(delegate(KeyValuePair<Type, Dictionary<string, RequiresProEntry>> keyValuePair8)
				{
					Dictionary<string, RequiresProEntry> value = keyValuePair8.Value;
					return value != null && value.Count > 0;
				}))
				{
					_cache[item.Key] = new Dictionary<string, RequiresProEntry>(item.Value);
				}
			}
		}
		_eventCallback?.Invoke();
		RunAction2();
	}

	public bool Validate3()
	{
		lock (State)
		{
			return _cache.Count > 0;
		}
	}
}
