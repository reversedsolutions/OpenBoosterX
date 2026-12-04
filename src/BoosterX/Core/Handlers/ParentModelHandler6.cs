namespace BoosterX.Core;

internal abstract class ParentModelHandler6
{
	internal BoosterXOptionKind22 _boosterXOptionKind22;

	public ParentModelHandler6(BoosterXOptionKind22 boosterXOptionKind22)
	{
		_boosterXOptionKind22 = boosterXOptionKind22;
	}

	public bool IsValidParentModel2(ParentModel parentModel, ParentModel parentModel2)
	{
		return IsValidParentModel(parentModel, parentModel2, null);
	}

	public abstract bool IsValidParentModel(ParentModel parentModel, ParentModel parentModel2, TimeSpanEntry timeSpanEntry);
}
