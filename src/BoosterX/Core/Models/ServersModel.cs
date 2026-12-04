using System;
using System.Collections.Generic;
using System.Linq;

namespace BoosterX.Core;

internal sealed class ServersModel
{
	private readonly List<SourceModel6> _list = new List<SourceModel6>();

	private readonly List<string> _list2 = new List<string>();

	public List<string> Servers { get; } = new List<string>();


	public string DisplayName => GetList2().Distinct(StringComparer.OrdinalIgnoreCase).FirstOrDefault();

	public List<SourceModel6> GetList()
	{
		return _list;
	}

	public List<string> GetList2()
	{
		return _list2;
	}

	public string GetText()
	{
		return Servers.Distinct(StringComparer.OrdinalIgnoreCase).FirstOrDefault();
	}
}
