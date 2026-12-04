using System;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;

namespace BoosterX.Core;

internal static class CancellationTokenHelper3
{
	public static async void RunAction(int value, CancellationToken cancellationToken)
	{
		await Task.Run(delegate
		{
			if (value < 1)
			{
				value = 1;
			}
			if (value > 10)
			{
				value = 10;
			}
			using CancellationTokenSource cancellationTokenSource = new CancellationTokenSource();
			cancellationTokenSource.CancelAfter(TimeSpan.FromMinutes(2.0));
			using CancellationTokenSource cancellationTokenSource2 = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken, cancellationTokenSource.Token);
			CancellationToken cancellationToken2 = cancellationTokenSource2.Token;
			int processorCount = Environment.ProcessorCount;
			double num = (double)value * 10.0;
			int count = 20;
			double amount = (double)count * (100.0 / num - 1.0);
			Task[] array = new Task[processorCount];
			for (int i = 0; i < processorCount; i++)
			{
				array[i] = Task.Run(delegate
				{
					while (!cancellationToken2.IsCancellationRequested)
					{
						Stopwatch stopwatch = Stopwatch.StartNew();
						while (stopwatch.ElapsedMilliseconds < count && !cancellationToken2.IsCancellationRequested)
						{
							Math.Sin(stopwatch.ElapsedTicks);
						}
						if (amount > 0.0 && !cancellationToken2.IsCancellationRequested)
						{
							Thread.Sleep((int)amount);
						}
					}
				}, cancellationToken2);
			}
			Task.WaitAll(array);
		});
	}
}
