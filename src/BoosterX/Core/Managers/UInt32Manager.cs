using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace BoosterX.Core;

internal sealed class UInt32Manager
{
	private string _text = "AMD-AOD-WMI";

	private bool _flag;

	private bool _flag2;

	private string _writeBlockReason = "AmdAodWriteBlockedReadOnlyProvider";

	private int? _nullable;

	private IReadOnlyList<uint> _items = Array.Empty<uint>();

	private IReadOnlyList<uint> _readOnlyList2 = Array.Empty<uint>();

	private int _objectTrailingZeroCount;

	private string _objectNormalization = string.Empty;

	private IReadOnlyList<ObjectIdModel> _readOnlyList3 = Array.Empty<ObjectIdModel>();

	private string _failure = string.Empty;

	public string GetText()
	{
		return _text;
	}

	public void SetText(string value)
	{
		_text = value;
	}

	public bool GetFlag()
	{
		return _flag;
	}

	public void SetFlag(bool enabled)
	{
		_flag = enabled;
	}

	public bool GetFlag2()
	{
		return _flag2;
	}

	public void SetFlagBoolean(bool enabled)
	{
		_flag2 = enabled;
	}

	public bool GetCanWrite()
	{
		return false;
	}

	public string GetWriteBlockReason()
	{
		return _writeBlockReason;
	}

	public void SetTextString(string value)
	{
		_writeBlockReason = value;
	}

	public int? GetNullable()
	{
		return _nullable;
	}

	public void SetInt32(int? value)
	{
		_nullable = value;
	}

	public IReadOnlyList<uint> GetReadOnlyList()
	{
		return _items;
	}

	public void SetUInt32(IReadOnlyList<uint> items)
	{
		_items = items;
	}

	public IReadOnlyList<uint> GetReadOnlyList2()
	{
		return _readOnlyList2;
	}

	public void SetUInt322(IReadOnlyList<uint> items)
	{
		_readOnlyList2 = items;
	}

	public int GetObjectTrailingZeroCount()
	{
		return _objectTrailingZeroCount;
	}

	public void SetNumber(int value)
	{
		_objectTrailingZeroCount = value;
	}

	public string GetObjectNormalization()
	{
		return _objectNormalization;
	}

	public void SetText2(string value)
	{
		_objectNormalization = value;
	}

	public IReadOnlyList<ObjectIdModel> GetReadOnlyList3()
	{
		return _readOnlyList3;
	}

	public void SetObjectIdModel(IReadOnlyList<ObjectIdModel> items)
	{
		_readOnlyList3 = items;
	}

	public string GetFailure()
	{
		return _failure;
	}

	public void SetText3(string value)
	{
		_failure = value;
	}

	internal SourceModel5 ResolveSourceModel5(uint value)
	{
		if (GetFlag() && GetFlag2() && string.IsNullOrWhiteSpace(GetFailure()))
		{
			ObjectIdModel[] array = GetReadOnlyList3().Where((ObjectIdModel objectIdModel13) => objectIdModel13.ObjectId == value).ToArray();
			if (array.Length == 1 && array[0].HasCompleteRange && !(array[0].Minimum < 0))
			{
				ObjectIdModel objectIdModel14 = array[0];
				return SourceModel5.Create((uint)objectIdModel14.Minimum.Value, (uint)objectIdModel14.Maximum.Value, (uint)objectIdModel14.Step.Value, $"Current AOD provider metadata 0x{value:X}");
			}
			return null;
		}
		return null;
	}

	internal IReadOnlyList<int> GetInt32()
	{
		if (GetFlag() && GetFlag2() && string.IsNullOrWhiteSpace(GetFailure()))
		{
			ObjectIdModel[] array = GetReadOnlyList3().Where((ObjectIdModel objectIdModel7) => objectIdModel7.ObjectId == 327684).ToArray();
			if (array.Length != 1)
			{
				return Array.Empty<int>();
			}
			ObjectIdModel objectIdModel8 = array[0];
			SourceModel5 sourceModel5 = ResolveSourceModel5(327684u);
			bool isEnabled = objectIdModel8.DValuesValidated && objectIdModel8.DValues.Count > 0;
			return Enumerable.Range(1, 10).Where((int value4) => (!isEnabled) ? (sourceModel5?.IsValidUInt32((uint)(value4 * 100)) ?? false) : objectIdModel8.DValues.Contains((uint)(value4 * 100))).ToArray();
		}
		return Array.Empty<int>();
	}

	internal string BuildText()
	{
		StringBuilder stringBuilder = new StringBuilder("provider=");
		StringBuilder stringBuilder2 = stringBuilder.Append(GetText()).Append("; provider_available=").Append(GetFlag())
			.Append("; can_read=")
			.Append(GetFlag2())
			.Append("; can_write=")
			.Append(GetCanWrite())
			.Append("; write_block_reason=")
			.Append(GetWriteBlockReason())
			.Append("; version=");
		int? nullable = GetNullable();
		object obj;
		if (nullable.HasValue)
		{
			obj = nullable.GetValueOrDefault().ToString();
			if (obj != null)
			{
				goto IL_009f;
			}
		}
		obj = "-";
		goto IL_009f;
		IL_009f:
		stringBuilder2.Append((string)obj).Append("; object_ids=").Append(string.Join(",", GetReadOnlyList2().Select((uint value8) => $"0x{value8:X5}")))
			.Append("; object_trailing_zero_count=")
			.Append(GetObjectTrailingZeroCount())
			.Append("; object_normalization=")
			.Append(GetObjectNormalization())
			.Append("; capabilities=");
		stringBuilder.Append(string.Join("|", (GetReadOnlyList3() ?? Array.Empty<ObjectIdModel>()).OrderBy((ObjectIdModel objectIdModel9) => objectIdModel9.ObjectId).Select(delegate(ObjectIdModel objectIdModel10)
		{
			string[] obj2 = new string[7]
			{
				string.Format("0x{0:X5},{1},dvalues={2},", objectIdModel10.ObjectId, objectIdModel10.Label, string.Join(",", objectIdModel10.DValues.Select((uint value11) => $"0x{value11:X8}"))),
				"min=",
				null,
				null,
				null,
				null,
				null
			};
			int? minimum = objectIdModel10.Minimum;
			object obj3;
			if (minimum.HasValue)
			{
				obj3 = minimum.GetValueOrDefault().ToString();
				if (obj3 != null)
				{
					goto IL_008d;
				}
			}
			obj3 = "-";
			goto IL_008d;
			IL_008d:
			obj2[2] = (string)obj3;
			obj2[3] = ",max=";
			minimum = objectIdModel10.Maximum;
			object obj4;
			if (minimum.HasValue)
			{
				obj4 = minimum.GetValueOrDefault().ToString();
				if (obj4 != null)
				{
					goto IL_00c3;
				}
			}
			obj4 = "-";
			goto IL_00c3;
			IL_00f9:
			object obj5;
			obj2[6] = (string)obj5;
			return string.Concat(obj2);
			IL_00c3:
			obj2[4] = (string)obj4;
			obj2[5] = ",step=";
			minimum = objectIdModel10.Step;
			if (minimum.HasValue)
			{
				obj5 = minimum.GetValueOrDefault().ToString();
				if (obj5 != null)
				{
					goto IL_00f9;
				}
			}
			obj5 = "-";
			goto IL_00f9;
		})));
		stringBuilder.Append("; failure=").Append(string.IsNullOrWhiteSpace(GetFailure()) ? "-" : GetFailure());
		return stringBuilder.ToString();
	}

	internal static UInt32Manager Create(CoreController30Manager coreController30Manager, string text)
	{
		string text2 = ((!string.IsNullOrWhiteSpace(text)) ? text : coreController30Manager?.GetText3());
		bool flag = coreController30Manager?.GetFlag() ?? false;
		bool isEnabled = flag && string.IsNullOrWhiteSpace(text2);
		UInt32Manager uInt32Manager = new UInt32Manager();
		uInt32Manager.SetFlag(flag);
		uInt32Manager.SetFlagBoolean(isEnabled);
		uInt32Manager.SetInt32(coreController30Manager?.GetNullable());
		object obj;
		if (coreController30Manager != null)
		{
			obj = coreController30Manager.GetReadOnlyList();
			if (obj != null)
			{
				goto IL_0085;
			}
		}
		obj = Array.Empty<uint>();
		goto IL_0085;
		IL_00d7:
		string text3;
		uInt32Manager.SetText2((string)text3);
		object obj2;
		if (coreController30Manager != null)
		{
			obj2 = coreController30Manager.GetReadOnlyList3();
			if (obj2 != null)
			{
				goto IL_00f2;
			}
		}
		obj2 = Array.Empty<LabelModel>();
		goto IL_00f2;
		IL_0085:
		uInt32Manager.SetUInt32(((IEnumerable<uint>)obj).ToArray());
		object obj3;
		if (coreController30Manager != null)
		{
			obj3 = coreController30Manager.GetReadOnlyList2();
			if (obj3 != null)
			{
				goto IL_00a5;
			}
		}
		obj3 = Array.Empty<uint>();
		goto IL_00a5;
		IL_00a5:
		uInt32Manager.SetUInt322(((IEnumerable<uint>)obj3).ToArray());
		uInt32Manager.SetNumber(coreController30Manager?.GetNumber() ?? 0);
		if (coreController30Manager != null)
		{
			text3 = coreController30Manager.GetText2();
			if (text3 != null)
			{
				goto IL_00d7;
			}
		}
		text3 = string.Empty;
		goto IL_00d7;
		IL_00f2:
		uInt32Manager.SetObjectIdModel(((IEnumerable<LabelModel>)obj2).Select(delegate(LabelModel labelModel2)
		{
			ObjectIdModel obj4 = new ObjectIdModel
			{
				ObjectId = labelModel2.GetUInt32(),
				Label = (labelModel2.Label ?? string.Empty),
				Category = labelModel2.GetAllowedValuesMode(),
				DValues = (labelModel2.GetReadOnlyList() ?? Array.Empty<uint>()).ToArray()
			};
			int dValuesValidated;
			if (isEnabled)
			{
				CoreController30 coreController = labelModel2.GetCoreController30();
				dValuesValidated = ((coreController != null && coreController.Validate() && !coreController.GetFlag()) ? 1 : 0);
			}
			else
			{
				dValuesValidated = 0;
			}
			obj4.DValuesValidated = (byte)dValuesValidated != 0;
			int? minimum;
			if (isEnabled)
			{
				CoreController30 coreController = labelModel2.GetCoreController302();
				if (coreController != null && coreController.Validate() && !coreController.GetFlag())
				{
					minimum = labelModel2.Minimum;
					goto IL_00af;
				}
			}
			minimum = null;
			goto IL_00af;
			IL_00e8:
			int? maximum;
			obj4.Maximum = (int?)maximum;
			int? step;
			if (isEnabled)
			{
				CoreController30 coreController = labelModel2.GetCoreController302();
				if (coreController != null && coreController.Validate() && !coreController.GetFlag())
				{
					step = labelModel2.Step;
					goto IL_0121;
				}
			}
			step = null;
			goto IL_0121;
			IL_00af:
			obj4.Minimum = minimum;
			if (isEnabled)
			{
				CoreController30 coreController = labelModel2.GetCoreController302();
				if (coreController != null && coreController.Validate() && !coreController.GetFlag())
				{
					maximum = labelModel2.Maximum;
					goto IL_00e8;
				}
			}
			maximum = null;
			goto IL_00e8;
			IL_0121:
			obj4.Step = step;
			return obj4;
		}).ToArray());
		uInt32Manager.SetText3(text2 ?? string.Empty);
		return uInt32Manager;
	}
}
