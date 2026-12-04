namespace BoosterX.Core;

public interface IDiscordRpcLogger
{
	DiscordRpcLoggerKind GetDiscordRpcLoggerKind();

	void SetDiscordRpcLoggerKind(DiscordRpcLoggerKind discordRpcLoggerKind);

	void RunAction(string value, params object[] args);

	void RunAction2(string value, params object[] args);

	void RunAction3(string value, params object[] args);

	void RunAction4(string value, params object[] args);
}
