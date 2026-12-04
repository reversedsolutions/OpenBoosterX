using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Pipes;
using System.Runtime.CompilerServices;
using BoosterX.Internal.DiscordRPC;

namespace BoosterX.Core;

public sealed class NamedPipeService : IDisposable, IIDiscordRpcLoggerProvider
{
	private IDiscordRpcLogger _discordRpcLogger;

	private int _number;

	private NamedPipeClientStream _namedPipeClientStream;

	private byte[] _buffer = new byte[LengthRecord.Count];

	private Queue<LengthRecord> _queue = new Queue<LengthRecord>();

	private object _state = new object();

	private volatile bool _isEnabled;

	private volatile bool _isEnabled2 = true;

	private object _state2 = new object();

	public NamedPipeService()
	{
		_buffer = new byte[LengthRecord.Count];
		SetIDiscordRpcLogger(new DiscordRpcLoggerKindManager2());
		_namedPipeClientStream = null;
	}

	[SpecialName]
	[CompilerGenerated]
	public IDiscordRpcLogger GetIDiscordRpcLogger()
	{
		return _discordRpcLogger;
	}

	IDiscordRpcLogger IIDiscordRpcLoggerProvider.GetIDiscordRpcLogger()
	{

		return this.GetIDiscordRpcLogger();
	}

	[SpecialName]
	[CompilerGenerated]
	public void SetIDiscordRpcLogger(IDiscordRpcLogger discordRpcLogger)
	{
		_discordRpcLogger = discordRpcLogger;
	}

	void IIDiscordRpcLoggerProvider.SetIDiscordRpcLogger(IDiscordRpcLogger discordRpcLogger)
	{

		this.SetIDiscordRpcLogger(discordRpcLogger);
	}

	[SpecialName]
	public bool Validate()
	{
		if (_isEnabled2)
		{
			return false;
		}
		lock (_state2)
		{
			return _namedPipeClientStream != null && _namedPipeClientStream.IsConnected;
		}
	}

	bool IIDiscordRpcLoggerProvider.Validate()
	{

		return this.Validate();
	}

	[SpecialName]
	[CompilerGenerated]
	public int GetNumber()
	{
		return _number;
	}

	int IIDiscordRpcLoggerProvider.GetNumber()
	{

		return this.GetNumber();
	}

	private void SetNumber(int value)
	{
		_number = value;
	}

	public bool Validate2(int value)
	{
		GetIDiscordRpcLogger().RunAction("ManagedNamedPipeClient.Connection({0})", value);
		if (_isEnabled)
		{
			throw new ObjectDisposedException("NamedPipe");
		}
		if (value > 9)
		{
			throw new ArgumentOutOfRangeException("value", "Argument cannot be greater than 9");
		}
		int value2 = 0;
		if (value >= 0)
		{
			value2 = value;
		}
		using (IEnumerator<string> enumerator = DiscordIpcClient.ResolveString(value2).GetEnumerator())
		{
			if (enumerator.MoveNext())
			{
				string current = enumerator.Current;
				if (!ValidateString(current))
				{
					return false;
				}
				RunAction();
				return true;
			}
		}
		return false;
	}

	bool IIDiscordRpcLoggerProvider.Validate2(int value)
	{

		return this.Validate2(value);
	}

	private bool ValidateString(string value)
	{
		if (_isEnabled)
		{
			throw new ObjectDisposedException("_stream");
		}
		try
		{
			lock (_state2)
			{
				GetIDiscordRpcLogger().RunAction2("Attempting to connect to '{0}'", value);
				_namedPipeClientStream = new NamedPipeClientStream(".", value, PipeDirection.InOut, PipeOptions.Asynchronous);
				_namedPipeClientStream.Connect(0);
			}
			GetIDiscordRpcLogger().RunAction2("Connected to '{0}'", value);
			SetNumber(int.Parse(value.Substring(value.LastIndexOf('-'))));
			_isEnabled2 = false;
		}
		catch (Exception ex)
		{
			GetIDiscordRpcLogger().RunAction4("Failed connection to {0}. {1}", value, ex.Message);
			CleanupResources();
		}
		GetIDiscordRpcLogger().RunAction("Done. Result: {0}", _isEnabled2);
		return !_isEnabled2;
	}

	private void RunAction()
	{
		if (_isEnabled2)
		{
			return;
		}
		try
		{
			lock (_state2)
			{
				if (_namedPipeClientStream != null && _namedPipeClientStream.IsConnected)
				{
					GetIDiscordRpcLogger().RunAction("Begining Read of {0} bytes", _buffer.Length);
					_namedPipeClientStream.BeginRead(_buffer, 0, _buffer.Length, CleanupResourcesAsyncResult, _namedPipeClientStream.IsConnected);
				}
			}
		}
		catch (ObjectDisposedException)
		{
			GetIDiscordRpcLogger().RunAction3("Attempted to start reading from a disposed pipe");
		}
		catch (InvalidOperationException)
		{
			GetIDiscordRpcLogger().RunAction3("Attempted to start reading from a closed pipe");
		}
		catch (Exception ex3)
		{
			GetIDiscordRpcLogger().RunAction4("An exception occured while starting to read a stream: {0}", ex3.Message);
			GetIDiscordRpcLogger().RunAction4(ex3.StackTrace);
		}
	}

	private void CleanupResourcesAsyncResult(IAsyncResult asyncResult)
	{
		GetIDiscordRpcLogger().RunAction("Ending Read");
		int num = 0;
		try
		{
			lock (_state2)
			{
				if (_namedPipeClientStream == null || !_namedPipeClientStream.IsConnected)
				{
					return;
				}
				num = _namedPipeClientStream.EndRead(asyncResult);
			}
		}
		catch (IOException)
		{
			GetIDiscordRpcLogger().RunAction3("Attempted to end reading from a closed pipe");
			return;
		}
		catch (NullReferenceException)
		{
			GetIDiscordRpcLogger().RunAction3("Attempted to read from a null pipe");
			return;
		}
		catch (ObjectDisposedException)
		{
			GetIDiscordRpcLogger().RunAction3("Attemped to end reading from a disposed pipe");
			return;
		}
		catch (Exception ex4)
		{
			GetIDiscordRpcLogger().RunAction4("An exception occured while ending a read of a stream: {0}", ex4.Message);
			GetIDiscordRpcLogger().RunAction4(ex4.StackTrace);
			return;
		}
		GetIDiscordRpcLogger().RunAction("Read {0} bytes", num);
		if (num > 0)
		{
			MemoryStream memoryStream = new MemoryStream(_buffer, 0, num);
			try
			{
				LengthRecord item = default(LengthRecord);
				if (item.IsValidStream(memoryStream))
				{
					GetIDiscordRpcLogger().RunAction("Read a frame: {0}", item.GetHandshakeMode());
					lock (_state)
					{
						_queue.Enqueue(item);
					}
				}
				else
				{
					GetIDiscordRpcLogger().RunAction4("Pipe failed to read from the data received by the stream.");
					CleanupResources();
				}
			}
			catch (Exception ex5)
			{
				GetIDiscordRpcLogger().RunAction4("A exception has occured while trying to parse the pipe data: {0}", ex5.Message);
				CleanupResources();
			}
			finally
			{
				((IDisposable)memoryStream).Dispose();
			}
		}
		else
		{
			GetIDiscordRpcLogger().RunAction4("Empty frame was read on {0}, aborting.", Environment.OSVersion);
			CleanupResources();
		}
		if (!_isEnabled2 && Validate())
		{
			GetIDiscordRpcLogger().RunAction("Starting another read");
			RunAction();
		}
	}

	public bool TryGetValue(out LengthRecord lengthRecord)
	{
		if (_isEnabled)
		{
			throw new ObjectDisposedException("_stream");
		}
		lock (_state)
		{
			if (_queue.Count == 0)
			{
				lengthRecord = default(LengthRecord);
				return false;
			}
			lengthRecord = _queue.Dequeue();
			return true;
		}
	}

	bool IIDiscordRpcLoggerProvider.TryGetValue(out LengthRecord lengthRecord)
	{

		return this.TryGetValue(out lengthRecord);
	}

	public bool IsValidLengthRecord(LengthRecord lengthRecord)
	{
		if (_isEnabled)
		{
			throw new ObjectDisposedException("_stream");
		}
		if (!_isEnabled2 && Validate())
		{
			try
			{
				lengthRecord.ApplyStream(_namedPipeClientStream);
				return true;
			}
			catch (IOException ex)
			{
				GetIDiscordRpcLogger().RunAction4("Failed to write frame because of a IO Exception: {0}", ex.Message);
			}
			catch (ObjectDisposedException)
			{
				GetIDiscordRpcLogger().RunAction3("Failed to write frame as the stream was already disposed");
			}
			catch (InvalidOperationException)
			{
				GetIDiscordRpcLogger().RunAction3("Failed to write frame because of a invalid operation");
			}
			CleanupResources();
			return false;
		}
		GetIDiscordRpcLogger().RunAction4("Failed to write frame because the stream is closed");
		return false;
	}

	bool IIDiscordRpcLoggerProvider.IsValidLengthRecord(LengthRecord lengthRecord)
	{

		return this.IsValidLengthRecord(lengthRecord);
	}

	public void CleanupResources()
	{
		lock (_state2)
		{
			NamedPipeClientStream namedPipeClientStream = _namedPipeClientStream;
			_namedPipeClientStream = null;
			_isEnabled2 = true;
			if (namedPipeClientStream != null)
			{
				try
				{
					namedPipeClientStream.Dispose();
					return;
				}
				catch (Exception ex)
				{
					GetIDiscordRpcLogger().RunAction("Failed to dispose pipe: {0}", ex.Message);
					return;
				}
			}
		}
	}

	void IIDiscordRpcLoggerProvider.CleanupResources()
	{

		this.CleanupResources();
	}

	public void Dispose()
	{
		if (_isEnabled)
		{
			return;
		}
		if (!_isEnabled2)
		{
			CleanupResources();
		}
		lock (_state2)
		{
			if (_namedPipeClientStream != null)
			{
				_namedPipeClientStream.Dispose();
				_namedPipeClientStream = null;
			}
		}
		_isEnabled = true;
	}

	void IDisposable.Dispose()
	{

		this.Dispose();
	}

	public static string FormatText(int value)
	{
		return string.Empty;
	}

	public static string FormatTextInt32(int value, string text)
	{
		return string.Empty;
	}

	public static string GetString()
	{
		return string.Empty;
	}

	public static bool Validate3()
	{
		return true;
	}
}
