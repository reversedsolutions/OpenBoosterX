#define TRACE
using System;
using System.Collections.Concurrent;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Security;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using BoosterX.Modules.AppFeatures.Modules.AmdPboTuner;
using BoosterX.Modules.AppFeatures.Modules.StoreX;

namespace BoosterX.Core;

public sealed class AppLogger
{
	private sealed class MessageItem
	{
		private string _text;

		private string _text2;

		private string _text3;

		private string _text4;

		private string _text5;

		private DateTimeOffset _dateTimeOffset;

		private string _text6;

		public string Message { get; set; }

		public string GetText()
		{
			return _text;
		}

		public void SetText(string value)
		{
			_text = value;
		}

		public string GetText2()
		{
			return _text2;
		}

		public void SetTextString(string value)
		{
			_text2 = value;
		}

		public string GetText3()
		{
			return _text3;
		}

		public void SetText2(string value)
		{
			_text3 = value;
		}

		public string GetText4()
		{
			return _text4;
		}

		public void SetText3(string value)
		{
			_text4 = value;
		}

		public string GetText5()
		{
			return _text5;
		}

		public void SetText4(string value)
		{
			_text5 = value;
		}

		public DateTimeOffset GetDateTimeOffset()
		{
			return _dateTimeOffset;
		}

		public void SetDateTimeOffset(DateTimeOffset timestamp)
		{
			_dateTimeOffset = timestamp;
		}

		public string GetText6()
		{
			return _text6;
		}

		public void SetText5(string value)
		{
			_text6 = value;
		}
	}

	private sealed class DisposableScope : IDisposable
	{
		private readonly bool _isEnabled = _asyncLocal2.Value;

		private int _count;

		public DisposableScope()
		{
			_asyncLocal2.Value = true;
		}

		public void Dispose()
		{
			if (Interlocked.Exchange(ref _count, 1) == 0)
			{
				_asyncLocal2.Value = _isEnabled;
			}
		}

		void IDisposable.Dispose()
		{

			this.Dispose();
		}
	}

	private sealed class DisposableScope2 : IDisposable
	{
		private readonly string _name;

		private readonly Stopwatch _stopwatch = Stopwatch.StartNew();

		private int _count;

		public DisposableScope2(string value)
		{
			_name = value;
			LogTiming("START " + _name);
		}

		public void Dispose()
		{
			if (Interlocked.Exchange(ref _count, 1) == 0)
			{
				_stopwatch.Stop();
				LogTiming($"END {_name}; elapsed_ms={_stopwatch.Elapsed.TotalMilliseconds:0}");
			}
		}

		void IDisposable.Dispose()
		{

			this.Dispose();
		}
	}

	private static readonly object _syncRoot;

	private static readonly string _name;

	private static readonly ConcurrentQueue<MessageItem> _queue;

	private static readonly AsyncLocal<bool> _asyncLocal;

	private static readonly AsyncLocal<bool> _asyncLocal2;

	private static readonly string _name2;

	private static int _count;

	private static int _count2;

	private static readonly PawnIoService _pawnIoService;

	private static readonly bool _isEnabled;

	static AppLogger()
	{
		_syncRoot = new object();
		_queue = new ConcurrentQueue<MessageItem>();
		_asyncLocal = new AsyncLocal<bool>();
		_asyncLocal2 = new AsyncLocal<bool>();
		_name2 = Guid.NewGuid().ToString("N");
		_pawnIoService = new PawnIoService();
		_isEnabled = string.Equals(Environment.GetEnvironmentVariable("BOOSTERX_VERBOSE_LOG"), "1", StringComparison.Ordinal);
		try
		{
			string text = DisabledDevicesService.Text10;
			Directory.CreateDirectory(text);
			_name = Path.Combine(text, "BoosterX.log");
		}
		catch
		{
			string text2 = Path.Combine(Path.GetTempPath(), "BoosterX");
			Directory.CreateDirectory(text2);
			_name = Path.Combine(text2, "BoosterX.log");
		}
		AppDomain.CurrentDomain.ProcessExit += delegate
		{
			RunAction2();
		};
	}

	public static void LogError(string value)
	{
		Error(value);
	}

	public static void LogError(Exception exception)
	{
		LogException(exception);
	}

	public static void LogError(Exception exception, string text)
	{
		Error(text, exception);
	}

	public static void Trace(string value)
	{
		WriteEntry("TRACE", value, null, flag3: true);
	}

	public static void Debug(string value)
	{
		WriteEntry("DEBUG", value, null, flag3: true);
	}

	public static void Info(string value)
	{
		WriteEntry("INFO", value, null, flag3: true);
	}

	internal static void InfoInternal(string value)
	{
		WriteEntry("INFO", value, null, flag3: true);
	}

	public static IDisposable LogErrorString(string value)
	{
		return new DisposableScope2(value);
	}

	internal static IDisposable BeginSuppressedScope()
	{
		return new DisposableScope();
	}

	public static void LogTiming(string value)
	{
		WriteEntry("APPLY-TIMING", value, null, flag3: true);
	}

	public static void Warn(string value)
	{
		WriteEntry("WARN", value, null, flag3: true);
	}

	public static void WarnString(string value, Exception exception)
	{
		WriteEntry("WARN", value, exception, flag3: true);
	}

	public static void Error(string value)
	{
		WriteEntry("ERROR", value, null, flag3: true);
	}

	public static void Error(string value, Exception exception)
	{
		WriteEntry("ERROR", value, exception, flag3: true);
	}

	public static void LogException(Exception exception)
	{
		string text;
		if (exception != null)
		{
			text = exception.Message;
			if (text != null)
			{
				goto IL_001b;
			}
		}
		text = string.Empty;
		goto IL_001b;
		IL_001b:
		WriteEntry("ERROR", text, exception, flag3: true);
	}

	public static void LogException(Exception exception, bool flag)
	{
		string text;
		if (exception != null)
		{
			text = exception.Message;
			if (text != null)
			{
				goto IL_001b;
			}
		}
		text = string.Empty;
		goto IL_001b;
		IL_001b:
		WriteEntry("ERROR", text, exception, flag);
	}

	private static void WriteEntry(string value, string text, Exception exception, bool flag3)
	{
		bool flag4 = Validate(text) && Validate3();
		if ((ErrorString(value) || Validate2() || flag4) && (!string.IsNullOrWhiteSpace(value) || !string.IsNullOrWhiteSpace(text) || exception != null))
		{
			string text2 = BuildText(value, text, exception);
			if (Validate2())
			{
				RunAction(text2);
			}
			if (ErrorString(value) && !Validate(text))
			{
				WriteEntryString(text2, text, exception, flag3);
			}
			else
			{
				RunAction(value, text, exception, text2, flag4);
			}
		}
	}

	private static string BuildText(string value, string text, Exception exception)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append('[').Append(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff")).Append("] [")
			.Append(value)
			.Append("] ");
		if (!string.IsNullOrWhiteSpace(text))
		{
			stringBuilder.Append(text);
		}
		if (exception != null)
		{
			if (!string.IsNullOrWhiteSpace(text))
			{
				stringBuilder.AppendLine();
			}
			stringBuilder.Append(exception);
		}
		return stringBuilder.ToString();
	}

	private static void RunAction(string value)
	{
		if (!Validate2())
		{
			return;
		}
		try
		{
			System.Diagnostics.Trace.WriteLine(value);
		}
		catch
		{
		}
	}

	private static bool ErrorString(string value)
	{
		return string.Equals(value, "ERROR", StringComparison.OrdinalIgnoreCase);
	}

	private static bool Warn2(string value)
	{
		return string.Equals(value, "WARN", StringComparison.OrdinalIgnoreCase);
	}

	private static void WriteEntryString(string value, string text, Exception exception, bool flag3)
	{
		if (Validate2() && Validate())
		{
			RunAction2();
			RunActionString(value);
		}
		if (Validate4())
		{
			RunAction(text, exception);
		}
	}

	private static void RunAction(string value, Exception exception)
	{
		if (_asyncLocal.Value)
		{
			return;
		}
		if (Interlocked.Increment(ref _count) > 50)
		{
			Interlocked.Decrement(ref _count);
			return;
		}
		ConcurrentQueue<MessageItem> queue = _queue;
		MessageItem messageItem = new MessageItem();
		messageItem.Message = FormatText(FormatText(value, exception), 4096);
		messageItem.SetText(FormatText(exception?.GetType().FullName, 512));
		messageItem.SetTextString(FormatText(exception?.StackTrace, 32768));
		Version version = typeof(AppLogger).Assembly.GetName().Version;
		object obj;
		if ((object)version != null)
		{
			obj = version.ToString();
			if (obj != null)
			{
				goto IL_00b5;
			}
		}
		obj = "unknown";
		goto IL_00b5;
		IL_00b5:
		messageItem.SetText2((string)obj);
		messageItem.SetText3(FormatText(Environment.OSVersion.VersionString, 256));
		messageItem.SetText4(CultureInfo.CurrentUICulture.Name);
		messageItem.SetDateTimeOffset(DateTimeOffset.UtcNow);
		messageItem.SetText5(_name2);
		queue.Enqueue(messageItem);
		RunAction();
	}

	private static void RunAction()
	{
		if (Interlocked.CompareExchange(ref _count2, 1, 0) == 0)
		{
			Task.Run((Func<Task>)UpdateAsync);
		}
	}

	private static async Task UpdateAsync()
	{
		try
		{
			MessageItem result;
			while (_queue.TryDequeue(out result))
			{
				Interlocked.Decrement(ref _count);
				try
				{
					_asyncLocal.Value = true;
					await BoosterXApiClient.SendHttpRequestAsync("ClientError", result).ConfigureAwait(continueOnCapturedContext: false);
				}
				catch (Exception ex)
				{
					RunAction("Remote error reporting failed: " + ex.GetType().Name);
				}
				finally
				{
					_asyncLocal.Value = false;
				}
			}
		}
		finally
		{
			Interlocked.Exchange(ref _count2, 0);
			if (!_queue.IsEmpty)
			{
				RunAction();
			}
		}
	}

	private static string FormatText(string value, Exception exception)
	{
		if (exception != null && !string.Equals(value, exception.Message, StringComparison.Ordinal))
		{
			if (!string.IsNullOrWhiteSpace(value))
			{
				return value + Environment.NewLine + exception.Message;
			}
			return exception.Message;
		}
		return value ?? string.Empty;
	}

	private static string FormatText(string value, int count)
	{
		if (string.IsNullOrEmpty(value))
		{
			return string.Empty;
		}
		string folderPath = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
		if (!string.IsNullOrEmpty(folderPath))
		{
			value = value.Replace(folderPath, "%USERPROFILE%");
		}
		if (value.Length > count)
		{
			return value.Substring(0, count);
		}
		return value;
	}

	private static void RunAction(string value, string text, Exception exception, string text3, bool flag4)
	{
		if (!(Validate2() || flag4))
		{
			return;
		}
		lock (_syncRoot)
		{
			string text4 = null;
			string text5 = ((_isEnabled || exception != null) ? text : _pawnIoService.TryResolve(value, text, DateTime.UtcNow, out text4));
			if (text4 != null)
			{
				RunActionString(BuildText("INFO", text4, null));
			}
			if (text5 != null || exception != null)
			{
				RunActionString((text5 == text) ? text3 : BuildText(value, text5, exception));
			}
		}
	}

	private static void RunActionString(string value)
	{
		lock (_syncRoot)
		{
			try
			{
				CryptoHelper3.DeletePath(_name, value + Environment.NewLine, 5242880L, 4);
			}
			catch (IOException)
			{
			}
			catch (UnauthorizedAccessException)
			{
			}
			catch (SecurityException ex3)
			{
				System.Diagnostics.Trace.WriteLine("Log file synchronization unavailable: " + ex3.Message);
			}
			catch (WaitHandleCannotBeOpenedException ex4)
			{
				System.Diagnostics.Trace.WriteLine("Log file synchronization unavailable: " + ex4.Message);
			}
		}
	}

	private static void RunAction2()
	{
		if (!Validate2() || _isEnabled)
		{
			return;
		}
		lock (_syncRoot)
		{
			string text = _pawnIoService.GetText();
			if (text != null)
			{
				RunActionString(BuildText("INFO", text, null));
			}
		}
	}

	private static bool Validate()
	{
		try
		{
			bool? writeErrors = AppSettings.Stored.GetWriteErrors();
			bool flag = false;
			return !(writeErrors == false);
		}
		catch
		{
			return true;
		}
	}

	private static bool Validate2()
	{
		try
		{
			return AppSettings.Stored.GetWriteLogs().GetValueOrDefault();
		}
		catch
		{
			return false;
		}
	}

	internal static bool Validate(string value)
	{
		if (value != null)
		{
			if (!value.StartsWith("[Amd", StringComparison.Ordinal) && !value.StartsWith("[AutoCo", StringComparison.Ordinal))
			{
				return value.StartsWith("[StresserX]", StringComparison.Ordinal);
			}
			return true;
		}
		return false;
	}

	private static bool Validate3()
	{
		try
		{
			bool? writeLogs = AppSettings.Stored.GetWriteLogs();
			bool flag = false;
			return !(writeLogs == false);
		}
		catch (Exception ex)
		{
			System.Diagnostics.Trace.WriteLine("Local diagnostic preference unavailable: " + ex.GetType().Name);
			return false;
		}
	}

	internal static string BuildText(string value)
	{
		StringBuilder stringBuilder = new StringBuilder();
		string text = value ?? _name;
		string[] array = new string[2]
		{
			text + ".1",
			text
		};
		foreach (string path in array)
		{
			try
			{
				if (!File.Exists(path))
				{
					continue;
				}
				FileStream fileStream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
				try
				{
					bool flag;
					if (flag = fileStream.Length > 524288L)
					{
						fileStream.Seek(-524288L, SeekOrigin.End);
					}
					StreamReader streamReader = new StreamReader(fileStream, Encoding.UTF8);
					try
					{
						if (flag)
						{
							streamReader.ReadLine();
						}
						string text2;
						while ((text2 = streamReader.ReadLine()) != null)
						{
							int num = text2.IndexOf("] [", StringComparison.Ordinal);
							int num2 = ((num < 0) ? (-1) : text2.IndexOf("] ", num + 3, StringComparison.Ordinal));
							if (num2 >= 0 && Validate(text2.Substring(num2 + 2)))
							{
								stringBuilder.AppendLine(FormatText(text2, 8192));
							}
						}
					}
					finally
					{
						((IDisposable)streamReader).Dispose();
					}
				}
				finally
				{
					((IDisposable)fileStream).Dispose();
				}
			}
			catch (Exception ex) when (((ex is IOException || ex is UnauthorizedAccessException) ? 1 : 0) != 0)
			{
				stringBuilder.AppendLine("[SupportExport] local log unavailable: " + ex.GetType().Name);
			}
		}
		return stringBuilder.ToString();
	}

	private static bool Validate4()
	{
		try
		{
			return AppSettings.Stored.GetShowErrors().GetValueOrDefault();
		}
		catch
		{
			return false;
		}
	}
}
