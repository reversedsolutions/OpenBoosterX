namespace BoosterX.Core;

public interface ITweakQueue
{
	bool ContainsItem<T>() where T : IBoosterXService4, new();

	bool ContainsItem2<T>() where T : IBoosterXService4, new();

	bool Validate<T>(string value) where T : IBoosterXService4, new();

	void RunAction();

	T Compute<T>() where T : class, IBoosterXService4, new();
}
