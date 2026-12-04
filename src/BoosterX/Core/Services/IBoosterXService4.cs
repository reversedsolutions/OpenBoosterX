using System;

namespace BoosterX.Core;

public interface IBoosterXService4
{
	string GetText();

	void RunAction2(string value, ProcessOption processOption);

	void SetString(Action<string, ProcessOption> callback);
}
