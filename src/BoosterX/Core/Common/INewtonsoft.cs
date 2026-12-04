using System;
using System.Diagnostics;

namespace BoosterX.Core;

public interface INewtonsoft
{
	TraceLevel GetTraceLevel();

	void CleanupResources(TraceLevel traceLevel, string text, Exception exception);
}
