using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using BoosterX.Modules.AppFeatures.Modules.GameReadyX;

namespace BoosterX.Core;

internal static class SuggestedFixesHelper
{
	private static readonly object _syncRoot = new object();

	private static readonly IdModel5[] _idModel5Array = new IdModel5[1]
	{
		new BoosterX.Modules.AppFeatures.Modules.GameReadyX.IdModel()
	};

	private static IReadOnlyList<TitleModel11> _readOnlyList = Array.Empty<TitleModel11>();

	private static Task _task = Task.CompletedTask;

	private static bool _isEnabled;

	private static bool _isEnabled2;

	private static bool _isEnabled3;

	private static bool _isEnabled4;

	private static bool _isEnabled5;

	private static int _count;

	private static EventHandler _eventHandler;

	public static void Subscribe(EventHandler eventHandler)
	{
		EventHandler eventHandler2 = _eventHandler;
		EventHandler eventHandler3;
		do
		{
			eventHandler3 = eventHandler2;
			EventHandler value = (EventHandler)Delegate.Combine(eventHandler3, eventHandler);
			eventHandler2 = Interlocked.CompareExchange(ref _eventHandler, value, eventHandler3);
		}
		while ((object)eventHandler2 != eventHandler3);
	}

	public static void Unsubscribe(EventHandler eventHandler)
	{
		EventHandler eventHandler2 = _eventHandler;
		EventHandler eventHandler3;
		do
		{
			eventHandler3 = eventHandler2;
			EventHandler value = (EventHandler)Delegate.Remove(eventHandler3, eventHandler);
			eventHandler2 = Interlocked.CompareExchange(ref _eventHandler, value, eventHandler3);
		}
		while ((object)eventHandler2 != eventHandler3);
	}

	public static bool Validate()
	{
		lock (_syncRoot)
		{
			return _isEnabled2;
		}
	}

	public static bool Validate2()
	{
		lock (_syncRoot)
		{
			return _isEnabled3;
		}
	}

	public static bool Validate3()
	{
		lock (_syncRoot)
		{
			return _isEnabled5;
		}
	}

	public static int CalculateValue()
	{
		lock (_syncRoot)
		{
			return _count;
		}
	}

	public static bool Validate4()
	{
		lock (_syncRoot)
		{
			return !_isEnabled4 && _isEnabled3 && (_readOnlyList.Count > 0 || _isEnabled5);
		}
	}

	public static void RunAction()
	{
		lock (_syncRoot)
		{
			if (!_isEnabled)
			{
				_isEnabled = true;
				_task = UpdateAsyncBoolean(enabled: false);
			}
		}
	}

	public static Task UpdateAsync()
	{
		lock (_syncRoot)
		{
			if (!_task.IsCompleted)
			{
				return _task;
			}
			_task = UpdateAsyncBoolean(enabled: true);
			return _task;
		}
	}

	public static IssuesRecord GetIssuesRecord()
	{
		lock (_syncRoot)
		{
			return new IssuesRecord(_readOnlyList.ToArray(), _isEnabled5, _count);
		}
	}

	public static void RunAction2()
	{
		lock (_syncRoot)
		{
			_isEnabled4 = true;
			_isEnabled5 = false;
			_count++;
		}
		RunAction4();
	}

	public static void RunActionString(string value)
	{
		int value2 = 0;
		bool flag;
		lock (_syncRoot)
		{
			TitleModel11[] array = _readOnlyList.Where((TitleModel11 titleModel1110) => !string.Equals(titleModel1110.Id, value, StringComparison.Ordinal)).ToArray();
			if (array.Length == _readOnlyList.Count)
			{
				return;
			}
			_readOnlyList = array;
			if (flag = array.Length == 0 && !_isEnabled4)
			{
				RunAction3();
				value2 = _count;
			}
		}
		RunAction4();
		if (flag)
		{
			UpdateAsyncInt32(value2).ApplyTask(flag: false);
		}
	}

	private static async Task UpdateAsyncBoolean(bool enabled)
	{
		int count;
		lock (_syncRoot)
		{
			_isEnabled2 = true;
			_isEnabled5 = false;
			_count++;
			count = _readOnlyList.Count;
		}
		RunAction4();
		IReadOnlyList<TitleModel11> readOnlyList = await Task.Run((Func<IReadOnlyList<TitleModel11>>)delegate
		{
			List<TitleModel11> list = new List<TitleModel11>();
			IdModel5[] idModel5Array = _idModel5Array;
			foreach (IdModel5 idModel in idModel5Array)
			{
				try
				{
					IEnumerable<TitleModel11> enumerable = idModel.Check(CancellationToken.None);
					if (enumerable != null)
					{
						list.AddRange(enumerable.Where((TitleModel11 titleModel116) => titleModel116 != null));
					}
				}
				catch (Exception exception)
				{
					AppLogger.WarnString("[SuggestedFixes] Checker '" + idModel.Id + "' failed and was skipped", exception);
				}
			}
			return list;
		});
		int value = 0;
		bool flag;
		lock (_syncRoot)
		{
			_readOnlyList = readOnlyList;
			_isEnabled2 = false;
			_isEnabled3 = true;
			if (_isEnabled5)
			{
				_isEnabled5 = false;
				_count++;
			}
			if (flag = enabled && count > 0 && readOnlyList.Count == 0 && !_isEnabled4)
			{
				RunAction3();
				value = _count;
			}
		}
		RunAction4();
		if (flag)
		{
			await UpdateAsyncInt32(value);
		}
	}

	private static void RunAction3()
	{
		_isEnabled5 = true;
		_count++;
	}

	private static async Task UpdateAsyncInt32(int value)
	{
		await Task.Delay(1650);
		lock (_syncRoot)
		{
			if (!_isEnabled5 || _count != value)
			{
				return;
			}
			_isEnabled5 = false;
		}
		RunAction4();
	}

	private static void RunAction4()
	{
		EventHandler eventHandler = _eventHandler;
		if (eventHandler == null)
		{
			return;
		}
		Delegate[] invocationList = eventHandler.GetInvocationList();
		for (int i = 0; i < invocationList.Length; i++)
		{
			EventHandler eventHandler2 = (EventHandler)invocationList[i];
			try
			{
				eventHandler2(null, EventArgs.Empty);
			}
			catch (Exception exception)
			{
				AppLogger.WarnString("[SuggestedFixes] StateChanged subscriber failed", exception);
			}
		}
	}
}
