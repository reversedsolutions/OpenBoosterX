using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text;

namespace BoosterX.Core;

internal sealed class QueueEntry : INewtonsoft
{
	private readonly Queue<string> _enumerable;

	private readonly object _syncRoot;

	private TraceLevel _traceLevel;

	public QueueEntry()
	{
		SetTraceLevel(TraceLevel.Verbose);
		_enumerable = new Queue<string>();
		_syncRoot = new object();
	}

	[SpecialName]
	[CompilerGenerated]
	public TraceLevel GetTraceLevel()
	{
		return _traceLevel;
	}

	TraceLevel INewtonsoft.GetTraceLevel()
	{

		return this.GetTraceLevel();
	}

	public void SetTraceLevel(TraceLevel traceLevel)
	{
		_traceLevel = traceLevel;
	}

	public void CleanupResources(TraceLevel traceLevel, string text, Exception exception)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(DateTime.Now.ToString("yyyy'-'MM'-'dd'T'HH':'mm':'ss'.'fff", CultureInfo.InvariantCulture));
		stringBuilder.Append(' ');
		stringBuilder.Append(traceLevel.ToString("g"));
		stringBuilder.Append(' ');
		stringBuilder.Append(text);
		string item = stringBuilder.ToString();
		lock (_syncRoot)
		{
			if (_enumerable.Count >= 1000)
			{
				_enumerable.Dequeue();
			}
			_enumerable.Enqueue(item);
		}
	}

	void INewtonsoft.CleanupResources(TraceLevel traceLevel, string text, Exception exception)
	{

		this.CleanupResources(traceLevel, text, exception);
	}

	public IEnumerable<string> GetEnumerable()
	{
		return _enumerable;
	}

	public override string ToString()
	{
		lock (_syncRoot)
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (string item in _enumerable)
			{
				if (stringBuilder.Length > 0)
				{
					stringBuilder.AppendLine();
				}
				stringBuilder.Append(item);
			}
			return stringBuilder.ToString();
		}
	}
}
