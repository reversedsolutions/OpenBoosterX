using System.Collections.Generic;
using System.Linq;

namespace BoosterX.Core;

internal sealed class TitleModel6
{
	public string Id { get; }

	public string Title { get; }

	public string Description { get; }

	public bool HasDescription => !string.IsNullOrWhiteSpace(Description);

	public IReadOnlyList<TitleModel3> Findings { get; }

	public TitleModel6(TitleModel8 titleModel8)
	{
		Id = titleModel8.Id;
		Title = titleModel8.Title.GetText3();
		Description = titleModel8.Description?.GetText3();
		Findings = titleModel8.Findings.Select((TitleModel15 titleModel153) => new TitleModel3(titleModel153)).ToArray();
	}
}
