using System.IO;
using System.Runtime.CompilerServices;

namespace BoosterX.Core;

public sealed class DiscordRpcLoggerKindManager : IDiscordRpcLogger
{
	private DiscordRpcLoggerKind _discordRpcLoggerKind;

	private string _text;

	private object _state;

	public DiscordRpcLoggerKindManager(string value)
		: this(value, (DiscordRpcLoggerKind)2)
	{
	}

	public DiscordRpcLoggerKindManager(string value, DiscordRpcLoggerKind discordRpcLoggerKind)
	{
		SetDiscordRpcLoggerKind(discordRpcLoggerKind);
		SetText(value);
		_state = new object();
	}

	[SpecialName]
	[CompilerGenerated]
	public DiscordRpcLoggerKind GetDiscordRpcLoggerKind()
	{
		return _discordRpcLoggerKind;
	}

	DiscordRpcLoggerKind IDiscordRpcLogger.GetDiscordRpcLoggerKind()
	{

		return this.GetDiscordRpcLoggerKind();
	}

	[SpecialName]
	[CompilerGenerated]
	public void SetDiscordRpcLoggerKind(DiscordRpcLoggerKind discordRpcLoggerKind)
	{
		_discordRpcLoggerKind = discordRpcLoggerKind;
	}

	void IDiscordRpcLogger.SetDiscordRpcLoggerKind(DiscordRpcLoggerKind discordRpcLoggerKind)
	{

		this.SetDiscordRpcLoggerKind(discordRpcLoggerKind);
	}

	public string GetText()
	{
		return _text;
	}

	public void SetText(string value)
	{
		_text = value;
	}

	public void RunAction(string value, params object[] args)
	{
		if (GetDiscordRpcLoggerKind() > (DiscordRpcLoggerKind)1)
		{
			return;
		}
		lock (_state)
		{
			File.AppendAllText(GetText(), "\r\nTRCE: " + ((args.Length != 0) ? string.Format(value, args) : value));
		}
	}

	void IDiscordRpcLogger.RunAction(string value, params object[] args)
	{

		this.RunAction(value, args);
	}

	public void RunAction2(string value, params object[] args)
	{
		if (GetDiscordRpcLoggerKind() > (DiscordRpcLoggerKind)2)
		{
			return;
		}
		lock (_state)
		{
			File.AppendAllText(GetText(), "\r\nINFO: " + ((args.Length != 0) ? string.Format(value, args) : value));
		}
	}

	void IDiscordRpcLogger.RunAction2(string value, params object[] args)
	{

		this.RunAction2(value, args);
	}

	public void RunAction3(string value, params object[] args)
	{
		if (GetDiscordRpcLoggerKind() > (DiscordRpcLoggerKind)3)
		{
			return;
		}
		lock (_state)
		{
			File.AppendAllText(GetText(), "\r\nWARN: " + ((args.Length != 0) ? string.Format(value, args) : value));
		}
	}

	void IDiscordRpcLogger.RunAction3(string value, params object[] args)
	{

		this.RunAction3(value, args);
	}

	public void RunAction4(string value, params object[] args)
	{
		if (GetDiscordRpcLoggerKind() > (DiscordRpcLoggerKind)4)
		{
			return;
		}
		lock (_state)
		{
			File.AppendAllText(GetText(), "\r\nERR : " + ((args.Length != 0) ? string.Format(value, args) : value));
		}
	}

	void IDiscordRpcLogger.RunAction4(string value, params object[] args)
	{

		this.RunAction4(value, args);
	}
}
