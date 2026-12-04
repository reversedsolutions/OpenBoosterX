namespace BoosterX.Core;

public interface IBoosterXService3<in T> : IBoosterXService4
{
	void RunAction(T item);
}
