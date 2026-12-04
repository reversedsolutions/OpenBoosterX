using System;
using System.Collections.Generic;
using System.Windows.Controls;

namespace BoosterX.Core;

internal sealed class FrameRecordEntry
{
	private readonly object _syncRoot = new object();

	private readonly List<FrameRecord> _list = new List<FrameRecord>();

	private readonly List<FrameRecord> _list2 = new List<FrameRecord>();

	public void ResetState(Frame frame, Type type)
	{
		lock (_syncRoot)
		{
			_list2.Clear();
			AddEntry(_list, frame, type);
		}
	}

	public bool TryGetValue(bool enabled, out FrameRecord frameRecord)
	{
		lock (_syncRoot)
		{
			List<FrameRecord> list = (enabled ? _list2 : _list);
			if (list.Count == 0)
			{
				frameRecord = default(FrameRecord);
				return false;
			}
			frameRecord = list[list.Count - 1];
			return true;
		}
	}

	public bool Validate(bool enabled, FrameRecord frameRecord, Frame frame, Type type)
	{
		lock (_syncRoot)
		{
			List<FrameRecord> list = (enabled ? _list2 : _list);
			List<FrameRecord> items = (enabled ? _list : _list2);
			if (list.Count != 0 && list[list.Count - 1].IsValidFrameRecord(frameRecord))
			{
				list.RemoveAt(list.Count - 1);
				AddEntry(items, frame, type);
				return true;
			}
			return false;
		}
	}

	public void ResetState2()
	{
		lock (_syncRoot)
		{
			_list.Clear();
			_list2.Clear();
		}
	}

	private static void AddEntry(List<FrameRecord> items, Frame frame, Type type)
	{
		if (frame == null || (object)type == null)
		{
			return;
		}
		for (int i = 0; i < items.Count; i++)
		{
			FrameRecord frameRecord = items[i];
			if (frameRecord.Frame == frame && frameRecord.GetType() == type)
			{
				items.RemoveAt(i);
				break;
			}
		}
		items.Add(new FrameRecord(frame, type));
	}
}
