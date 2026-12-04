using System;
using System.Runtime.CompilerServices;
using BoosterX.Core;

namespace BoosterX.Internal.DiscordRPC;

public sealed class DiscordRpcLogger : IDiscordRpcLogger
{
	private DiscordRpcLoggerKind _discordRpcLoggerKind;

	private bool _flag;

	public DiscordRpcLogger()
	{
		SetDiscordRpcLoggerKind((DiscordRpcLoggerKind)2);
	}

	public DiscordRpcLogger(DiscordRpcLoggerKind discordRpcLoggerKind)
		: this()
	{
		SetDiscordRpcLoggerKind(discordRpcLoggerKind);
	}

	public DiscordRpcLogger(DiscordRpcLoggerKind discordRpcLoggerKind, bool flag)
	{
		SetDiscordRpcLoggerKind(discordRpcLoggerKind);
		SetFlag(flag);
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

	public bool GetFlag()
	{
		return _flag;
	}

	public void SetFlag(bool enabled)
	{
		_flag = enabled;
	}

	public bool Validate()
	{
		return GetFlag();
	}

	public void RunActionBoolean(bool enabled)
	{
		SetFlag(enabled);
	}

	public void RunAction(string value, params object[] args)
	{
		ApplyDiscordRpcLoggerKind((DiscordRpcLoggerKind)1, AppLogger.Debug, value, args);
	}

	void IDiscordRpcLogger.RunAction(string value, params object[] args)
	{

		this.RunAction(value, args);
	}

	public void RunAction2(string value, params object[] args)
	{
		ApplyDiscordRpcLoggerKind((DiscordRpcLoggerKind)2, AppLogger.Info, value, args);
	}

	void IDiscordRpcLogger.RunAction2(string value, params object[] args)
	{

		this.RunAction2(value, args);
	}

	public void RunAction3(string value, params object[] args)
	{
		ApplyDiscordRpcLoggerKind((DiscordRpcLoggerKind)3, AppLogger.Warn, value, args);
	}

	void IDiscordRpcLogger.RunAction3(string value, params object[] args)
	{

		this.RunAction3(value, args);
	}

	public void RunAction4(string value, params object[] args)
	{
		ApplyDiscordRpcLoggerKind((DiscordRpcLoggerKind)4, AppLogger.Error, value, args);
	}

	void IDiscordRpcLogger.RunAction4(string value, params object[] args)
	{

		this.RunAction4(value, args);
	}

	private void ApplyDiscordRpcLoggerKind(DiscordRpcLoggerKind discordRpcLoggerKind, Action<string> callback, string text2, object[] args)
	{
		if (GetDiscordRpcLoggerKind() <= discordRpcLoggerKind)
		{
			callback((args == null || args.Length == 0) ? ("[DiscordRPC] " + text2) : ("[DiscordRPC] " + string.Format(text2, args)));
		}
	}
}
