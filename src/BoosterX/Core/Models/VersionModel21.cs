namespace BoosterX.Core;

internal interface VersionModel21 : NodeTypeModel2
{
	string Version { get; }

	string GetText4();

	void RunAction(string value);

	string GetText5();

	void RunAction2(string value);
}
