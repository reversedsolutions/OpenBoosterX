namespace BoosterX.Core;

internal interface IBoosterXService8<T>
{
	T[] Evaluate(int value);

	void Execute(T[] items);
}
