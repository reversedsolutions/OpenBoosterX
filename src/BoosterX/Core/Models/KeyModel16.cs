using System;
using System.Collections.Generic;
using System.Linq;

namespace BoosterX.Core;

internal sealed class KeyModel16
{
	public string Key { get; }

	public string Title { get; }

	public string FirstHeader { get; }

	public string SecondHeader { get; }

	public IReadOnlyList<SecondValueModel> Rows { get; }

	public IReadOnlyList<NumberModel> LatencyRows { get; }

	public IReadOnlyList<NumberModel> LatencyDiagnosticRows { get; }

	public bool IsLatencyPath
	{
		get
		{
			if (LatencyRows.Count <= 0)
			{
				return LatencyDiagnosticRows.Count > 0;
			}
			return true;
		}
	}

	public bool HasLatencyDiagnosticRows => LatencyDiagnosticRows.Count > 0;

	public string FirstColumnWidth
	{
		get
		{
			if (!Rows.Any((SecondValueModel secondValueMod3) => secondValueMod3.Value != null))
			{
				return "0";
			}
			return "*";
		}
	}

	public string SecondColumnWidth
	{
		get
		{
			if (!Rows.Any((SecondValueModel secondValueMod4) => secondValueMod4.SecondValue != null))
			{
				return "0";
			}
			return "*";
		}
	}

	internal KeyModel16(string value, string text, string text2, string text3, IReadOnlyList<SecondValueModel> items, IReadOnlyList<NumberModel> items2 = null, IReadOnlyList<NumberModel> items3 = null)
	{
		Key = value;
		Title = text;
		FirstHeader = text2;
		SecondHeader = text3;
		Rows = items ?? Array.Empty<SecondValueModel>();
		LatencyRows = items2 ?? Array.Empty<NumberModel>();
		LatencyDiagnosticRows = items3 ?? Array.Empty<NumberModel>();
	}
}
