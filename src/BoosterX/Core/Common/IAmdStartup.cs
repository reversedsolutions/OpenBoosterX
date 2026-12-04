namespace BoosterX.Core;

internal interface IAmdStartup
{
	RegisteredModeManager ResolveRegisteredModeManager(ExecutablePathModel3 executablePathModel3);

	RegisteredModeManager ResolveRegisteredModeManager2(ExecutablePathModel3 executablePathModel3);

	RegisteredModeManager ResolveRegisteredModeManager3(string value);
}
