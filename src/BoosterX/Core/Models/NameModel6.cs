using System;

namespace BoosterX.Core;

public abstract class NameModel6 : BoosterX.Core.BoosterXService3Manager<string>
{
	protected internal string Name
	{
		protected get
		{
			return GetText();
		}
		set
		{
			SetText(value);
		}
	}

	protected internal NameModel6()
	{
		SetAction(ApplyBoosterXService3);
	}

	public void RunActionString(Action<string, ProcessOption> callback)
	{
		SetString(callback);
	}

	protected abstract void RunAction3(string value);

	private void ApplyBoosterXService3(BoosterX.Core.IBoosterXService3<string> boosterXService3, string text)
	{
		RunAction3(text);
	}
}
