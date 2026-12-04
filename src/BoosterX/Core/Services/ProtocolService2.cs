using System;
using System.Diagnostics;
using System.IO;
using System.IO.Pipes;
using System.Security.AccessControl;
using System.Security.Principal;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace BoosterX.Core;

internal sealed class ProtocolService2 : IDisposable
{
	private static readonly UTF8Encoding _uTF8Encoding = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false, throwOnInvalidBytes: true);

	private readonly string _name;

	private readonly Mutex _mutex;

	private readonly CancellationTokenSource _cts = new CancellationTokenSource();

	private readonly Action<string> _callback;

	private readonly object _syncRoot = new object();

	private NamedPipeServerStream _namedPipeServerStream;

	private bool _isEnabled;

	private readonly bool _flag;

	private readonly Task _task = Task.CompletedTask;

	internal ProtocolService2(string value, Action<string> callback)
	{
		_name = value;
		_callback = callback ?? throw new ArgumentNullException("callback");
		using WindowsIdentity windowsIdentity = WindowsIdentity.GetCurrent();
		MutexSecurity mutexSecurity = new MutexSecurity();
		mutexSecurity.AddAccessRule(new MutexAccessRule(windowsIdentity.User, MutexRights.FullControl, AccessControlType.Allow));
		_mutex = new Mutex(initiallyOwned: false, "Local\\" + value, out var _, mutexSecurity);
		try
		{
			_flag = _mutex.WaitOne(0);
		}
		catch (AbandonedMutexException)
		{
			_flag = true;
		}
		if (GetFlag())
		{
			try
			{
				_namedPipeServerStream = GetNamedPipeServerStream();
				_task = CancelOperationAsync();
				return;
			}
			catch
			{
				_mutex.ReleaseMutex();
				_mutex.Dispose();
				_cts.Dispose();
				throw;
			}
		}
	}

	internal bool GetFlag()
	{
		return _flag;
	}

	internal Task GetTask()
	{
		return _task;
	}

	internal static string GetText()
	{
		using WindowsIdentity windowsIdentity = WindowsIdentity.GetCurrent();
		using Process process = Process.GetCurrentProcess();
		return "BoosterX.Navigation." + windowsIdentity.User.Value + "." + process.SessionId;
	}

	private NamedPipeServerStream GetNamedPipeServerStream()
	{
		using WindowsIdentity windowsIdentity = WindowsIdentity.GetCurrent();
		PipeSecurity pipeSecurity = new PipeSecurity();
		pipeSecurity.AddAccessRule(new PipeAccessRule(new SecurityIdentifier(WellKnownSidType.NetworkSid, null), PipeAccessRights.FullControl, AccessControlType.Deny));
		pipeSecurity.AddAccessRule(new PipeAccessRule(windowsIdentity.User, PipeAccessRights.FullControl, AccessControlType.Allow));
		return new NamedPipeServerStream(_name, PipeDirection.InOut, 1, PipeTransmissionMode.Byte, PipeOptions.Asynchronous, 4096, 4096, pipeSecurity);
	}

	private async Task CancelOperationAsync()
	{
		while (!_cts.IsCancellationRequested)
		{
			NamedPipeServerStream namedPipeServerStream;
			lock (_syncRoot)
			{
				namedPipeServerStream = _namedPipeServerStream;
			}
			if (namedPipeServerStream == null)
			{
				break;
			}
			try
			{
				await namedPipeServerStream.WaitForConnectionAsync(_cts.Token).ConfigureAwait(continueOnCapturedContext: false);
				using CancellationTokenSource cancellationTokenSource = CancellationTokenSource.CreateLinkedTokenSource(_cts.Token);
				cancellationTokenSource.CancelAfter(3000);
				using (cancellationTokenSource.Token.Register(namedPipeServerStream.Dispose))
				{
					using Process process = Process.GetCurrentProcess();
					byte[] bytes = BitConverter.GetBytes(process.Id);
					await namedPipeServerStream.WriteAsync(bytes, 0, bytes.Length, cancellationTokenSource.Token).ConfigureAwait(continueOnCapturedContext: false);
					string text = await FormatTextAsync(namedPipeServerStream, cancellationTokenSource.Token).ConfigureAwait(continueOnCapturedContext: false);
					if (ProtocolHelper.TryGetValue(new string[2] { "--open-uri", text }, out var _))
					{
						_callback(text);
						await namedPipeServerStream.WriteAsync(new byte[1] { 1 }, 0, 1, cancellationTokenSource.Token).ConfigureAwait(continueOnCapturedContext: false);
					}
				}
			}
			catch (Exception ex) when (ex is IOException || ex is OperationCanceledException || ex is ObjectDisposedException || ex is DecoderFallbackException || ex is ArgumentException)
			{
				if (!_cts.IsCancellationRequested)
				{
					AppLogger.WarnString("[Protocol] Link connection was rejected or interrupted.", ex);
				}
			}
			catch (Exception exception)
			{
				AppLogger.WarnString("[Protocol] Link delivery failed.", exception);
			}
			finally
			{
				lock (_syncRoot)
				{
					namedPipeServerStream.Dispose();
					_namedPipeServerStream = null;
				}
			}
			lock (_syncRoot)
			{
				if (_cts.IsCancellationRequested)
				{
					break;
				}
				try
				{
					_namedPipeServerStream = GetNamedPipeServerStream();
				}
				catch (Exception exception2)
				{
					AppLogger.Error("[Protocol] Could not restart the link listener.", exception2);
					break;
				}
			}
			namedPipeServerStream = null;
		}
	}

	internal static async Task<bool> ValidateAsync(string value, string text, int count2, Action<int> callback)
	{
		if (ProtocolHelper.TryGetValue(new string[2] { "--open-uri", text }, out var _))
		{
			try
			{
				using CancellationTokenSource cancellationTokenSource = new CancellationTokenSource(count2);
				using NamedPipeClientStream namedPipeClientStream = new NamedPipeClientStream(".", value, PipeDirection.InOut, PipeOptions.Asynchronous, TokenImpersonationLevel.Identification);
				using (cancellationTokenSource.Token.Register(namedPipeClientStream.Dispose))
				{
					await namedPipeClientStream.ConnectAsync(count2, cancellationTokenSource.Token).ConfigureAwait(continueOnCapturedContext: false);
					byte[] array = new byte[4];
					await ApplyStreamAsync(namedPipeClientStream, array, cancellationTokenSource.Token).ConfigureAwait(continueOnCapturedContext: false);
					int num = BitConverter.ToInt32(array, 0);
					if (num <= 0)
					{
						return false;
					}
					callback?.Invoke(num);
					byte[] bytes = _uTF8Encoding.GetBytes(text);
					byte[] bytes2 = BitConverter.GetBytes(bytes.Length);
					await namedPipeClientStream.WriteAsync(bytes2, 0, bytes2.Length, cancellationTokenSource.Token).ConfigureAwait(continueOnCapturedContext: false);
					await namedPipeClientStream.WriteAsync(bytes, 0, bytes.Length, cancellationTokenSource.Token).ConfigureAwait(continueOnCapturedContext: false);
					byte[] array2 = new byte[1];
					await ApplyStreamAsync(namedPipeClientStream, array2, cancellationTokenSource.Token).ConfigureAwait(continueOnCapturedContext: false);
					return array2[0] == 1;
				}
			}
			catch (Exception ex) when (ex is IOException || ex is TimeoutException || ex is OperationCanceledException || ex is ObjectDisposedException || ex is UnauthorizedAccessException)
			{
				AppLogger.WarnString("[Protocol] The running instance did not accept the link.", ex);
				return false;
			}
		}
		return false;
	}

	private static async Task<string> FormatTextAsync(Stream stream, CancellationToken cancellationToken)
	{
		byte[] array = new byte[4];
		await ApplyStreamAsync(stream, array, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		int num = BitConverter.ToInt32(array, 0);
		if (num > 0 && num <= 8192)
		{
			byte[] bytes = new byte[num];
			await ApplyStreamAsync(stream, bytes, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
			return _uTF8Encoding.GetString(bytes);
		}
		throw new IOException("Invalid link frame length.");
	}

	private static async Task ApplyStreamAsync(Stream stream, byte[] bytes, CancellationToken cancellationToken)
	{
		int num;
		for (int i = 0; i < bytes.Length; i += num)
		{
			num = await stream.ReadAsync(bytes, i, bytes.Length - i, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
			if (num == 0)
			{
				throw new EndOfStreamException();
			}
		}
	}

	public void Dispose()
	{
		if (!_isEnabled)
		{
			_isEnabled = true;
			_cts.Cancel();
			lock (_syncRoot)
			{
				_namedPipeServerStream?.Dispose();
			}
			if (GetFlag())
			{
				_mutex.ReleaseMutex();
			}
			_mutex.Dispose();
			GetTask().ContinueWith(CleanupResources, TaskScheduler.Default);
		}
	}

	void IDisposable.Dispose()
	{

		this.Dispose();
	}

	private void CleanupResources(Task task)
	{
		_cts.Dispose();
	}
}
