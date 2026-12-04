using System;
using System.Threading.Tasks;

namespace BoosterX.Core;

internal sealed class NameModel13
{
	private readonly object _syncRoot = new object();

	private string _text;

	private string _text2;

	private string _text3;

	private Func<Task<string>> _selector;

	private Action _callback;

	private Func<Task> _func2;

	private Task<bool> _task;

	private bool _flag;

	public string Name { get; set; }

	public string GetText()
	{
		return _text;
	}

	public void SetText(string value)
	{
		_text = value;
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

	public Func<Task<string>> GetFunc()
	{
		return _selector;
	}

	public void SetFunc(Func<Task<string>> selector)
	{
		_selector = selector;
	}

	public Action GetAction()
	{
		return _callback;
	}

	public void SetAction(Action callback)
	{
		_callback = callback;
	}

	public Func<Task> GetFunc2()
	{
		return _func2;
	}

	public void SetFuncTask(Func<Task> selector)
	{
		_func2 = selector;
	}

	public Task<bool> GetTask()
	{
		return _task;
	}

	public void SetTask(Task<bool> task)
	{
		_task = task;
	}

	public bool GetFlag()
	{
		return _flag;
	}

	public void SetFlag(bool enabled)
	{
		_flag = enabled;
	}

	internal Task<bool> ValidateAsync()
	{
		lock (_syncRoot)
		{
			if (GetTask() == null)
			{
				return Task.FromResult(GetFlag());
			}
			if (GetTask().Status == TaskStatus.Created)
			{
				GetTask().Start(TaskScheduler.Default);
			}
			return GetTask();
		}
	}
}
