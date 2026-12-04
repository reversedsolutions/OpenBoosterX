using System;
using System.Diagnostics;
using System.IO;
using System.Threading;
using BoosterX.Modules.AppFeatures.Modules.StoreX;

namespace BoosterX.Core;

internal static class CmdHelper
{
	public static int CalculateValue(string value, string text, Func<string, int> selector, Func<int, bool> selector2, CancellationToken cancellationToken)
	{
		return DeletePath(DisabledDevicesService.Text11, text, delegate(string value5)
		{
			FileUtilsService.CleanupResources("BoosterX", value5, value, text, flag4: false);
		}, selector, selector2, cancellationToken);
	}

	internal static int DeletePath(string value, string text, Action<string> callback, Func<string, int> selector, Func<int, bool> selector2, CancellationToken cancellationToken)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			throw new ArgumentException("Base directory is required.", "value");
		}
		if (string.IsNullOrWhiteSpace(text))
		{
			throw new ArgumentException("Resource name is required.", "text");
		}
		if (callback == null)
		{
			throw new ArgumentNullException("callback");
		}
		if (selector == null)
		{
			throw new ArgumentNullException("selector");
		}
		cancellationToken.ThrowIfCancellationRequested();
		string text2 = Path.Combine(value, ".fix-" + Guid.NewGuid().ToString("N"));
		Directory.CreateDirectory(text2);
		try
		{
			callback(text2);
			cancellationToken.ThrowIfCancellationRequested();
			string text3 = Path.Combine(text2, text);
			if (!File.Exists(text3))
			{
				throw new FileNotFoundException("Embedded repair helper was not extracted.", text3);
			}
			int num = selector(text3);
			if (!(selector2 ?? ((Func<int, bool>)((int value3) => value3 == 0)))(num))
			{
				throw new InvalidOperationException($"Embedded repair helper failed with exit code {num}.");
			}
			return num;
		}
		finally
		{
			try
			{
				if (Directory.Exists(text2))
				{
					Directory.Delete(text2, recursive: true);
				}
			}
			catch (Exception exception)
			{
				AppLogger.WarnString("Failed to clean embedded repair directory '" + text2 + "'.", exception);
			}
		}
	}

	public static int CalculateValueString(string value, bool flag)
	{
		if (!int.TryParse(ProcessHelper3.FormatText(value, flag), out var result))
		{
			throw new InvalidOperationException("Failed to start trusted repair process.");
		}
		using Process process = Process.GetProcessById(result);
		process.WaitForExit();
		return process.ExitCode;
	}

	public static int LaunchProcess(string value, bool flag)
	{
		using Process process = Process.Start(new ProcessStartInfo
		{
			FileName = ProcessUtilsHelper.FormatText("cmd.exe"),
			Arguments = "/c " + value,
			UseShellExecute = true,
			Verb = "runas",
			WindowStyle = ((!flag) ? ProcessWindowStyle.Hidden : ProcessWindowStyle.Normal)
		}) ?? throw new InvalidOperationException("Failed to start repair command.");
		process.WaitForExit();
		return process.ExitCode;
	}
}
