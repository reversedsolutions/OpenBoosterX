using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace BoosterX.Core;

internal sealed class ProcessIdModelHandler
{
	internal async Task<ProcessIdModel> LaunchProcessAsync(TimeSpanManager3 timeSpanManager3, CancellationToken cancellationToken)
	{
		if (timeSpanManager3 == null)
		{
			throw new ArgumentNullException("request");
		}
		cancellationToken.ThrowIfCancellationRequested();
		TaskCompletionSource<bool> taskCompletionSource = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
		using Process process = new Process
		{
			StartInfo = new ProcessStartInfo
			{
				FileName = timeSpanManager3.GetText(),
				WorkingDirectory = timeSpanManager3.GetText2(),
				Arguments = FormatText(timeSpanManager3.GetReadOnlyList()),
				UseShellExecute = false,
				RedirectStandardOutput = true,
				RedirectStandardError = true,
				CreateNoWindow = true
			},
			EnableRaisingEvents = true
		};
		process.Exited += delegate
		{
			taskCompletionSource.TrySetResult(result: true);
		};
		if (!process.Start())
		{
			throw new InvalidOperationException("PC Benchmark X process could not be started.");
		}
		int id = process.Id;
		timeSpanManager3.GetAction2()?.Invoke(id);
		Task<string> task = process.StandardOutput.ReadToEndAsync();
		Task<string> task2 = process.StandardError.ReadToEndAsync();
		if (process.HasExited)
		{
			taskCompletionSource.TrySetResult(result: true);
		}
		bool flag = false;
		bool flag2 = false;
		TaskCompletionSource<bool> taskCompletionSource2 = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
		using (cancellationToken.Register(delegate
		{
			taskCompletionSource2.TrySetResult(result: true);
		}))
		{
			Task task3 = await Task.WhenAny<bool>(taskCompletionSource.Task, taskCompletionSource2.Task).ConfigureAwait(continueOnCapturedContext: false);
			flag2 = task3 == taskCompletionSource2.Task;
			if (task3 != taskCompletionSource2.Task || process.HasExited)
			{
				await taskCompletionSource.Task.ConfigureAwait(continueOnCapturedContext: false);
			}
			else
			{
				timeSpanManager3.GetAction()?.Invoke();
				if (await Task.WhenAny(taskCompletionSource.Task, Task.Delay(timeSpanManager3.GetTimeSpan())).ConfigureAwait(continueOnCapturedContext: false) != taskCompletionSource.Task && !process.HasExited)
				{
					flag = true;
					try
					{
						process.Kill();
					}
					catch (InvalidOperationException)
					{
					}
					await taskCompletionSource.Task.ConfigureAwait(continueOnCapturedContext: false);
				}
			}
		}
		await Task.WhenAll<string>(task, task2).ConfigureAwait(continueOnCapturedContext: false);
		process.WaitForExit();
		if (flag2 && timeSpanManager3.GetAction() == null)
		{
			throw new OperationCanceledException(cancellationToken);
		}
		ProcessIdModel processIdModel = new ProcessIdModel();
		processIdModel.SetNumber(process.ExitCode);
		processIdModel.ProcessId = id;
		processIdModel.SetText(task.Result);
		processIdModel.SetTextString(task2.Result);
		processIdModel.SetFlag(flag);
		return processIdModel;
	}

	internal static string FormatText(IEnumerable<string> items)
	{
		return string.Join(" ", (items ?? Array.Empty<string>()).Select(BuildText));
	}

	internal static string BuildText(string value)
	{
		if (value == null)
		{
			value = string.Empty;
		}
		if (value.Length > 0 && value.All((char ch3) => !char.IsWhiteSpace(ch3) && ch3 != '"'))
		{
			return value;
		}
		StringBuilder stringBuilder = new StringBuilder(value.Length + 2).Append('"');
		int num = 0;
		string text = value;
		foreach (char c in text)
		{
			switch (c)
			{
			case '\\':
				num++;
				break;
			case '"':
				stringBuilder.Append('\\', num * 2 + 1).Append('"');
				num = 0;
				break;
			default:
				stringBuilder.Append('\\', num).Append(c);
				num = 0;
				break;
			}
		}
		return stringBuilder.Append('\\', num * 2).Append('"').ToString();
	}
}
