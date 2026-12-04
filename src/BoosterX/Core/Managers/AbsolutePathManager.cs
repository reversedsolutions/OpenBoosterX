using BoosterX.Modules.Common.Utils.GameFinder;

namespace BoosterX.Core;

internal sealed class AbsolutePathManager : AbsolutePathManager2
{
	private AbsolutePath _absolutePath;

	public new AbsolutePath GetAbsolutePath()
	{
		return _absolutePath;
	}

	public new void SetAbsolutePath(AbsolutePath absolutePath)
	{
		_absolutePath = absolutePath;
	}

	protected internal override string GetText()
	{
		return "steamuser";
	}

	public new AbsolutePath GetAbsolutePath2()
	{
		return GetAbsolutePath().CreateAbsolutePathString("config_info");
	}

	public new AbsolutePath GetAbsolutePath3()
	{
		return GetAbsolutePath().CreateAbsolutePathString("launch_command");
	}

	public new AbsolutePath GetAbsolutePath4()
	{
		return GetAbsolutePath().CreateAbsolutePathString("version");
	}
}
