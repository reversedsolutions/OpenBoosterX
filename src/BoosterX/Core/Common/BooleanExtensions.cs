using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace BoosterX.Core;

internal static class BooleanExtensions
{
	public static readonly Task<bool> Task = System.Threading.Tasks.Task.FromResult(result: false);

	public static readonly Task<bool> Task2 = System.Threading.Tasks.Task.FromResult(result: true);

	internal static readonly Task _task = System.Threading.Tasks.Task.Delay(0);

	internal static Task<bool> ValidateAsync(this bool enabled)
	{
		if (!enabled)
		{
			return Task;
		}
		return Task2;
	}

	public static Task ApplyCancellationTokenAsync(this CancellationToken cancellationToken)
	{
		if (!cancellationToken.IsCancellationRequested)
		{
			return null;
		}
		return cancellationToken.ApplyCancellationTokenAsyncCancellationToken();
	}

	public static Task<T> LoadAsync<T>(this CancellationToken cancellationToken)
	{
		if (!cancellationToken.IsCancellationRequested)
		{
			return null;
		}
		return cancellationToken.LoadAsyncCancellationToken<T>();
	}

	public static Task ApplyCancellationTokenAsyncCancellationToken(this CancellationToken cancellationToken)
	{
		return new Task(delegate
		{
		}, cancellationToken);
	}

	public static Task<T> LoadAsyncCancellationToken<T>(this CancellationToken cancellationToken)
	{
		return new Task<T>(() => default(T), cancellationToken);
	}

	public static Task ApplyTextWriterAsync(this TextWriter writer, char ch1, CancellationToken cancellationToken)
	{
		if (!cancellationToken.IsCancellationRequested)
		{
			return writer.WriteAsync(ch1);
		}
		return cancellationToken.ApplyCancellationTokenAsyncCancellationToken();
	}

	public static Task ApplyTextWriterAsyncTextWriter(this TextWriter writer, string text, CancellationToken cancellationToken)
	{
		if (!cancellationToken.IsCancellationRequested)
		{
			return writer.WriteAsync(text);
		}
		return cancellationToken.ApplyCancellationTokenAsyncCancellationToken();
	}

	public static Task ApplyTextWriterAsync2(this TextWriter writer, char[] chars, int count2, int count3, CancellationToken cancellationToken)
	{
		if (!cancellationToken.IsCancellationRequested)
		{
			return writer.WriteAsync(chars, count2, count3);
		}
		return cancellationToken.ApplyCancellationTokenAsyncCancellationToken();
	}

	public static Task<int> ResolveInt32Async(this TextReader reader, char[] chars, int count2, int count3, CancellationToken cancellationToken)
	{
		if (!cancellationToken.IsCancellationRequested)
		{
			return reader.ReadAsync(chars, count2, count3);
		}
		return cancellationToken.LoadAsyncCancellationToken<int>();
	}

	public static bool IsValidTask(this Task task)
	{
		return task.Status == TaskStatus.RanToCompletion;
	}
}
