using System;
using System.Collections.Generic;
using System.Linq;

namespace BoosterX.Core;

internal sealed class AmdAodReadOnlyService
{
	internal static readonly IReadOnlyCollection<string> _readOnlyCollection = (IReadOnlyCollection<string>)(object)new string[5] { "QueryVersion", "GetObjectID", "GetObjectID2", "GetDValues", "GetMinMaxSteppingValues" };

	private readonly Func<CoreController30Manager> _factory;

	internal AmdAodReadOnlyService(Func<CoreController30Manager> selector = null)
	{
		_factory = selector ?? new Func<CoreController30Manager>(WmiQueryHelper2.QueryWmi);
	}

	internal CoreController30Manager GetCoreController30Manager()
	{
		CoreController30Manager coreController30Manager = _factory();
		CoreController30 coreController = coreController30Manager?.GetCoreController302();
		string[] array = new string[16];
		object arg = coreController30Manager?.GetFlag();
		object obj;
		if (coreController30Manager != null)
		{
			int? nullable = coreController30Manager.GetNullable();
			if (nullable.HasValue)
			{
				obj = nullable.GetValueOrDefault().ToString();
				if (obj != null)
				{
					goto IL_0078;
				}
			}
		}
		obj = "-";
		goto IL_0078;
		IL_01a6:
		object obj2;
		array[9] = (string)obj2;
		array[10] = "; ";
		object obj3;
		if (coreController30Manager != null)
		{
			IReadOnlyList<uint> readOnlyList = coreController30Manager.GetReadOnlyList2();
			if (readOnlyList != null)
			{
				obj3 = readOnlyList.Count.ToString();
				if (obj3 != null)
				{
					goto IL_01e2;
				}
			}
		}
		obj3 = "-";
		goto IL_01e2;
		IL_01e2:
		object obj4;
		if (coreController30Manager != null)
		{
			obj4 = coreController30Manager.GetText2();
			if (obj4 != null)
			{
				goto IL_01f7;
			}
		}
		obj4 = "-";
		goto IL_01f7;
		IL_009a:
		object obj5;
		if (coreController != null)
		{
			obj5 = coreController.GetText();
			if (obj5 != null)
			{
				goto IL_00af;
			}
		}
		obj5 = "-";
		goto IL_00af;
		IL_013f:
		object obj6;
		array[5] = (string)obj6;
		array[6] = "; object_bounded_count=";
		object obj7;
		if (coreController != null)
		{
			int? nullable = coreController.GetNullable4();
			if (nullable.HasValue)
			{
				obj7 = nullable.GetValueOrDefault().ToString();
				if (obj7 != null)
				{
					goto IL_017c;
				}
			}
		}
		obj7 = "-";
		goto IL_017c;
		IL_02f1:
		object obj8;
		using (IEnumerator<LabelModel> enumerator = ((IEnumerable<LabelModel>)obj8).GetEnumerator())
		{
			string[] array2;
			object obj18;
			for (; enumerator.MoveNext(); array2[23] = (string)obj18, array2[24] = "; firmware_configured=false; aod_writes=0.", AppLogger.Info(string.Concat(array2)))
			{
				LabelModel current = enumerator.Current;
				array2 = new string[25];
				array2[0] = $"[AmdAodReadOnly] object=0x{current.GetUInt32():X5}; label={current.Label}; category={current.GetAllowedValuesMode()}; ";
				object arg2 = current.GetCoreController30()?.GetNumber() ?? 0;
				CoreController30 coreController2 = current.GetCoreController30();
				object obj9;
				if (coreController2 != null)
				{
					obj9 = coreController2.GetText2();
					if (obj9 != null)
					{
						goto IL_036f;
					}
				}
				obj9 = "-";
				goto IL_036f;
				IL_03b7:
				object obj10;
				array2[3] = (string)obj10;
				array2[4] = "; safearray_bounds=";
				CoreController30 coreController3 = current.GetCoreController30();
				object obj11;
				if (coreController3 != null)
				{
					obj11 = coreController3.GetText3();
					if (obj11 != null)
					{
						goto IL_03dd;
					}
				}
				obj11 = "-";
				goto IL_03dd;
				IL_0587:
				object obj12;
				array2[19] = (string)obj12;
				array2[20] = "; max=";
				int? nullable = current.Maximum;
				object obj13;
				if (nullable.HasValue)
				{
					obj13 = nullable.GetValueOrDefault().ToString();
					if (obj13 != null)
					{
						goto IL_05c0;
					}
				}
				obj13 = "-";
				goto IL_05c0;
				IL_03dd:
				array2[5] = (string)obj11;
				array2[6] = "; safearray_type=";
				CoreController30 coreController4 = current.GetCoreController30();
				object obj14;
				if (coreController4 != null)
				{
					obj14 = coreController4.GetText4();
					if (obj14 != null)
					{
						goto IL_0403;
					}
				}
				obj14 = "-";
				goto IL_0403;
				IL_0447:
				object obj15;
				array2[9] = (string)obj15;
				array2[10] = "; declared_length=";
				CoreController30 coreController5 = current.GetCoreController30();
				object obj16;
				if (coreController5 != null)
				{
					nullable = coreController5.GetNullable2();
					if (nullable.HasValue)
					{
						obj16 = nullable.GetValueOrDefault().ToString();
						if (obj16 != null)
						{
							goto IL_048c;
						}
					}
				}
				obj16 = "-";
				goto IL_048c;
				IL_04d1:
				object obj17;
				array2[13] = (string)obj17;
				array2[14] = "; ";
				array2[15] = $"truncated_or_invalid={current.GetCoreController30()?.GetFlag()}; ";
				array2[16] = "dvalues=";
				array2[17] = string.Join(",", current.GetReadOnlyList().Select((uint value4) => $"0x{value4:X8}"));
				array2[18] = "; min=";
				nullable = current.Minimum;
				if (nullable.HasValue)
				{
					obj12 = nullable.GetValueOrDefault().ToString();
					if (obj12 != null)
					{
						goto IL_0587;
					}
				}
				obj12 = "-";
				goto IL_0587;
				IL_036f:
				array2[1] = $"dvalues_hresult=0x{arg2:X8}; dvalues_vartype={obj9}; ";
				array2[2] = "safearray_rank=";
				CoreController30 coreController6 = current.GetCoreController30();
				if (coreController6 != null)
				{
					nullable = coreController6.GetNullable();
					if (nullable.HasValue)
					{
						obj10 = nullable.GetValueOrDefault().ToString();
						if (obj10 != null)
						{
							goto IL_03b7;
						}
					}
				}
				obj10 = "-";
				goto IL_03b7;
				IL_048c:
				array2[11] = (string)obj16;
				array2[12] = "; effective_length=";
				CoreController30 coreController7 = current.GetCoreController30();
				if (coreController7 != null)
				{
					nullable = coreController7.GetNullable4();
					if (nullable.HasValue)
					{
						obj17 = nullable.GetValueOrDefault().ToString();
						if (obj17 != null)
						{
							goto IL_04d1;
						}
					}
				}
				obj17 = "-";
				goto IL_04d1;
				IL_05c0:
				array2[21] = (string)obj13;
				array2[22] = "; step=";
				nullable = current.Step;
				if (nullable.HasValue)
				{
					obj18 = nullable.GetValueOrDefault().ToString();
					if (obj18 != null)
					{
						continue;
					}
				}
				obj18 = "-";
				continue;
				IL_0403:
				array2[7] = (string)obj14;
				array2[8] = "; raw_array_count=";
				CoreController30 coreController8 = current.GetCoreController30();
				if (coreController8 != null)
				{
					nullable = coreController8.GetNullable3();
					if (nullable.HasValue)
					{
						obj15 = nullable.GetValueOrDefault().ToString();
						if (obj15 != null)
						{
							goto IL_0447;
						}
					}
				}
				obj15 = "-";
				goto IL_0447;
			}
			return coreController30Manager;
		}
		IL_00af:
		object obj19;
		array[1] = $"instance={obj19}; enumeration_method={obj5}; enumeration_hresult=0x{coreController?.GetNumber() ?? 0:X8}; ";
		array[2] = "object_raw_count=";
		object obj20;
		if (coreController != null)
		{
			int? nullable = coreController.GetNullable3();
			if (nullable.HasValue)
			{
				obj20 = nullable.GetValueOrDefault().ToString();
				if (obj20 != null)
				{
					goto IL_0102;
				}
			}
		}
		obj20 = "-";
		goto IL_0102;
		IL_01f7:
		array[11] = $"object_semantic_count={obj3}; object_normalization={obj4}; object_truncated_or_invalid={coreController?.GetFlag()}; ";
		array[12] = "object_ids=";
		object obj21;
		if (coreController30Manager != null)
		{
			obj21 = coreController30Manager.GetReadOnlyList2();
			if (obj21 != null)
			{
				goto IL_0242;
			}
		}
		obj21 = Array.Empty<uint>();
		goto IL_0242;
		IL_017c:
		array[7] = (string)obj7;
		array[8] = "; object_trailing_zero_count=";
		if (coreController30Manager != null)
		{
			obj2 = coreController30Manager.GetNumber().ToString();
			if (obj2 != null)
			{
				goto IL_01a6;
			}
		}
		obj2 = "-";
		goto IL_01a6;
		IL_02cc:
		object arg3;
		object obj22;
		array[15] = $"objects={arg3}; failure={obj22}; aod_writes=0.";
		AppLogger.Info(string.Concat(array));
		if (coreController30Manager != null)
		{
			obj8 = coreController30Manager.GetReadOnlyList3();
			if (obj8 != null)
			{
				goto IL_02f1;
			}
		}
		obj8 = Array.Empty<LabelModel>();
		goto IL_02f1;
		IL_0078:
		array[0] = $"[AmdAodReadOnly] provider={arg}; version={obj}; ";
		if (coreController30Manager != null)
		{
			obj19 = coreController30Manager.GetText();
			if (obj19 != null)
			{
				goto IL_009a;
			}
		}
		obj19 = "-";
		goto IL_009a;
		IL_0102:
		array[3] = (string)obj20;
		array[4] = "; object_declared_length=";
		if (coreController != null)
		{
			int? nullable = coreController.GetNullable2();
			if (nullable.HasValue)
			{
				obj6 = nullable.GetValueOrDefault().ToString();
				if (obj6 != null)
				{
					goto IL_013f;
				}
			}
		}
		obj6 = "-";
		goto IL_013f;
		IL_0242:
		array[13] = string.Join(",", ((IEnumerable<uint>)obj21).Select((uint value3) => $"0x{value3:X5}"));
		array[14] = "; ";
		arg3 = (coreController30Manager?.GetReadOnlyList3()?.Count).GetValueOrDefault();
		if (coreController30Manager != null)
		{
			obj22 = coreController30Manager.GetText3();
			if (obj22 != null)
			{
				goto IL_02cc;
			}
		}
		obj22 = "-";
		goto IL_02cc;
	}
}
