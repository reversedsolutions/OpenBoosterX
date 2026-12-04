namespace BoosterX.Core;

internal interface IPowershell
{
	bool Validate();

	void EnsureDirectory();

	void RunAction();
}
