namespace BoosterX.Core;

public abstract class NameModel20 : BoosterX.Core.BoosterXService3Manager<bool>
{
	protected string Name
	{
		get
		{
			return GetText();
		}
		set
		{
			SetText(value);
		}
	}

	protected NameModel20()
	{
		SetAction(ApplyBoosterXService3);
	}

	protected abstract void Execute();

	protected abstract void Execute2();

	public void RunAction4()
	{
		RunAction(item: true);
	}

	public void RunAction5()
	{
		RunAction(item: false);
	}

	private void ApplyBoosterXService3(BoosterX.Core.IBoosterXService3<bool> boosterXService3, bool flag)
	{
		if (flag)
		{
			Execute();
		}
		else
		{
			Execute2();
		}
	}
}
