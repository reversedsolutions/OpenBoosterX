using System;

namespace BoosterX.Core;

public sealed class ActionManager2
{
	private string _text = string.Empty;

	private FileStreamManager _fileStreamManager;

	private bool _flag = true;

	private Action _callback;

	private TimeSpan _timeSpan = TimeSpan.FromMinutes(2.0);

	public string GetText()
	{
		return _text;
	}

	public void SetText(string value)
	{
		_text = value;
	}

	public FileStreamManager GetFileStreamManager()
	{
		return _fileStreamManager;
	}

	public void SetFileStreamManager(FileStreamManager fileStreamManager)
	{
		_fileStreamManager = fileStreamManager;
	}

	public bool GetFlag()
	{
		return _flag;
	}

	public void SetFlag(bool enabled)
	{
		_flag = enabled;
	}

	public Action GetAction()
	{
		return _callback;
	}

	public void SetAction(Action callback)
	{
		_callback = callback;
	}

	public TimeSpan GetTimeSpan()
	{
		return _timeSpan;
	}

	public void SetTimeSpan(TimeSpan timeout)
	{
		_timeSpan = timeout;
	}
}
