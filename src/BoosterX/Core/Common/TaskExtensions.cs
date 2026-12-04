using System;
using System.Threading.Tasks;

namespace BoosterX.Core;

public static class TaskExtensions
{
	public static async void ApplyTask(this Task task, bool flag)
	{
		try
		{
			await task.ConfigureAwait(flag);
		}
		catch (Exception exception)
		{
			AppLogger.Error("Unhandled exception in fire-and-forget task", exception);
		}
	}

	public static async void RunAction<T>(this Task<T> task, bool flag)
	{
		try
		{
			await task.ConfigureAwait(flag);
		}
		catch (Exception exception)
		{
			AppLogger.Error("Unhandled exception in fire-and-forget task", exception);
		}
	}
}
