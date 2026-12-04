using System;
using System.Collections.Generic;

namespace BoosterX.Core;

internal class MessageModel4
{
	private readonly Exception _exception;

	private readonly Dictionary<string, object> _dictionary = new Dictionary<string, object>();

	public string Message { get; }

	public MessageModel4(string value)
	{
		Message = value;
	}

	public MessageModel4(string value, Exception exception)
	{
		Message = value;
		_exception = exception;
	}

	public Exception GetException()
	{
		return _exception;
	}

	public Dictionary<string, object> GetDictionary()
	{
		return _dictionary;
	}

	public MessageModel4 ResolveMessageModel4(string value, object target)
	{
		GetDictionary()[value] = target;
		return this;
	}

	public override string ToString()
	{
		return Message;
	}
}
