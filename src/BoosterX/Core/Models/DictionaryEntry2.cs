using System;
using System.Collections.Generic;
using System.Linq;

namespace BoosterX.Core;

internal sealed class DictionaryEntry2
{
	private readonly object _syncRoot = new object();

	private readonly Dictionary<string, EventModel3> _cache = new Dictionary<string, EventModel3>();

	internal IReadOnlyList<EventModel3> GetEventModel3()
	{
		lock (_syncRoot)
		{
			return _cache.Values.OrderBy((EventModel3 eventModel33) => eventModel33.Event.TimestampUtc).ToArray();
		}
	}

	internal IReadOnlyList<EventIdModel> ResolveEventIdModel(IEnumerable<EventIdModel> items, NormalizedCoreIndexModel normalizedCoreIndexModel, string text2)
	{
		List<EventIdModel> list = new List<EventIdModel>();
		lock (_syncRoot)
		{
			foreach (EventIdModel item in items ?? Array.Empty<EventIdModel>())
			{
				string key = (item.RecordId.HasValue ? $"record:{item.RecordId.Value}" : $"event:{item.EventId}:{item.TimestampUtc:O}:{item.ApicId}");
				if (!_cache.ContainsKey(key))
				{
					_cache[key] = new EventModel3
					{
						Event = item,
						TargetPhysicalCoreIndex = normalizedCoreIndexModel?.NormalizedCoreIndex,
						TargetCcdIndex = normalizedCoreIndexModel?.CcdIndex,
						TargetCoreIndexWithinCcd = normalizedCoreIndexModel?.CoreIndexWithinCcd,
						Stage = text2,
						CorrelatedToTargetCore = ((!item.NormalizedCoreIndex.HasValue || normalizedCoreIndexModel == null) ? null : new bool?(item.NormalizedCoreIndex == normalizedCoreIndexModel.NormalizedCoreIndex))
					};
					list.Add(item);
				}
			}
			return list;
		}
	}
}
