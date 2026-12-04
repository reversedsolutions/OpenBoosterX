using System.Runtime.CompilerServices;

namespace BoosterX.Core;

internal sealed class SuccessModel
{
	private bool _success;

	private string _message;

	private string _time;

	public bool Success
	{
		[CompilerGenerated]
		get
		{
			return _success;
		}
		[CompilerGenerated]
		set
		{
			bool success = value;
			_success = success;
		}
	}

	public string Message
	{
		[CompilerGenerated]
		get
		{
			return _message;
		}
		[CompilerGenerated]
		set
		{
			_message = value;
		}
	}

	public string Time
	{
		[CompilerGenerated]
		get
		{
			return _time;
		}
		[CompilerGenerated]
		set
		{
			_time = value;
		}
	}

	public SuccessModel(bool enabled, string text = "", string text2 = "")
	{
		CtorInitHelper_1(enabled, text, text2);
	}

	private void CtorInitHelper_1(bool enabled, string text, string text2)
	{
		Success = enabled;
		Message = text;
		Time = text2;
	}
}
