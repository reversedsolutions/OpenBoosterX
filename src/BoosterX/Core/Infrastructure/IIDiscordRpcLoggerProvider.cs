using System;

namespace BoosterX.Core;

public interface IIDiscordRpcLoggerProvider : IDisposable
{
	IDiscordRpcLogger GetIDiscordRpcLogger();

	void SetIDiscordRpcLogger(IDiscordRpcLogger discordRpcLogger);

	bool Validate();

	int GetNumber();

	bool Validate2(int value);

	bool TryGetValue(out LengthRecord lengthRecord);

	bool IsValidLengthRecord(LengthRecord lengthRecord);

	void CleanupResources();
}
