using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using BoosterX.Core;
using LibreHardwareMonitor.PawnIo;

namespace BoosterX.Modules.AppFeatures.Modules.AmdPboTuner;

internal static class AmdPboControlQualificationHelper
{
	private static long _length;

	internal static RyzenSmuCommandResult ResolveRyzenSmuCommandResult(RyzenSmuCommandRequest ryzenSmuCommandRequest)
	{
		return ResolveRyzenSmuCommandResultRyzenSmuCommandRequest(ryzenSmuCommandRequest);
	}

	internal static bool Matches(SourceModel7 sourceModel7)
	{
		if (sourceModel7 != null && sourceModel7.GetFlag() && string.Equals(sourceModel7.Source, "HardwareRuntime", StringComparison.Ordinal) && !string.IsNullOrWhiteSpace(sourceModel7.GetText()) && sourceModel7.GetUInt32() == 5505284 && sourceModel7.GetUInt64() != 0L && string.Equals(sourceModel7.GetText2(), AmdPboRecoveryHelper.QueryWmi(), StringComparison.Ordinal))
		{
			RyzenSmu ryzenSmu = null;
			try
			{
				ryzenSmu = new RyzenSmu();
				if (ryzenSmu.GetCodeName() == 16L && ryzenSmu.GetSmuVersion() == 72614912)
				{
					ryzenSmu.ResolvePmTable(out var version, out var tableBase);
					return version == sourceModel7.GetUInt32() && tableBase == sourceModel7.GetUInt64();
				}
				return false;
			}
			finally
			{
				ryzenSmu?.Close();
			}
		}
		return false;
	}

	internal static RyzenSmuCommandResult ResolveRyzenSmuCommandResultRyzenSmuCommandRequest(RyzenSmuCommandRequest ryzenSmuCommandRequest)
	{
		RyzenSmu ryzenSmu = null;
		try
		{
			ryzenSmu = new RyzenSmu();
			Stopwatch stopwatch;
			RyzenSmuCommandResult ryzenSmuCommandResult;
			string text;
			string text2;
			object arg;
			object obj;
			if (ryzenSmu.GetCodeName() == 16L && ryzenSmu.GetSmuVersion() == 72614912)
			{
				stopwatch = Stopwatch.StartNew();
				ryzenSmuCommandResult = ryzenSmu.ExecuteCommand(ryzenSmuCommandRequest);
				stopwatch.Stop();
				text = $"[AmdPboControlQualification] write mailbox={ryzenSmuCommandRequest.Mailbox}; command=0x{ryzenSmuCommandRequest.CommandId:X2}; encoded={ryzenSmuCommandRequest.Arguments[0]}; group=Am5V1; ";
				text2 = string.Format("mailbox={0}; command=0x{1:X2}; mutex={2}; ", ryzenSmuCommandRequest.Mailbox, ryzenSmuCommandRequest.CommandId, (ryzenSmuCommandResult.Status == RyzenSmuCommandStatus.PciMutexTimeout) ? "timeout" : "completed");
				arg = ryzenSmuCommandResult.Status;
				int? nativeStatus = ryzenSmuCommandResult.NativeStatus;
				if (nativeStatus.HasValue)
				{
					obj = nativeStatus.GetValueOrDefault().ToString();
					if (obj != null)
					{
						goto IL_00ea;
					}
				}
				obj = "-";
				goto IL_00ea;
			}
			throw new InvalidOperationException("The runtime RyzenSMU target changed after baseline validation.");
			IL_00ea:
			RyzenSmuResponseStatus? smuStatus = ryzenSmuCommandResult.SmuStatus;
			object obj2;
			if (smuStatus.HasValue)
			{
				obj2 = smuStatus.GetValueOrDefault().ToString();
				if (obj2 != null)
				{
					goto IL_012a;
				}
			}
			obj2 = "-";
			goto IL_012a;
			IL_012a:
			AppLogger.Info(text + text2 + $"transport={arg}; native_status={obj}; smu_status={obj2}; " + $"returned_size={ryzenSmuCommandResult.ReturnedSize}; elapsed_ms={stopwatch.ElapsedMilliseconds}.");
			return ryzenSmuCommandResult;
		}
		finally
		{
			ryzenSmu?.Close();
		}
	}

	internal static CancellationTokenSourceManager2 ResolveCancellationTokenSourceManager2(CancellationToken cancellationToken, int count)
	{
		int num = ((count > 0) ? count : Environment.ProcessorCount);
		return new CancellationTokenSourceManager2(Math.Max(1, num - 2), cancellationToken);
	}

	internal static CancellationTokenSourceManager2 ResolveCancellationTokenSourceManager2NormalizedCoreIndexModelManager(NormalizedCoreIndexModelManager input, CancellationToken cancellationToken)
	{
		GroupModel groupModel = input?.GetReadOnlyList().OrderBy((NormalizedCoreIndexModel normalizedCore3) => normalizedCore3.NormalizedCoreIndex).SelectMany((NormalizedCoreIndexModel normalizedCore4) => normalizedCore4.LogicalProcessors.Take(1))
			.FirstOrDefault();
		if (groupModel == null)
		{
			throw new InvalidOperationException("A proven Windows logical processor is required for the single-core PM diagnostic stage.");
		}
		return new CancellationTokenSourceManager2(1, cancellationToken, new BoosterX.Core.SingleItemReadOnlyList<GroupModel>(groupModel));
	}

	internal static Task<DoubleHandler> ResolveDoubleHandlerAsync(Func<DateTimeManager6> selector, TimeSpan timeout, TimeSpan timeout2, TimeSpan timeout3, CancellationToken cancellationToken, Func<DateTimeManager6, double, bool> selector2)
	{
		TaskCompletionSource<DoubleHandler> taskCompletionSource = new TaskCompletionSource<DoubleHandler>(TaskCreationOptions.RunContinuationsAsynchronously);
		Thread thread = new Thread((ThreadStart)delegate
		{
			try
			{
				if (timeout3 > TimeSpan.Zero && cancellationToken.WaitHandle.WaitOne(timeout3))
				{
					throw new OperationCanceledException(cancellationToken);
				}
				List<DateTimeManager6> list = new List<DateTimeManager6>();
				List<double> list2 = new List<double>();
				Stopwatch stopwatch = Stopwatch.StartNew();
				double num = 0.0;
				double num2 = 0.0;
				while (stopwatch.Elapsed < timeout)
				{
					cancellationToken.ThrowIfCancellationRequested();
					double totalMilliseconds = stopwatch.Elapsed.TotalMilliseconds;
					if (list.Count > 0)
					{
						list2.Add(totalMilliseconds - num);
					}
					num = totalMilliseconds;
					DateTimeManager6 dateTimeManager = selector();
					list.Add(dateTimeManager);
					Func<DateTimeManager6, double, bool> func = selector2;
					if (func != null && func(dateTimeManager, stopwatch.Elapsed.TotalMilliseconds))
					{
						break;
					}
					num2 += timeout2.TotalMilliseconds;
					int num3 = (int)Math.Max(0.0, Math.Ceiling(num2 - stopwatch.Elapsed.TotalMilliseconds));
					if (num3 > 0 && cancellationToken.WaitHandle.WaitOne(num3))
					{
						throw new OperationCanceledException(cancellationToken);
					}
				}
				stopwatch.Stop();
				taskCompletionSource.TrySetResult(new DoubleHandler(list, list2, stopwatch.Elapsed.TotalMilliseconds, (int)Math.Ceiling(timeout.TotalMilliseconds / timeout2.TotalMilliseconds)));
			}
			catch (OperationCanceledException)
			{
				taskCompletionSource.TrySetCanceled();
			}
			catch (Exception exception)
			{
				taskCompletionSource.TrySetException(exception);
			}
		});
		thread.IsBackground = true;
		thread.Name = "BoosterX AMD PBO sampler";
		thread.Start();
		return taskCompletionSource.Task;
	}

	internal static void ApplyUInt64(ulong value)
	{
		Interlocked.Exchange(ref _length, (long)value);
	}
}
