using System.Runtime.CompilerServices;

namespace BoosterX.Core;

public sealed class DiscordRpcLoggerKindManager2 : IDiscordRpcLogger
{
	private DiscordRpcLoggerKind _discordRpcLoggerKind;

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

	public void RunAction(string value, params object[] args)
	{
	}

	void IDiscordRpcLogger.RunAction(string value, params object[] args)
	{

		this.RunAction(value, args);
	}

	public void RunAction2(string value, params object[] args)
	{
	}

	void IDiscordRpcLogger.RunAction2(string value, params object[] args)
	{

		this.RunAction2(value, args);
	}

	public void RunAction3(string value, params object[] args)
	{
	}

	void IDiscordRpcLogger.RunAction3(string value, params object[] args)
	{

		this.RunAction3(value, args);
	}

	public void RunAction4(string value, params object[] args)
	{
	}

	void IDiscordRpcLogger.RunAction4(string value, params object[] args)
	{

		this.RunAction4(value, args);
	}
}
