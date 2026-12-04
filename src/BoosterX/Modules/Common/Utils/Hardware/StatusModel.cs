using System;
using System.Collections.Generic;
using System.Linq;
using LibreHardwareMonitor.PawnIo;

namespace BoosterX.Modules.Common.Utils.Hardware;

internal sealed class StatusModel
{
	private int? _nullable;

	private RyzenSmuResponseStatus? _ryzenSmuResponseStatus;

	private uint _uInt32;

	private IReadOnlyList<uint> _items = Array.Empty<uint>();

	private string _text;

	public RyzenSmuCommandStatus Status { get; set; }

	public int? GetNullable()
	{
		return _nullable;
	}

	public void SetInt32(int? value)
	{
		_nullable = value;
	}

	public RyzenSmuResponseStatus? GetNullable2()
	{
		return _ryzenSmuResponseStatus;
	}

	public void SetRyzenSmuResponseStatus(RyzenSmuResponseStatus? ryzenSmuResponseStatus)
	{
		_ryzenSmuResponseStatus = ryzenSmuResponseStatus;
	}

	public uint GetUInt32()
	{
		return _uInt32;
	}

	public void SetNumber(uint value)
	{
		_uInt32 = value;
	}

	public IReadOnlyList<uint> GetReadOnlyList()
	{
		return _items;
	}

	public void SetUInt32(IReadOnlyList<uint> items)
	{
		_items = items;
	}

	public string GetText()
	{
		return _text;
	}

	public void SetText(string value)
	{
		_text = value;
	}

	internal static StatusModel Create(RyzenSmuCommandResult ryzenSmuCommandResult)
	{
		StatusModel statusModel = new StatusModel();
		statusModel.Status = ryzenSmuCommandResult?.Status ?? RyzenSmuCommandStatus.NativeFailure;
		statusModel.SetInt32(ryzenSmuCommandResult?.NativeStatus);
		statusModel.SetRyzenSmuResponseStatus(ryzenSmuCommandResult?.SmuStatus);
		statusModel.SetNumber(ryzenSmuCommandResult?.ReturnedSize ?? 0);
		uint[] array;
		if (ryzenSmuCommandResult != null)
		{
			IReadOnlyList<uint> outputArguments = ryzenSmuCommandResult.OutputArguments;
			if (outputArguments != null)
			{
				array = outputArguments.ToArray();
				if (array != null)
				{
					goto IL_007f;
				}
			}
		}
		array = Array.Empty<uint>();
		goto IL_007f;
		IL_007f:
		statusModel.SetUInt32(array);
		statusModel.SetText(ryzenSmuCommandResult?.Exception?.GetType().Name);
		return statusModel;
	}
}
