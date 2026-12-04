using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using BoosterX.Core;

namespace BoosterX.Internal.Json;

internal sealed class NewtonsoftService : INewtonsoft
{
	private TraceLevel _traceLevel;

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

	private TraceEventType CreateTraceEventType(TraceLevel traceLevel)
	{
		return traceLevel switch
		{
			TraceLevel.Error => TraceEventType.Error,
			TraceLevel.Warning => TraceEventType.Warning,
			TraceLevel.Info => TraceEventType.Information,
			TraceLevel.Verbose => TraceEventType.Verbose,
			_ => throw new ArgumentOutOfRangeException("traceLevel"),
		};
	}

	public void CleanupResources(TraceLevel traceLevel, string text, Exception exception)
	{
		if (traceLevel == TraceLevel.Off)
		{
			return;
		}
		TraceEventCache eventCache = new TraceEventCache();
		TraceEventType eventType = CreateTraceEventType(traceLevel);
		foreach (TraceListener listener in Trace.Listeners)
		{
			if (!listener.IsThreadSafe)
			{
				lock (listener)
				{
					listener.TraceEvent(eventCache, "Newtonsoft.Json", eventType, 0, text);
				}
			}
			else
			{
				listener.TraceEvent(eventCache, "Newtonsoft.Json", eventType, 0, text);
			}
			if (Trace.AutoFlush)
			{
				listener.Flush();
			}
		}
	}

	void INewtonsoft.CleanupResources(TraceLevel traceLevel, string text, Exception exception)
	{

		this.CleanupResources(traceLevel, text, exception);
	}
}
