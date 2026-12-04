using System;
using System.Collections.Generic;

namespace BoosterX.Core;

internal sealed class KeyModel15
{
	public string Key { get; }

	public string Title { get; }

	public string Icon { get; }

	public IReadOnlyList<SecondValueModel> Metrics { get; }

	public IReadOnlyList<KeyModel16> Details { get; }

	public IReadOnlyList<KeyModel8> PerformanceDetails { get; }

	public bool HasMetrics => Metrics.Count > 0;

	public bool HasDetails
	{
		get
		{
			if (Details.Count <= 0)
			{
				return PerformanceDetails.Count > 0;
			}
			return true;
		}
	}

	public bool HasStatisticsDetails => Details.Count > 0;

	public bool HasPerformanceDetails => PerformanceDetails.Count > 0;

	internal KeyModel15(string value, string text, string text2, IReadOnlyList<SecondValueModel> items, IReadOnlyList<KeyModel16> items2, IReadOnlyList<KeyModel8> items3 = null)
	{
		Key = value;
		Title = text;
		Icon = text2;
		Metrics = items;
		Details = items2;
		PerformanceDetails = items3 ?? Array.Empty<KeyModel8>();
	}
}
