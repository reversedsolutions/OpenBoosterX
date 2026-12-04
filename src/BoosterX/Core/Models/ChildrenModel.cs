using System;
using System.Collections.Generic;

namespace BoosterX.Core;

internal sealed class ChildrenModel
{
	public string Name { get; }

	public FormatProviderHandler Value { get; }

	public List<ChildrenModel> Children { get; }

	public ChildrenModel(string value, FormatProviderHandler formatProviderHandler, IEnumerable<ChildrenModel> items)
	{
		Name = value;
		Value = formatProviderHandler;
		Children = new List<ChildrenModel>(items ?? Array.Empty<ChildrenModel>());
	}
}
