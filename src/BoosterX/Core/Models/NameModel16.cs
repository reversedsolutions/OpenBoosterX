using System;

namespace BoosterX.Core;

public abstract class NameModel16 : BoosterX.Core.BoosterXService3Manager<object>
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

	protected internal NameModel16()
	{
		SetAction(ApplyBoosterXService3);
	}

	public void RunActionString(Action<string, ProcessOption> callback)
	{
		SetString(callback);
	}

	protected abstract void DeletePath(object value);

	private void ApplyBoosterXService3(BoosterX.Core.IBoosterXService3<object> boosterXService3, object target)
	{
		DeletePath(target);
	}
}
