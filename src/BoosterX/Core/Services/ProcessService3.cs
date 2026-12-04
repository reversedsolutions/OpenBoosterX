using System;
using System.Diagnostics;
using System.Threading;
using BoosterX.UI;

namespace BoosterX.Core;

public sealed class ProcessService3 : IDisposable
{
	private bool _flag;

	private string _text;

	private string _text2;

	private int _number;

	private int _number2;

	private bool _flag2;

	private IDiscordRpcLogger _discordRpcLogger;

	private bool _flag3;

	private bool _flag4;

	private int _number3;

	private StateModel6 _stateModel6;

	private ButtonsModel _buttonsModel;

	private EventKind _eventKind;

	private UsernameDto _usernameDto;

	private ApiEndpointDto _apiEndpointDto;

	private bool _flag5;

	private bool _flag6 = true;

	private object _state = new object();

	private ConfigDtoEventHandler _configDtoEventHandler;

	private ReasonModelEventHandler _reasonModelEventHandler;

	private CodeDtoEventHandler _codeDtoEventHandler;

	private PresenceModelEventHandler _presenceModelEventHandler;

	private EventModelEventHandler2 _eventModelEventHandler2;

	private EventModelEventHandler _eventModelEventHandler;

	private SecretDtoEventHandler _secretDtoEventHandler;

	private TypeModelEventHandler _typeModelEventHandler;

	private UserDtoEventHandler _userDtoEventHandler;

	private ConnectedPipeModelEventHandler __value;

	private FailedPipeModelEventHandler __value2;

	private TimeCreatedModelEventHandler __value3;

	public ProcessService3(string value)
		: this(value, -1, null, flag3: true, null)
	{
	}

	public ProcessService3(string value, int count = -1, IDiscordRpcLogger discordRpcLogger = null, bool flag3 = true, IIDiscordRpcLoggerProvider iDiscordRpcLoggerProvider = null)
	{
		if (string.IsNullOrEmpty(value))
		{
			throw new ArgumentNullException("applicationID");
		}
		SetText(value.Trim());
		SetNumber2(count);
		SetNumber(Process.GetCurrentProcess().Id);
		SetFlag(enabled: false);
		SetFlag2(flag3);
		SetFlag3(enabled: true);
		_discordRpcLogger = discordRpcLogger ?? new DiscordRpcLoggerKindManager2();
		StateModel6 stateModel = new StateModel6(GetText(), GetNumber(), GetNumber3(), iDiscordRpcLoggerProvider ?? new NamedPipeService(), (!flag3) ? 128u : 0u);
		stateModel.SetFlag(_flag6);
		stateModel.ApplyIDiscordRpcLogger(_discordRpcLogger);
		_stateModel6 = stateModel;
		_stateModel6.Subscribe(RunAction5);
	}

	public bool GetFlag()
	{
		return _flag;
	}

	private void SetFlag(bool enabled)
	{
		_flag = enabled;
	}

	public string GetText()
	{
		return _text;
	}

	private void SetText(string value)
	{
		_text = value;
	}

	public string GetText2()
	{
		return _text2;
	}

	private void SetTextString(string value)
	{
		_text2 = value;
	}

	public int GetNumber()
	{
		return _number;
	}

	private void SetNumber(int value)
	{
		_number = value;
	}

	public int GetNumber2()
	{
		return _number2;
	}

	private void SetNumberInt32(int value)
	{
		_number2 = value;
	}

	public bool GetFlag2()
	{
		return _flag2;
	}

	private void SetFlagBoolean(bool enabled)
	{
		_flag2 = enabled;
	}

	public IDiscordRpcLogger GetDiscordRpcLogger()
	{
		return _discordRpcLogger;
	}

	public void ApplyIDiscordRpcLogger(IDiscordRpcLogger discordRpcLogger)
	{
		_discordRpcLogger = discordRpcLogger;
		if (_stateModel6 != null)
		{
			_stateModel6.ApplyIDiscordRpcLogger(discordRpcLogger);
		}
	}

	public bool GetFlag3()
	{
		return _flag3;
	}

	private void SetFlag2(bool enabled)
	{
		_flag3 = enabled;
	}

	public bool GetFlag4()
	{
		return _flag4;
	}

	public void SetFlag3(bool enabled)
	{
		_flag4 = enabled;
	}

	public int GetNumber3()
	{
		return _number3;
	}

	private void SetNumber2(int value)
	{
		_number3 = value;
	}

	public ButtonsModel GetButtonsModel()
	{
		return _buttonsModel;
	}

	private void SetButtonsModel(ButtonsModel buttonsModel)
	{
		_buttonsModel = buttonsModel;
	}

	public EventKind GetEventKind()
	{
		return _eventKind;
	}

	private void SetEventKind(EventKind eventKind)
	{
		_eventKind = eventKind;
	}

	public UsernameDto GetUsernameDto()
	{
		return _usernameDto;
	}

	private void SetUsernameDto(UsernameDto usernameDto)
	{
		_usernameDto = usernameDto;
	}

	public ApiEndpointDto GetApiEndpointDto()
	{
		return _apiEndpointDto;
	}

	private void SetApiEndpointDto(ApiEndpointDto apiEndpointDto)
	{
		_apiEndpointDto = apiEndpointDto;
	}

	public bool GetFlag5()
	{
		return _flag5;
	}

	private void SetFlag4(bool enabled)
	{
		_flag5 = enabled;
	}

	public bool GetFlag6()
	{
		return _flag6;
	}

	public void RunAction(bool enabled)
	{
		_flag6 = enabled;
		if (_stateModel6 != null)
		{
			_stateModel6.SetFlag(enabled);
		}
	}

	public void Subscribe(ConfigDtoEventHandler configDtoEventHandler)
	{
		ConfigDtoEventHandler configDtoEventHandler2 = _configDtoEventHandler;
		ConfigDtoEventHandler configDtoEventHandler3;
		do
		{
			configDtoEventHandler3 = configDtoEventHandler2;
			ConfigDtoEventHandler value = (ConfigDtoEventHandler)Delegate.Combine(configDtoEventHandler3, configDtoEventHandler);
			configDtoEventHandler2 = Interlocked.CompareExchange(ref _configDtoEventHandler, value, configDtoEventHandler3);
		}
		while ((object)configDtoEventHandler2 != configDtoEventHandler3);
	}

	public void Unsubscribe(ConfigDtoEventHandler configDtoEventHandler)
	{
		ConfigDtoEventHandler configDtoEventHandler2 = _configDtoEventHandler;
		ConfigDtoEventHandler configDtoEventHandler3;
		do
		{
			configDtoEventHandler3 = configDtoEventHandler2;
			ConfigDtoEventHandler value = (ConfigDtoEventHandler)Delegate.Remove(configDtoEventHandler3, configDtoEventHandler);
			configDtoEventHandler2 = Interlocked.CompareExchange(ref _configDtoEventHandler, value, configDtoEventHandler3);
		}
		while ((object)configDtoEventHandler2 != configDtoEventHandler3);
	}

	public void SubscribeReasonModelEventHandler(ReasonModelEventHandler reasonModelEventHandler)
	{
		ReasonModelEventHandler reasonModelEventHandler2 = _reasonModelEventHandler;
		ReasonModelEventHandler reasonModelEventHandler3;
		do
		{
			reasonModelEventHandler3 = reasonModelEventHandler2;
			ReasonModelEventHandler value = (ReasonModelEventHandler)Delegate.Combine(reasonModelEventHandler3, reasonModelEventHandler);
			reasonModelEventHandler2 = Interlocked.CompareExchange(ref _reasonModelEventHandler, value, reasonModelEventHandler3);
		}
		while ((object)reasonModelEventHandler2 != reasonModelEventHandler3);
	}

	public void UnsubscribeReasonModelEventHandler(ReasonModelEventHandler reasonModelEventHandler)
	{
		ReasonModelEventHandler reasonModelEventHandler2 = _reasonModelEventHandler;
		ReasonModelEventHandler reasonModelEventHandler3;
		do
		{
			reasonModelEventHandler3 = reasonModelEventHandler2;
			ReasonModelEventHandler value = (ReasonModelEventHandler)Delegate.Remove(reasonModelEventHandler3, reasonModelEventHandler);
			reasonModelEventHandler2 = Interlocked.CompareExchange(ref _reasonModelEventHandler, value, reasonModelEventHandler3);
		}
		while ((object)reasonModelEventHandler2 != reasonModelEventHandler3);
	}

	public void SubscribeCodeDtoEventHandler(CodeDtoEventHandler codeDtoEventHandler)
	{
		CodeDtoEventHandler codeDtoEventHandler2 = _codeDtoEventHandler;
		CodeDtoEventHandler codeDtoEventHandler3;
		do
		{
			codeDtoEventHandler3 = codeDtoEventHandler2;
			CodeDtoEventHandler value = (CodeDtoEventHandler)Delegate.Combine(codeDtoEventHandler3, codeDtoEventHandler);
			codeDtoEventHandler2 = Interlocked.CompareExchange(ref _codeDtoEventHandler, value, codeDtoEventHandler3);
		}
		while ((object)codeDtoEventHandler2 != codeDtoEventHandler3);
	}

	public void UnsubscribeCodeDtoEventHandler(CodeDtoEventHandler codeDtoEventHandler)
	{
		CodeDtoEventHandler codeDtoEventHandler2 = _codeDtoEventHandler;
		CodeDtoEventHandler codeDtoEventHandler3;
		do
		{
			codeDtoEventHandler3 = codeDtoEventHandler2;
			CodeDtoEventHandler value = (CodeDtoEventHandler)Delegate.Remove(codeDtoEventHandler3, codeDtoEventHandler);
			codeDtoEventHandler2 = Interlocked.CompareExchange(ref _codeDtoEventHandler, value, codeDtoEventHandler3);
		}
		while ((object)codeDtoEventHandler2 != codeDtoEventHandler3);
	}

	public void SubscribePresenceModelEventHandler(PresenceModelEventHandler presenceModelEventHandler)
	{
		PresenceModelEventHandler presenceModelEventHandler2 = _presenceModelEventHandler;
		PresenceModelEventHandler presenceModelEventHandler3;
		do
		{
			presenceModelEventHandler3 = presenceModelEventHandler2;
			PresenceModelEventHandler value = (PresenceModelEventHandler)Delegate.Combine(presenceModelEventHandler3, presenceModelEventHandler);
			presenceModelEventHandler2 = Interlocked.CompareExchange(ref _presenceModelEventHandler, value, presenceModelEventHandler3);
		}
		while ((object)presenceModelEventHandler2 != presenceModelEventHandler3);
	}

	public void UnsubscribePresenceModelEventHandler(PresenceModelEventHandler presenceModelEventHandler)
	{
		PresenceModelEventHandler presenceModelEventHandler2 = _presenceModelEventHandler;
		PresenceModelEventHandler presenceModelEventHandler3;
		do
		{
			presenceModelEventHandler3 = presenceModelEventHandler2;
			PresenceModelEventHandler value = (PresenceModelEventHandler)Delegate.Remove(presenceModelEventHandler3, presenceModelEventHandler);
			presenceModelEventHandler2 = Interlocked.CompareExchange(ref _presenceModelEventHandler, value, presenceModelEventHandler3);
		}
		while ((object)presenceModelEventHandler2 != presenceModelEventHandler3);
	}

	public void SubscribeEventModelEventHandler2(EventModelEventHandler2 eventModelEventHandler2)
	{
		EventModelEventHandler2 eventModelEventHandler3 = _eventModelEventHandler2;
		EventModelEventHandler2 eventModelEventHandler4;
		do
		{
			eventModelEventHandler4 = eventModelEventHandler3;
			EventModelEventHandler2 value = (EventModelEventHandler2)Delegate.Combine(eventModelEventHandler4, eventModelEventHandler2);
			eventModelEventHandler3 = Interlocked.CompareExchange(ref _eventModelEventHandler2, value, eventModelEventHandler4);
		}
		while ((object)eventModelEventHandler3 != eventModelEventHandler4);
	}

	public void UnsubscribeEventModelEventHandler2(EventModelEventHandler2 eventModelEventHandler2)
	{
		EventModelEventHandler2 eventModelEventHandler3 = _eventModelEventHandler2;
		EventModelEventHandler2 eventModelEventHandler4;
		do
		{
			eventModelEventHandler4 = eventModelEventHandler3;
			EventModelEventHandler2 value = (EventModelEventHandler2)Delegate.Remove(eventModelEventHandler4, eventModelEventHandler2);
			eventModelEventHandler3 = Interlocked.CompareExchange(ref _eventModelEventHandler2, value, eventModelEventHandler4);
		}
		while ((object)eventModelEventHandler3 != eventModelEventHandler4);
	}

	public void SubscribeEventModelEventHandler(EventModelEventHandler eventModelEventHandler)
	{
		EventModelEventHandler eventModelEventHandler2 = _eventModelEventHandler;
		EventModelEventHandler eventModelEventHandler3;
		do
		{
			eventModelEventHandler3 = eventModelEventHandler2;
			EventModelEventHandler value = (EventModelEventHandler)Delegate.Combine(eventModelEventHandler3, eventModelEventHandler);
			eventModelEventHandler2 = Interlocked.CompareExchange(ref _eventModelEventHandler, value, eventModelEventHandler3);
		}
		while ((object)eventModelEventHandler2 != eventModelEventHandler3);
	}

	public void UnsubscribeEventModelEventHandler(EventModelEventHandler eventModelEventHandler)
	{
		EventModelEventHandler eventModelEventHandler2 = _eventModelEventHandler;
		EventModelEventHandler eventModelEventHandler3;
		do
		{
			eventModelEventHandler3 = eventModelEventHandler2;
			EventModelEventHandler value = (EventModelEventHandler)Delegate.Remove(eventModelEventHandler3, eventModelEventHandler);
			eventModelEventHandler2 = Interlocked.CompareExchange(ref _eventModelEventHandler, value, eventModelEventHandler3);
		}
		while ((object)eventModelEventHandler2 != eventModelEventHandler3);
	}

	public void SubscribeSecretDtoEventHandler(SecretDtoEventHandler secretDtoEventHandler)
	{
		SecretDtoEventHandler secretDtoEventHandler2 = _secretDtoEventHandler;
		SecretDtoEventHandler secretDtoEventHandler3;
		do
		{
			secretDtoEventHandler3 = secretDtoEventHandler2;
			SecretDtoEventHandler value = (SecretDtoEventHandler)Delegate.Combine(secretDtoEventHandler3, secretDtoEventHandler);
			secretDtoEventHandler2 = Interlocked.CompareExchange(ref _secretDtoEventHandler, value, secretDtoEventHandler3);
		}
		while ((object)secretDtoEventHandler2 != secretDtoEventHandler3);
	}

	public void UnsubscribeSecretDtoEventHandler(SecretDtoEventHandler secretDtoEventHandler)
	{
		SecretDtoEventHandler secretDtoEventHandler2 = _secretDtoEventHandler;
		SecretDtoEventHandler secretDtoEventHandler3;
		do
		{
			secretDtoEventHandler3 = secretDtoEventHandler2;
			SecretDtoEventHandler value = (SecretDtoEventHandler)Delegate.Remove(secretDtoEventHandler3, secretDtoEventHandler);
			secretDtoEventHandler2 = Interlocked.CompareExchange(ref _secretDtoEventHandler, value, secretDtoEventHandler3);
		}
		while ((object)secretDtoEventHandler2 != secretDtoEventHandler3);
	}

	public void SubscribeTypeModelEventHandler(TypeModelEventHandler typeModelEventHandler)
	{
		TypeModelEventHandler typeModelEventHandler2 = _typeModelEventHandler;
		TypeModelEventHandler typeModelEventHandler3;
		do
		{
			typeModelEventHandler3 = typeModelEventHandler2;
			TypeModelEventHandler value = (TypeModelEventHandler)Delegate.Combine(typeModelEventHandler3, typeModelEventHandler);
			typeModelEventHandler2 = Interlocked.CompareExchange(ref _typeModelEventHandler, value, typeModelEventHandler3);
		}
		while ((object)typeModelEventHandler2 != typeModelEventHandler3);
	}

	public void UnsubscribeTypeModelEventHandler(TypeModelEventHandler typeModelEventHandler)
	{
		TypeModelEventHandler typeModelEventHandler2 = _typeModelEventHandler;
		TypeModelEventHandler typeModelEventHandler3;
		do
		{
			typeModelEventHandler3 = typeModelEventHandler2;
			TypeModelEventHandler value = (TypeModelEventHandler)Delegate.Remove(typeModelEventHandler3, typeModelEventHandler);
			typeModelEventHandler2 = Interlocked.CompareExchange(ref _typeModelEventHandler, value, typeModelEventHandler3);
		}
		while ((object)typeModelEventHandler2 != typeModelEventHandler3);
	}

	public void SubscribeUserDtoEventHandler(UserDtoEventHandler userDtoEventHandler)
	{
		UserDtoEventHandler userDtoEventHandler2 = _userDtoEventHandler;
		UserDtoEventHandler userDtoEventHandler3;
		do
		{
			userDtoEventHandler3 = userDtoEventHandler2;
			UserDtoEventHandler value = (UserDtoEventHandler)Delegate.Combine(userDtoEventHandler3, userDtoEventHandler);
			userDtoEventHandler2 = Interlocked.CompareExchange(ref _userDtoEventHandler, value, userDtoEventHandler3);
		}
		while ((object)userDtoEventHandler2 != userDtoEventHandler3);
	}

	public void UnsubscribeUserDtoEventHandler(UserDtoEventHandler userDtoEventHandler)
	{
		UserDtoEventHandler userDtoEventHandler2 = _userDtoEventHandler;
		UserDtoEventHandler userDtoEventHandler3;
		do
		{
			userDtoEventHandler3 = userDtoEventHandler2;
			UserDtoEventHandler value = (UserDtoEventHandler)Delegate.Remove(userDtoEventHandler3, userDtoEventHandler);
			userDtoEventHandler2 = Interlocked.CompareExchange(ref _userDtoEventHandler, value, userDtoEventHandler3);
		}
		while ((object)userDtoEventHandler2 != userDtoEventHandler3);
	}

	public void SubscribeConnectedPipeModelEventHandler(ConnectedPipeModelEventHandler input)
	{
		ConnectedPipeModelEventHandler connectedPipeModelEventHandler = __value;
		ConnectedPipeModelEventHandler connectedPipeModelEventHandler2;
		do
		{
			connectedPipeModelEventHandler2 = connectedPipeModelEventHandler;
			ConnectedPipeModelEventHandler value = (ConnectedPipeModelEventHandler)Delegate.Combine(connectedPipeModelEventHandler2, input);
			connectedPipeModelEventHandler = Interlocked.CompareExchange(ref __value, value, connectedPipeModelEventHandler2);
		}
		while ((object)connectedPipeModelEventHandler != connectedPipeModelEventHandler2);
	}

	public void UnsubscribeConnectedPipeModelEventHandler(ConnectedPipeModelEventHandler input)
	{
		ConnectedPipeModelEventHandler connectedPipeModelEventHandler = __value;
		ConnectedPipeModelEventHandler connectedPipeModelEventHandler2;
		do
		{
			connectedPipeModelEventHandler2 = connectedPipeModelEventHandler;
			ConnectedPipeModelEventHandler value = (ConnectedPipeModelEventHandler)Delegate.Remove(connectedPipeModelEventHandler2, input);
			connectedPipeModelEventHandler = Interlocked.CompareExchange(ref __value, value, connectedPipeModelEventHandler2);
		}
		while ((object)connectedPipeModelEventHandler != connectedPipeModelEventHandler2);
	}

	public void SubscribeFailedPipeModelEventHandler(FailedPipeModelEventHandler input)
	{
		FailedPipeModelEventHandler failedPipeModelEventHandler = __value2;
		FailedPipeModelEventHandler failedPipeModelEventHandler2;
		do
		{
			failedPipeModelEventHandler2 = failedPipeModelEventHandler;
			FailedPipeModelEventHandler value = (FailedPipeModelEventHandler)Delegate.Combine(failedPipeModelEventHandler2, input);
			failedPipeModelEventHandler = Interlocked.CompareExchange(ref __value2, value, failedPipeModelEventHandler2);
		}
		while ((object)failedPipeModelEventHandler != failedPipeModelEventHandler2);
	}

	public void UnsubscribeFailedPipeModelEventHandler(FailedPipeModelEventHandler input)
	{
		FailedPipeModelEventHandler failedPipeModelEventHandler = __value2;
		FailedPipeModelEventHandler failedPipeModelEventHandler2;
		do
		{
			failedPipeModelEventHandler2 = failedPipeModelEventHandler;
			FailedPipeModelEventHandler value = (FailedPipeModelEventHandler)Delegate.Remove(failedPipeModelEventHandler2, input);
			failedPipeModelEventHandler = Interlocked.CompareExchange(ref __value2, value, failedPipeModelEventHandler2);
		}
		while ((object)failedPipeModelEventHandler != failedPipeModelEventHandler2);
	}

	public void SubscribeTimeCreatedModelEventHandler(TimeCreatedModelEventHandler input)
	{
		TimeCreatedModelEventHandler timeCreatedModelEventHandler = __value3;
		TimeCreatedModelEventHandler timeCreatedModelEventHandler2;
		do
		{
			timeCreatedModelEventHandler2 = timeCreatedModelEventHandler;
			TimeCreatedModelEventHandler value = (TimeCreatedModelEventHandler)Delegate.Combine(timeCreatedModelEventHandler2, input);
			timeCreatedModelEventHandler = Interlocked.CompareExchange(ref __value3, value, timeCreatedModelEventHandler2);
		}
		while ((object)timeCreatedModelEventHandler != timeCreatedModelEventHandler2);
	}

	public void UnsubscribeTimeCreatedModelEventHandler(TimeCreatedModelEventHandler input)
	{
		TimeCreatedModelEventHandler timeCreatedModelEventHandler = __value3;
		TimeCreatedModelEventHandler timeCreatedModelEventHandler2;
		do
		{
			timeCreatedModelEventHandler2 = timeCreatedModelEventHandler;
			TimeCreatedModelEventHandler value = (TimeCreatedModelEventHandler)Delegate.Remove(timeCreatedModelEventHandler2, input);
			timeCreatedModelEventHandler = Interlocked.CompareExchange(ref __value3, value, timeCreatedModelEventHandler2);
		}
		while ((object)timeCreatedModelEventHandler != timeCreatedModelEventHandler2);
	}

	public TimeCreatedModel[] GetTimeCreatedModel()
	{
		if (GetFlag3())
		{
			GetDiscordRpcLogger().RunAction4("Cannot Invoke client when AutomaticallyInvokeEvents has been set.");
			return new TimeCreatedModel[0];
		}
		TimeCreatedModel[] timeCreatedModel = _stateModel6.GetTimeCreatedModel2();
		foreach (TimeCreatedModel timeCreatedModel2 in timeCreatedModel)
		{
			ApplyTimeCreatedModel(timeCreatedModel2);
		}
		return timeCreatedModel;
	}

	private void ApplyTimeCreatedModel(TimeCreatedModel timeCreatedModel)
	{
		if (timeCreatedModel == null)
		{
			return;
		}
		switch (timeCreatedModel.Type)
		{
		default:
			GetDiscordRpcLogger().RunAction4("Message was queued with no appropriate handle! {0}", timeCreatedModel.Type);
			break;
		case BoosterX.UI.ReadyMode.Ready:
			if (timeCreatedModel is ConfigDto configDto)
			{
				lock (_state)
				{
					SetApiEndpointDto(configDto.Config);
					SetUsernameDto(configDto.User);
				}
				RunAction3();
			}
			if (_configDtoEventHandler != null)
			{
				_configDtoEventHandler(this, timeCreatedModel as ConfigDto);
			}
			break;
		case BoosterX.UI.ReadyMode.Close:
			if (_reasonModelEventHandler != null)
			{
				_reasonModelEventHandler(this, timeCreatedModel as ReasonModel4);
			}
			break;
		case BoosterX.UI.ReadyMode.Error:
			if (_codeDtoEventHandler != null)
			{
				_codeDtoEventHandler(this, timeCreatedModel as CodeDto2);
			}
			break;
		case BoosterX.UI.ReadyMode.PresenceUpdate:
			lock (_state)
			{
				if (timeCreatedModel is PresenceModel presenceModel)
				{
					if (presenceModel.Presence == null)
					{
						SetButtonsModel(null);
					}
					else if (GetButtonsModel() == null)
					{
						SetButtonsModel(new ButtonsModel().ResolveButtonsModelDetailsModel(presenceModel.Presence));
					}
					else
					{
						GetButtonsModel().ResolveButtonsModelDetailsModel(presenceModel.Presence);
					}
					presenceModel.Presence = GetButtonsModel();
				}
			}
			if (_presenceModelEventHandler != null)
			{
				_presenceModelEventHandler(this, timeCreatedModel as PresenceModel);
			}
			break;
		case BoosterX.UI.ReadyMode.Subscribe:
			lock (_state)
			{
				EventModel eventModel2 = timeCreatedModel as EventModel;
				SetEventKind(GetEventKind() | eventModel2.Event);
			}
			if (_eventModelEventHandler2 != null)
			{
				_eventModelEventHandler2(this, timeCreatedModel as EventModel);
			}
			break;
		case BoosterX.UI.ReadyMode.Unsubscribe:
			lock (_state)
			{
				EventModel2 eventModel = timeCreatedModel as EventModel2;
				SetEventKind(GetEventKind() & ~eventModel.Event);
			}
			if (_eventModelEventHandler != null)
			{
				_eventModelEventHandler(this, timeCreatedModel as EventModel2);
			}
			break;
		case BoosterX.UI.ReadyMode.Join:
			if (_secretDtoEventHandler != null)
			{
				_secretDtoEventHandler(this, timeCreatedModel as SecretDto);
			}
			break;
		case BoosterX.UI.ReadyMode.Spectate:
			if (_typeModelEventHandler != null)
			{
				_typeModelEventHandler(this, timeCreatedModel as TypeModel3);
			}
			break;
		case BoosterX.UI.ReadyMode.JoinRequest:
			if (GetApiEndpointDto() != null && timeCreatedModel is UserDto userDto)
			{
				userDto.User.SetCdnEndpoint(GetApiEndpointDto());
			}
			if (_userDtoEventHandler != null)
			{
				_userDtoEventHandler(this, timeCreatedModel as UserDto);
			}
			break;
		case BoosterX.UI.ReadyMode.ConnectionEstablished:
			if (__value != null)
			{
				__value(this, timeCreatedModel as ConnectedPipeModel);
			}
			break;
		case BoosterX.UI.ReadyMode.ConnectionFailed:
			if (__value2 != null)
			{
				__value2(this, timeCreatedModel as FailedPipeModel);
			}
			break;
		}
	}

	public void ApplyUserDto(UserDto userDto, bool flag)
	{
		ApplyUInt64(userDto.User.ID, flag);
	}

	public void ApplyUsernameDto(UsernameDto usernameDto, bool flag)
	{
		ApplyUInt64(usernameDto.ID, flag);
	}

	public void ApplyUInt64(ulong value, bool flag)
	{
		if (GetFlag2())
		{
			throw new ObjectDisposedException("Discord IPC Client");
		}
		if (_stateModel6 == null)
		{
			throw new ObjectDisposedException("Connection", "Cannot initialize as the connection has been deinitialized");
		}
		if (!GetFlag5())
		{
			throw new BoosterXException9();
		}
		_stateModel6.ApplyICloseCommand(new UserIdDto
		{
			IsEnabled = flag,
			UserId = value.ToString()
		});
	}

	public void ApplyButtonsModel(ButtonsModel buttonsModel)
	{
		if (GetFlag2())
		{
			throw new ObjectDisposedException("Discord IPC Client");
		}
		if (_stateModel6 == null)
		{
			throw new ObjectDisposedException("Connection", "Cannot initialize as the connection has been deinitialized");
		}
		if (!GetFlag5())
		{
			GetDiscordRpcLogger().RunAction3("The client is not yet initialized, storing the presence as a state instead.");
		}
		if (buttonsModel == null)
		{
			if (!GetFlag4() || GetButtonsModel() != null)
			{
				_stateModel6.ApplyICloseCommand(new PidDto
				{
					Pid = GetNumber(),
					Activity = null
				});
			}
		}
		else
		{
			if (buttonsModel.Validate4() && !GetFlag())
			{
				throw new BoosterXException14("Cannot send a presence with secrets as this object has not registered a URI scheme. Please enable the uri scheme registration in the DiscordRpcClient constructor.");
			}
			if (buttonsModel.Validate3() && buttonsModel.Party.Count2 < buttonsModel.Party.Count)
			{
				throw new BoosterXException14("Presence maximum party size cannot be smaller than the current size.");
			}
			if (buttonsModel.Validate4() && !buttonsModel.Validate3())
			{
				GetDiscordRpcLogger().RunAction3("The presence has set the secrets but no buttons will show as there is no party available.");
			}
			if (!GetFlag4() || !buttonsModel.IsValidButtonsModel(GetButtonsModel()))
			{
				_stateModel6.ApplyICloseCommand(new PidDto
				{
					Pid = GetNumber(),
					Activity = buttonsModel.GetButtonsModel()
				});
			}
		}
		lock (_state)
		{
			SetButtonsModel(buttonsModel?.GetButtonsModel());
		}
	}

	public ButtonsModel ResolveButtonsModel(Action<ButtonsModel> callback)
	{
		if (!GetFlag5())
		{
			throw new BoosterXException9();
		}
		ButtonsModel buttonsModel;
		lock (_state)
		{
			buttonsModel = ((GetButtonsModel() == null) ? new ButtonsModel() : GetButtonsModel().GetButtonsModel());
		}
		callback(buttonsModel);
		ApplyButtonsModel(buttonsModel);
		return buttonsModel;
	}

	public ButtonsModel CreateButtonsModel(ButtonsOption buttonsOption)
	{
		return ResolveButtonsModel(delegate(ButtonsModel buttonsModel10)
		{
			buttonsModel10.Type = buttonsOption;
		});
	}

	public ButtonsModel CreateButtonsModelButtonsOption2(ButtonsOption2 buttonsOption2)
	{
		return ResolveButtonsModel(delegate(ButtonsModel buttonsModel23)
		{
			buttonsModel23.StatusDisplayType = buttonsOption2;
		});
	}

	public ButtonsModel CreateButtonsModelLabelDto2(LabelDto2[] labelDto2Array)
	{
		return ResolveButtonsModel(delegate(ButtonsModel buttonsModel16)
		{
			buttonsModel16.Buttons = labelDto2Array;
		});
	}

	public ButtonsModel CreateButtonsModel2(LabelDto2 labelDto2, int count)
	{
		return ResolveButtonsModel(delegate(ButtonsModel buttonsModel25)
		{
			buttonsModel25.Buttons[count] = labelDto2;
		});
	}

	public ButtonsModel CreateButtonsModelString(string value)
	{
		return ResolveButtonsModel(delegate(ButtonsModel buttonsModel21)
		{
			buttonsModel21.Details = value;
		});
	}

	public ButtonsModel CreateButtonsModel3(string value)
	{
		return ResolveButtonsModel(delegate(ButtonsModel buttonsModel33)
		{
			buttonsModel33.State = value;
		});
	}

	public ButtonsModel CreateButtonsModel4(string value)
	{
		return ResolveButtonsModel(delegate(ButtonsModel buttonsModel29)
		{
			buttonsModel29.Name = value;
		});
	}

	public ButtonsModel CreateButtonsModelPrivacyModel(PrivacyModel privacyModel)
	{
		return ResolveButtonsModel(delegate(ButtonsModel buttonsModel2)
		{
			buttonsModel2.Party = privacyModel;
		});
	}

	public ButtonsModel CreateButtonsModelInt32(int value)
	{
		return ResolveButtonsModel(delegate(ButtonsModel buttonsModel27)
		{
			if (buttonsModel27.Party == null)
			{
				throw new BoosterXException14("Cannot set the size of the party if the party does not exist");
			}
			buttonsModel27.Party.Count = value;
		});
	}

	public ButtonsModel CreateButtonsModel5(int value, int count)
	{
		return ResolveButtonsModel(delegate(ButtonsModel buttonsModel6)
		{
			if (buttonsModel6.Party == null)
			{
				throw new BoosterXException14("Cannot set the size of the party if the party does not exist");
			}
			buttonsModel6.Party.Count = value;
			buttonsModel6.Party.Count2 = count;
		});
	}

	public ButtonsModel CreateButtonsModel6(string value, string text)
	{
		return ResolveButtonsModel(delegate(ButtonsModel buttonsModel8)
		{
			if (buttonsModel8.Assets == null)
			{
				buttonsModel8.Assets = new BoosterX.UI.CoreController();
			}
			buttonsModel8.Assets.LargeImage = value ?? buttonsModel8.Assets.LargeImage;
			buttonsModel8.Assets.LargeText = text ?? buttonsModel8.Assets.LargeText;
		});
	}

	public ButtonsModel CreateButtonsModel7(string value, string text)
	{
		return ResolveButtonsModel(delegate(ButtonsModel buttonsModel12)
		{
			if (buttonsModel12.Assets == null)
			{
				buttonsModel12.Assets = new BoosterX.UI.CoreController();
			}
			buttonsModel12.Assets.SmallImage = value ?? buttonsModel12.Assets.SmallImage;
			buttonsModel12.Assets.SmallText = text ?? buttonsModel12.Assets.SmallText;
		});
	}

	public ButtonsModel CreateButtonsModelEncodingHandler(EncodingHandler encodingHandler)
	{
		return ResolveButtonsModel(delegate(ButtonsModel buttonsModel31)
		{
			buttonsModel31.Secrets = encodingHandler;
		});
	}

	public ButtonsModel GetButtonsModel2()
	{
		return CreateButtonsModelDateTime(DateTime.UtcNow);
	}

	public ButtonsModel CreateButtonsModelDateTime(DateTime timestamp)
	{
		return ResolveButtonsModel(delegate(ButtonsModel buttonsModel4)
		{
			if (buttonsModel4.Timestamps == null)
			{
				buttonsModel4.Timestamps = new BoosterX.UI.StartModel();
			}
			buttonsModel4.Timestamps.Start = timestamp;
		});
	}

	public ButtonsModel GetButtonsModel3()
	{
		return CreateButtonsModel8(DateTime.UtcNow);
	}

	public ButtonsModel CreateButtonsModel8(DateTime timestamp)
	{
		return ResolveButtonsModel(delegate(ButtonsModel buttonsModel14)
		{
			if (buttonsModel14.Timestamps == null)
			{
				buttonsModel14.Timestamps = new BoosterX.UI.StartModel();
			}
			buttonsModel14.Timestamps.DateTime = timestamp;
		});
	}

	public ButtonsModel CreateButtonsModel9()
	{
		return ResolveButtonsModel(delegate(ButtonsModel buttonsModel19)
		{
			buttonsModel19.Timestamps = null;
		});
	}

	public void RunAction2()
	{
		if (GetFlag2())
		{
			throw new ObjectDisposedException("Discord IPC Client");
		}
		if (!GetFlag5())
		{
			throw new BoosterXException9();
		}
		if (_stateModel6 == null)
		{
			throw new ObjectDisposedException("Connection", "Cannot initialize as the connection has been deinitialized");
		}
		ApplyButtonsModel(null);
	}

	public bool Validate(string value, string text)
	{
		ExecutablePathRecord executablePathRecord = default(ExecutablePathRecord);
		executablePathRecord.SetText(GetText());
		executablePathRecord.SetTextString(value);
		executablePathRecord.ExecutablePath = text ?? Process.GetCurrentProcess().MainModule.FileName;
		ExecutablePathRecord executablePathRecord2 = executablePathRecord;
		bool result;
		SetFlag(result = ExecutablePathRecordHelper.IsValidExecutablePathRecord(executablePathRecord2, _discordRpcLogger));
		return result;
	}

	public void ApplyEventKind(EventKind eventKind)
	{
		ApplyEventKind3(GetEventKind() | eventKind);
	}

	public void ApplyEventKind2(EventKind eventKind)
	{
		ApplyEventKind3(GetEventKind() & ~eventKind);
	}

	public void ApplyEventKind3(EventKind eventKind)
	{
		if (GetFlag5())
		{
			ApplyEventKind4(GetEventKind() & ~eventKind, flag: true);
			ApplyEventKind4(~GetEventKind() & eventKind, flag: false);
		}
		else
		{
			GetDiscordRpcLogger().RunAction3("Client has not yet initialized, but events are being subscribed too. Storing them as state instead.");
		}
		lock (_state)
		{
			SetEventKind(eventKind);
		}
	}

	private void ApplyEventKind4(EventKind eventKind, bool flag)
	{
		if (eventKind != 0)
		{
			if (GetFlag2())
			{
				throw new ObjectDisposedException("Discord IPC Client");
			}
			if (!GetFlag5())
			{
				throw new BoosterXException9();
			}
			if (_stateModel6 == null)
			{
				throw new ObjectDisposedException("Connection", "Cannot initialize as the connection has been deinitialized");
			}
			if (!GetFlag())
			{
				throw new BoosterXException13("Cannot subscribe/unsubscribe to an event as this application has not registered a URI Scheme. Call RegisterUriScheme().");
			}
			if ((eventKind & (EventKind)1) == (EventKind)1)
			{
				StateModel6 stateModel = _stateModel6;
				ReadyModeEntry readyModeEntry = new ReadyModeEntry();
				readyModeEntry.SetReadyMode(ReadyMode.ActivitySpectate);
				readyModeEntry.SetFlag(flag);
				stateModel.ApplyICloseCommand(readyModeEntry);
			}
			if ((eventKind & (EventKind)2) == (EventKind)2)
			{
				StateModel6 stateModel2 = _stateModel6;
				ReadyModeEntry readyModeEntry2 = new ReadyModeEntry();
				readyModeEntry2.SetReadyMode(ReadyMode.ActivityJoin);
				readyModeEntry2.SetFlag(flag);
				stateModel2.ApplyICloseCommand(readyModeEntry2);
			}
			if ((eventKind & (EventKind)4) == (EventKind)4)
			{
				StateModel6 stateModel3 = _stateModel6;
				ReadyModeEntry readyModeEntry3 = new ReadyModeEntry();
				readyModeEntry3.SetReadyMode(ReadyMode.ActivityJoinRequest);
				readyModeEntry3.SetFlag(flag);
				stateModel3.ApplyICloseCommand(readyModeEntry3);
			}
		}
	}

	public void RunAction3()
	{
		if (!GetFlag5())
		{
			throw new BoosterXException9();
		}
		ApplyButtonsModel(GetButtonsModel());
		if (GetFlag())
		{
			ApplyEventKind4(GetEventKind(), flag: false);
		}
	}

	public bool Validate2()
	{
		if (GetFlag2())
		{
			throw new ObjectDisposedException("Discord IPC Client");
		}
		if (GetFlag5())
		{
			throw new BoosterXException9("Cannot initialize a client that is already initialized");
		}
		if (_stateModel6 == null)
		{
			throw new ObjectDisposedException("Connection", "Cannot initialize as the connection has been deinitialized");
		}
		bool result;
		SetFlag4(result = _stateModel6.Validate2());
		return result;
	}

	public void RunAction4()
	{
		if (!GetFlag5())
		{
			throw new BoosterXException9("Cannot deinitialize a client that has not been initalized.");
		}
		_stateModel6.RunAction4();
		SetFlag4(enabled: false);
	}

	public void Dispose()
	{
		if (!GetFlag2())
		{
			if (GetFlag5())
			{
				RunAction4();
			}
			SetFlagBoolean(enabled: true);
		}
	}

	void IDisposable.Dispose()
	{

		this.Dispose();
	}

	private void RunAction5(object value, TimeCreatedModel timeCreatedModel)
	{
		if (__value3 != null)
		{
			__value3(this, timeCreatedModel);
		}
		if (GetFlag3())
		{
			ApplyTimeCreatedModel(timeCreatedModel);
		}
	}
}
