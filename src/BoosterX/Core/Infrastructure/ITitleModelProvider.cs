using System.Collections.Generic;

namespace BoosterX.Core;

internal interface ITitleModelProvider
{
	IEnumerable<TitleModel15> CreateTitleModel15(SectionsModel sectionsModel);
}
