using System;
using System.Collections.Generic;
using System.Threading;
using BoosterX.Internal.DiscordRPC;
using BoosterX.Internal.Json;
using BoosterX.UI;

namespace BoosterX.Core;

internal sealed class StateModel6 : IDisposable
{
	public static readonly int Count = 1;

	public static readonly int Count2 = 1000;

	private static readonly bool _isEnabled = true;

	private static readonly bool _isEnabled2 = false;

	private IDiscordRpcLogger _discordRpcLogger;

	private TimeCreatedModelEventHandler __value;

	private DisconnectedMode _disconnectedMode;

	private readonly object _state = new object();

	private ApiEndpointDto _apiEndpointDto;

	private readonly object _syncRoot = new object();

	private volatile bool _isEnabled3;

	private volatile bool _isEnabled4;

	private bool _flag;

	private string _text;

	private int _count;

	private long _length;

	private Thread _thread;

	private IIDiscordRpcLoggerProvider _iDiscordRpcLoggerProvider;

	private int _count2;

	private readonly object _syncRoot2 = new object();

	private readonly uint _count3;

	private Queue<ICloseCommand> _queue;

	private readonly object _syncRoot3 = new object();

	private readonly uint _count4;

	private Queue<TimeCreatedModel> _queue2;

	private AutoResetEvent _autoResetEvent = new AutoResetEvent(initialState: false);

	private MaximumModel _maximumModel;

	public DisconnectedMode State
	{
		get
		{
			lock (_state)
			{
				return _disconnectedMode;
			}
		}
	}

	public StateModel6(string value, int count, int count2, IIDiscordRpcLoggerProvider iDiscordRpcLoggerProvider, uint count4 = 128u, uint count5 = 512u)
	{
		_text = value;
		_count = count;
		_count2 = count2;
		_iDiscordRpcLoggerProvider = iDiscordRpcLoggerProvider;
		SetFlag(enabled: true);
		ApplyIDiscordRpcLogger(new DiscordRpcLogger());
		_maximumModel = new MaximumModel(500, 60000);
		_count3 = count5;
		_queue = new Queue<ICloseCommand>((int)(_count3 + 1));
		_count4 = count4;
		_queue2 = new Queue<TimeCreatedModel>((int)(_count4 + 1));
		_length = 0L;
	}

	public IDiscordRpcLogger GetDiscordRpcLogger()
	{
		return _discordRpcLogger;
	}

	public void ApplyIDiscordRpcLogger(IDiscordRpcLogger discordRpcLogger)
	{
		_discordRpcLogger = discordRpcLogger;
		if (_iDiscordRpcLoggerProvider != null)
		{
			_iDiscordRpcLoggerProvider.SetIDiscordRpcLogger(discordRpcLogger);
		}
	}

	public void Subscribe(TimeCreatedModelEventHandler input)
	{
		TimeCreatedModelEventHandler timeCreatedModelEventHandler = __value;
		TimeCreatedModelEventHandler timeCreatedModelEventHandler2;
		do
		{
			timeCreatedModelEventHandler2 = timeCreatedModelEventHandler;
			TimeCreatedModelEventHandler value = (TimeCreatedModelEventHandler)Delegate.Combine(timeCreatedModelEventHandler2, input);
			timeCreatedModelEventHandler = Interlocked.CompareExchange(ref __value, value, timeCreatedModelEventHandler2);
		}
		while ((object)timeCreatedModelEventHandler != timeCreatedModelEventHandler2);
	}

	public void Unsubscribe(TimeCreatedModelEventHandler input)
	{
		TimeCreatedModelEventHandler timeCreatedModelEventHandler = __value;
		TimeCreatedModelEventHandler timeCreatedModelEventHandler2;
		do
		{
			timeCreatedModelEventHandler2 = timeCreatedModelEventHandler;
			TimeCreatedModelEventHandler value = (TimeCreatedModelEventHandler)Delegate.Remove(timeCreatedModelEventHandler2, input);
			timeCreatedModelEventHandler = Interlocked.CompareExchange(ref __value, value, timeCreatedModelEventHandler2);
		}
		while ((object)timeCreatedModelEventHandler != timeCreatedModelEventHandler2);
	}

	public ApiEndpointDto GetApiEndpointDto()
	{
		ApiEndpointDto apiEndpointDto = null;
		lock (_syncRoot)
		{
			return _apiEndpointDto;
		}
	}

	public bool Validate()
	{
		return _thread != null;
	}

	public bool GetFlag()
	{
		return _flag;
	}

	public void SetFlag(bool enabled)
	{
		_flag = enabled;
	}

	private long CalculateValue()
	{
		_length++;
		return _length;
	}

	internal void ApplyICloseCommand(ICloseCommand closeCommand)
	{
		GetDiscordRpcLogger().RunAction("Enqueue Command: {0}", closeCommand.GetType().FullName);
		if (_isEnabled3 || _isEnabled4)
		{
			return;
		}
		lock (_syncRoot2)
		{
			if (_queue.Count == _count3)
			{
				GetDiscordRpcLogger().RunAction4("Too many enqueued commands, dropping oldest one. Maybe you are pushing new presences to fast?");
				_queue.Dequeue();
			}
			_queue.Enqueue(closeCommand);
		}
	}

	private void ApplyTimeCreatedModel(TimeCreatedModel timeCreatedModel)
	{
		try
		{
			if (__value != null)
			{
				__value(this, timeCreatedModel);
			}
		}
		catch (Exception ex)
		{
			GetDiscordRpcLogger().RunAction4("Unhandled Exception while processing event: {0}", ex.GetType().FullName);
			GetDiscordRpcLogger().RunAction4(ex.Message);
			GetDiscordRpcLogger().RunAction4(ex.StackTrace);
		}
		if (_count4 == 0)
		{
			GetDiscordRpcLogger().RunAction("Enqueued Message, but queue size is 0.");
			return;
		}
		GetDiscordRpcLogger().RunAction("Enqueue Message: {0}", timeCreatedModel.Type);
		lock (_syncRoot3)
		{
			if (_queue2.Count == _count4)
			{
				GetDiscordRpcLogger().RunAction3("Too many enqueued messages, dropping oldest one.");
				_queue2.Dequeue();
			}
			_queue2.Enqueue(timeCreatedModel);
		}
	}

	internal TimeCreatedModel GetTimeCreatedModel()
	{
		lock (_syncRoot3)
		{
			if (_queue2.Count == 0)
			{
				return null;
			}
			return _queue2.Dequeue();
		}
	}

	internal TimeCreatedModel[] GetTimeCreatedModel2()
	{
		lock (_syncRoot3)
		{
			TimeCreatedModel[] result = _queue2.ToArray();
			_queue2.Clear();
			return result;
		}
	}

	private void CleanupResources()
	{
		GetDiscordRpcLogger().RunAction2("RPC Connection Started");
		if (GetDiscordRpcLogger().GetDiscordRpcLoggerKind() <= (DiscordRpcLoggerKind)1)
		{
			GetDiscordRpcLogger().RunAction("============================");
			GetDiscordRpcLogger().RunAction("Pipe:                 " + _iDiscordRpcLoggerProvider.GetType().FullName);
			GetDiscordRpcLogger().RunAction("Platform:             " + Environment.OSVersion.ToString());
			GetDiscordRpcLogger().RunAction("DotNet:               " + Environment.Version.ToString());
			GetDiscordRpcLogger().RunAction("applicationID:        " + _text);
			GetDiscordRpcLogger().RunAction("targetPipe:           " + _count2);
			GetDiscordRpcLogger().RunAction("POLL_RATE:            " + Count2);
			GetDiscordRpcLogger().RunAction("_maxRtQueueSize:      " + _count3);
			GetDiscordRpcLogger().RunAction("_maxRxQueueSize:      " + _count4);
			GetDiscordRpcLogger().RunAction("============================");
		}
		if (!_isEnabled3 && !_isEnabled4)
		{
			try
			{
				if (_iDiscordRpcLoggerProvider == null)
				{
					GetDiscordRpcLogger().RunAction4("Something bad has happened with our pipe client!");
					_isEnabled3 = true;
					return;
				}
				GetDiscordRpcLogger().RunAction("Connecting to the pipe through the {0}", _iDiscordRpcLoggerProvider.GetType().FullName);
				if (_iDiscordRpcLoggerProvider.Validate2(_count2))
				{
					GetDiscordRpcLogger().RunAction("Connected to the pipe. Attempting to establish handshake...");
					ApplyTimeCreatedModel(new ConnectedPipeModel
					{
						ConnectedPipe = _iDiscordRpcLoggerProvider.GetNumber()
					});
					RunAction2();
					GetDiscordRpcLogger().RunAction("Connection Established. Starting reading loop...");
					bool flag = true;
					while (flag && !_isEnabled3 && !_isEnabled4 && _iDiscordRpcLoggerProvider.Validate())
					{
						if (_iDiscordRpcLoggerProvider.TryGetValue(out var lengthRecord))
						{
							GetDiscordRpcLogger().RunAction("Read Payload: {0}", lengthRecord.GetHandshakeMode());
							switch (lengthRecord.GetHandshakeMode())
							{
							default:
								GetDiscordRpcLogger().RunAction4("Invalid opcode: {0}", lengthRecord.GetHandshakeMode());
								flag = false;
								break;
							case HandshakeMode.Frame:
							{
								if (_isEnabled4)
								{
									GetDiscordRpcLogger().RunAction3("Skipping frame because we are shutting down.");
									break;
								}
								if (lengthRecord.GetByte() == null)
								{
									GetDiscordRpcLogger().RunAction4("We received no data from the frame so we cannot get the event payload!");
									break;
								}
								EvtDto evtDto = null;
								try
								{
									evtDto = lengthRecord.Compute<EvtDto>();
								}
								catch (Exception ex)
								{
									GetDiscordRpcLogger().RunAction4("Failed to parse event! {0}", ex.Message);
									GetDiscordRpcLogger().RunAction4("Data: {0}", lengthRecord.Message);
								}
								try
								{
									if (evtDto != null)
									{
										AddEntry(evtDto);
									}
								}
								catch (Exception ex2)
								{
									GetDiscordRpcLogger().RunAction4("Failed to process event! {0}", ex2.Message);
									GetDiscordRpcLogger().RunAction4("Data: {0}", lengthRecord.Message);
								}
								break;
							}
							case HandshakeMode.Close:
							{
								CodeDto3 codeDto = lengthRecord.Compute<CodeDto3>();
								GetDiscordRpcLogger().RunAction3("We have been told to terminate by discord: ({0}) {1}", codeDto.Code, codeDto.Reason);
								ApplyTimeCreatedModel(new ReasonModel4
								{
									Code = codeDto.Code,
									Reason = codeDto.Reason
								});
								flag = false;
								break;
							}
							case HandshakeMode.Ping:
								GetDiscordRpcLogger().RunAction("PING");
								lengthRecord.SetHandshakeMode(HandshakeMode.Pong);
								_iDiscordRpcLoggerProvider.IsValidLengthRecord(lengthRecord);
								break;
							case HandshakeMode.Pong:
								GetDiscordRpcLogger().RunAction("PONG");
								break;
							}
						}
						if (!_isEnabled3 && _iDiscordRpcLoggerProvider.Validate())
						{
							RunAction();
							_autoResetEvent.WaitOne(Count2);
						}
					}
					GetDiscordRpcLogger().RunAction("Left main read loop for some reason. Aborting: {0}, Shutting Down: {1}", _isEnabled3, _isEnabled4);
				}
				else
				{
					GetDiscordRpcLogger().RunAction4("Failed to connect for some reason.");
					ApplyTimeCreatedModel(new FailedPipeModel
					{
						FailedPipe = _count2
					});
				}
			}
			catch (Exception ex3)
			{
				GetDiscordRpcLogger().RunAction4("Unhandled Exception: {0}", ex3.GetType().FullName);
				GetDiscordRpcLogger().RunAction4(ex3.Message);
				GetDiscordRpcLogger().RunAction4(ex3.StackTrace);
			}
			finally
			{
				if (_iDiscordRpcLoggerProvider != null)
				{
					GetDiscordRpcLogger().RunAction("Closing the named pipe.");
					_iDiscordRpcLoggerProvider.CleanupResources();
				}
				ApplyDisconnectedMode(DisconnectedMode.Disconnected);
			}
		}
		GetDiscordRpcLogger().RunAction("Left Main Loop");
		if (_iDiscordRpcLoggerProvider != null)
		{
			_iDiscordRpcLoggerProvider.Dispose();
		}
		GetDiscordRpcLogger().RunAction2("Thread Terminated, no longer performing RPC connection.");
	}

	private void AddEntry(EvtDto evtDto)
	{
		GetDiscordRpcLogger().RunAction2("Handling Response. Cmd: {0}, Event: {1}", evtDto.Command, evtDto.Evt);
		if (evtDto.Evt.HasValue && evtDto.Evt.Value == ReadyMode.Error)
		{
			GetDiscordRpcLogger().RunAction4("Error received from the RPC");
			CodeDto2 codeDto = evtDto.Compute<CodeDto2>();
			GetDiscordRpcLogger().RunAction4("Server responded with an error message: ({0}) {1}", codeDto.Code.ToString(), codeDto.Message);
			ApplyTimeCreatedModel(codeDto);
		}
		else if (State == DisconnectedMode.Connecting && evtDto.Command == DispatchMode.Dispatch && evtDto.Evt.HasValue && evtDto.Evt.Value == ReadyMode.Ready)
		{
			GetDiscordRpcLogger().RunAction2("Connection established with the RPC");
			ApplyDisconnectedMode(DisconnectedMode.Connected);
			_maximumModel.RunAction();
			ConfigDto configDto = evtDto.Compute<ConfigDto>();
			lock (_syncRoot)
			{
				_apiEndpointDto = configDto.Config;
				configDto.User.SetCdnEndpoint(_apiEndpointDto);
			}
			ApplyTimeCreatedModel(configDto);
		}
		else if (State == DisconnectedMode.Connected)
		{
			switch (evtDto.Command)
			{
			default:
				GetDiscordRpcLogger().RunAction4("Unknown frame was received! {0}", evtDto.Command);
				break;
			case DispatchMode.Dispatch:
				ApplyEvtDto(evtDto);
				break;
			case DispatchMode.SetActivity:
			{
				if (evtDto.Data == null)
				{
					ApplyTimeCreatedModel(new PresenceModel());
					break;
				}
				ApplicationIdDto applicationIdDto = evtDto.Compute<ApplicationIdDto>();
				ApplyTimeCreatedModel(new PresenceModel(applicationIdDto));
				break;
			}
			case DispatchMode.Subscribe:
			case DispatchMode.Unsubscribe:
			{
				new JsonSerializer().CreateCustomCollection().Add(new CustomJsonConverter());
				ReadyMode value = evtDto.Compute<EvtDto>().Evt.Value;
				if (evtDto.Command == DispatchMode.Subscribe)
				{
					ApplyTimeCreatedModel(new EventModel(value));
				}
				else
				{
					ApplyTimeCreatedModel(new EventModel2(value));
				}
				break;
			}
			case DispatchMode.SendActivityJoinInvite:
				GetDiscordRpcLogger().RunAction("Got invite response ack.");
				break;
			case DispatchMode.CloseActivityJoinRequest:
				GetDiscordRpcLogger().RunAction("Got invite response reject ack.");
				break;
			}
		}
		else
		{
			GetDiscordRpcLogger().RunAction("Received a frame while we are disconnected. Ignoring. Cmd: {0}, Event: {1}", evtDto.Command, evtDto.Evt);
		}
	}

	private void ApplyEvtDto(EvtDto evtDto)
	{
		if (evtDto.Command == DispatchMode.Dispatch && evtDto.Evt.HasValue)
		{
			switch (evtDto.Evt.Value)
			{
			default:
				GetDiscordRpcLogger().RunAction3("Ignoring {0}", evtDto.Evt.Value);
				break;
			case ReadyMode.ActivityJoin:
			{
				SecretDto timeCreatedModel3 = evtDto.Compute<SecretDto>();
				ApplyTimeCreatedModel(timeCreatedModel3);
				break;
			}
			case ReadyMode.ActivitySpectate:
			{
				TypeModel3 timeCreatedModel2 = evtDto.Compute<TypeModel3>();
				ApplyTimeCreatedModel(timeCreatedModel2);
				break;
			}
			case ReadyMode.ActivityJoinRequest:
			{
				UserDto timeCreatedModel = evtDto.Compute<UserDto>();
				ApplyTimeCreatedModel(timeCreatedModel);
				break;
			}
			}
		}
	}

	private void RunAction()
	{
		if (State != DisconnectedMode.Connected)
		{
			return;
		}
		if (_isEnabled3)
		{
			GetDiscordRpcLogger().RunAction3("We have been told to write a queue but we have also been aborted.");
		}
		bool flag = true;
		ICloseCommand closeCommand = null;
		while (flag && _iDiscordRpcLoggerProvider.Validate())
		{
			lock (_syncRoot2)
			{
				if (!(flag = _queue.Count > 0))
				{
					break;
				}
				closeCommand = _queue.Peek();
			}
			if (_isEnabled4 || (!_isEnabled3 && _isEnabled2))
			{
				flag = false;
			}
			CmdDto cmdDto = closeCommand.ResolveCmdDto(CalculateValue());
			GetDiscordRpcLogger().RunAction("Attempting to send payload: {0}", cmdDto.Command);
			LengthRecord lengthRecord = default(LengthRecord);
			if (!(closeCommand is CloseCommand))
			{
				if (_isEnabled3)
				{
					GetDiscordRpcLogger().RunAction3("- skipping frame because of abort.");
					lock (_syncRoot2)
					{
						_queue.Dequeue();
					}
					continue;
				}
				lengthRecord.ApplyHandshakeMode(HandshakeMode.Frame, cmdDto);
				GetDiscordRpcLogger().RunAction("Sending payload: {0}", cmdDto.Command);
				if (_iDiscordRpcLoggerProvider.IsValidLengthRecord(lengthRecord))
				{
					GetDiscordRpcLogger().RunAction("Sent Successfully.");
					lock (_syncRoot2)
					{
						_queue.Dequeue();
					}
					continue;
				}
				GetDiscordRpcLogger().RunAction3("Something went wrong during writing!");
				break;
			}
			RunAction3();
			GetDiscordRpcLogger().RunAction("Handwave sent, ending queue processing.");
			lock (_syncRoot2)
			{
				_queue.Dequeue();
				break;
			}
		}
	}

	private void RunAction2()
	{
		GetDiscordRpcLogger().RunAction("Attempting to establish a handshake...");
		if (State != 0)
		{
			GetDiscordRpcLogger().RunAction4("State must be disconnected in order to start a handshake!");
			return;
		}
		GetDiscordRpcLogger().RunAction("Sending Handshake...");
		if (!_iDiscordRpcLoggerProvider.IsValidLengthRecord(new LengthRecord(HandshakeMode.Handshake, new ClientIdDto
		{
			Version = Count,
			ClientId = _text
		})))
		{
			GetDiscordRpcLogger().RunAction4("Failed to write a handshake.");
		}
		else
		{
			ApplyDisconnectedMode(DisconnectedMode.Connecting);
		}
	}

	private void RunAction3()
	{
		GetDiscordRpcLogger().RunAction2("Attempting to wave goodbye...");
		if (State == DisconnectedMode.Disconnected)
		{
			GetDiscordRpcLogger().RunAction4("State must NOT be disconnected in order to send a handwave!");
		}
		else if (!_iDiscordRpcLoggerProvider.IsValidLengthRecord(new LengthRecord(HandshakeMode.Close, new ClientIdDto
		{
			Version = Count,
			ClientId = _text
		})))
		{
			GetDiscordRpcLogger().RunAction4("failed to write a handwave.");
		}
	}

	public bool Validate2()
	{
		GetDiscordRpcLogger().RunAction2("Attempting a new connection");
		if (_thread != null)
		{
			GetDiscordRpcLogger().RunAction4("Cannot attempt a new connection as the previous connection thread is not null!");
			return false;
		}
		if (State != 0)
		{
			GetDiscordRpcLogger().RunAction3("Cannot attempt a new connection as the previous connection hasn't changed state yet.");
			return false;
		}
		if (_isEnabled3)
		{
			GetDiscordRpcLogger().RunAction4("Cannot attempt a new connection while aborting!");
			return false;
		}
		_thread = new Thread(CleanupResources);
		_thread.Name = "Discord IPC Thread";
		_thread.IsBackground = true;
		_thread.Start();
		return true;
	}

	private void ApplyDisconnectedMode(DisconnectedMode disconnectedMode)
	{
		GetDiscordRpcLogger().RunAction("Setting the connection state to {0}", StringExtensions4.FormatText2(disconnectedMode.ToString()).ToUpperInvariant());
		lock (_state)
		{
			_disconnectedMode = disconnectedMode;
		}
	}

	public void ResetState()
	{
		GetDiscordRpcLogger().RunAction("Initiated shutdown procedure");
		_isEnabled4 = true;
		lock (_syncRoot2)
		{
			_queue.Clear();
			if (_isEnabled)
			{
				_queue.Enqueue(new PidDto
				{
					Pid = _count,
					Activity = null
				});
			}
			_queue.Enqueue(new CloseCommand());
		}
		_autoResetEvent.Set();
	}

	public void RunAction4()
	{
		if (_thread == null)
		{
			GetDiscordRpcLogger().RunAction4("Cannot close as it is not available!");
			return;
		}
		if (_isEnabled3)
		{
			GetDiscordRpcLogger().RunAction4("Cannot abort as it has already been aborted");
			return;
		}
		if (GetFlag())
		{
			ResetState();
			return;
		}
		GetDiscordRpcLogger().RunAction("Updating Abort State...");
		_isEnabled3 = true;
		_autoResetEvent.Set();
	}

	public void Dispose()
	{
		SetFlag(enabled: false);
		RunAction4();
	}

	void IDisposable.Dispose()
	{

		this.Dispose();
	}
}
