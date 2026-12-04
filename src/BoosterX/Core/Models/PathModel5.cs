using BoosterX.Modules.Common.Utils.GameFinder;

namespace BoosterX.Core;

internal sealed class PathModel5 : IDisplayNameModel
{
	private NameModel21 _nameModel21;

	private PathModel12 _pathModel12;

	private AbsolutePath _absolutePath;

	public string Name => GetNameModel21().Name;

	public AbsolutePath Path => GetNameModel21().GetAbsolutePath2();

	public NameModel21 GetNameModel21()
	{
		return _nameModel21;
	}

	public void SetNameModel21(NameModel21 nameModel21)
	{
		_nameModel21 = nameModel21;
	}

	public PathModel12 GetPathModel12()
	{
		return _pathModel12;
	}

	public void SetPathModel12(PathModel12 pathModel12)
	{
		_pathModel12 = pathModel12;
	}

	public AbsolutePath GetAbsolutePath()
	{
		return _absolutePath;
	}

	public void SetAbsolutePath(AbsolutePath absolutePath)
	{
		_absolutePath = absolutePath;
	}

	public DefaultValueRecord4 GetDefaultValueRecord4()
	{
		return GetNameModel21().GetDefaultValueRecord4();
	}

	public AbsolutePath GetAbsolutePath2()
	{
		return GetNameModel21().ResolveAbsolutePath(GetAbsolutePath());
	}

	public AbsolutePathManager GetAbsolutePathManager()
	{
		AbsolutePath absolutePath = GetNameModel21().GetAbsolutePath5();
		if (!absolutePath.Validate())
		{
			return null;
		}
		AbsolutePath absolutePath2 = absolutePath.CreateAbsolutePathString("pfx");
		AbsolutePathManager absolutePathManager = new AbsolutePathManager();
		((AbsolutePathManager2)absolutePathManager).SetAbsolutePath(absolutePath2);
		absolutePathManager.SetAbsolutePath(absolutePath);
		return absolutePathManager;
	}

	public BoosterX.Core.ValueModel<AbsolutePathManager4> GetValueModel()
	{
		return AppWorkshopHelper.ResolveValueModel(GetNameModel21().GetAbsolutePath3());
	}

	public override bool Equals(object value)
	{
		if (value is PathModel5 pathModel)
		{
			return GetNameModel21().Matches(pathModel.GetNameModel21());
		}
		return false;
	}

	public override int GetHashCode()
	{
		return GetNameModel21()?.GetHashCode() ?? 0;
	}
}
