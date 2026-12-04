using System.Collections.Generic;

namespace BoosterX.Core;

internal sealed class ParentModelHandler8 : IEqualityComparer<ParentModel>
{
	public bool Equals(ParentModel parentModel, ParentModel parentModel2)
	{
		return ParentModel.IsValidParentModel4(parentModel, parentModel2);
	}

	bool IEqualityComparer<ParentModel>.Equals(ParentModel parentModel, ParentModel parentModel2)
	{

		return this.Equals(parentModel, parentModel2);
	}

	public int GetHashCode(ParentModel parentModel)
	{
		return parentModel?.CalculateValue4() ?? 0;
	}

	int IEqualityComparer<ParentModel>.GetHashCode(ParentModel parentModel)
	{

		return this.GetHashCode(parentModel);
	}
}
