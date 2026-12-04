using System;
using System.Windows.Controls;

namespace BoosterX.Core;

internal readonly struct FrameRecord
{
	private readonly Type _type;

	public Frame Frame { get; }

	public FrameRecord(Frame frame, Type type)
	{
		Frame = frame;
		_type = type;
	}

	public new Type GetType()
	{
		return _type;
	}

	public bool IsValidFrameRecord(FrameRecord frameRecord)
	{
		if (Frame == frameRecord.Frame)
		{
			return GetType() == frameRecord.GetType();
		}
		return false;
	}
}
