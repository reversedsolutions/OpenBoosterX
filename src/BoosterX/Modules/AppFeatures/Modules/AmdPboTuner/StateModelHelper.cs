using System;
using System.Collections.Generic;
using BoosterX.Core;

namespace BoosterX.Modules.AppFeatures.Modules.AmdPboTuner;

internal static class StateModelHelper
{
	internal sealed class SubEntry
	{
		private uint _uInt32;

		private bool _flag;

		private bool _flag2;

		private bool _flag3;

		private bool _flag4;

		private bool _flag5;

		private bool _flag6;

		private uint _uInt322;

		public uint GetUInt32()
		{
			return _uInt32;
		}

		public void SetNumber(uint value)
		{
			_uInt32 = value;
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

		public bool GetFlag3()
		{
			return _flag3;
		}

		public void SetFlag2(bool enabled)
		{
			_flag3 = enabled;
		}

		public bool GetFlag4()
		{
			return _flag4;
		}

		public void SetFlag3(bool enabled)
		{
			_flag4 = enabled;
		}

		public bool GetFlag5()
		{
			return _flag5;
		}

		public void SetFlag4(bool enabled)
		{
			_flag5 = enabled;
		}

		public bool GetFlag6()
		{
			return _flag6;
		}

		public void SetFlag5(bool enabled)
		{
			_flag6 = enabled;
		}

		public uint GetUInt322()
		{
			return _uInt322;
		}

		public void SetNumberUInt32(uint value)
		{
			_uInt322 = value;
		}

		public bool Validate()
		{
			return GetUInt32() == 0;
		}

		internal bool IsValidStateKind(StateKind stateKind)
		{
			return stateKind switch
			{
				(StateKind)0 => true, 
				(StateKind)1 => GetFlag(), 
				(StateKind)2 => GetFlag2(), 
				(StateKind)3 => GetFlag3(), 
				(StateKind)4 => false, 
				_ => false, 
			};
		}
	}

	private static readonly StateModel5[] _stateModel5Array = new StateModel5[9]
	{
		ResolveStateModel5(0, "hardware manual overclocking available", (State4)0, (StateKind)1, "CLEAR on the owner Ryzen 7 7800X3D: manual OC is unavailable on that part. This is a GATE difference, not a protocol difference."),
		ResolveStateModel5(1, "PBO power-limit programming supported", (State4)0, (StateKind)2, "SET on the owner Ryzen 7 7800X3D."),
		ResolveStateModel5(2, "Curve Optimizer / PBO scalar / boost override family", (State4)0, (StateKind)3, "SET on the owner Ryzen 7 7800X3D. Curve Shaper on Granite is gated separately, not by this bit alone."),
		ResolveStateModel5(3, null, (State4)1, (StateKind)0, "Never copied into a global by any class initializer; no meaning is asserted."),
		ResolveStateModel5(4, "GFX / iGPU overclocking enabled", (State4)0, (StateKind)0, "Exists only in the newest reference build; no product feature depends on it."),
		ResolveStateModel5(5, null, (State4)1, (StateKind)0, "Consumed only through the packed capability byte handed to the UI; no setter is gated on it. Do NOT invent a meaning."),
		ResolveStateModel5(6, null, (State4)1, (StateKind)0, "Same status as bit 5."),
		ResolveStateModel5(7, "core-count reconfiguration supported", (State4)0, (StateKind)0, "The gate is real in the reference code; the user-facing feature it protects is inferred, so no product feature consumes it."),
		ResolveStateModel5(8, "LN2 mode supported", (State4)0, (StateKind)0, "Exists only in the newest reference build.")
	};

	internal static IReadOnlyList<StateModel5> GetStateModel5()
	{
		return _stateModel5Array;
	}

	internal static IReadOnlyList<StateModel5> CreateStateModel5()
	{
		return Array.FindAll(_stateModel5Array, (StateModel5 stateModel53) => stateModel53.State == (State4)0);
	}

	internal static bool TryGetValue(StateKind stateKind, out StateModel5 stateModel5)
	{
		StateModel5[] stateModel5Array = _stateModel5Array;
		int num = 0;
		StateModel5 stateModel6;
		while (true)
		{
			if (num < stateModel5Array.Length)
			{
				stateModel6 = stateModel5Array[num];
				if (stateModel6.GetStateKind() == stateKind && stateKind != 0)
				{
					break;
				}
				num++;
				continue;
			}
			stateModel5 = null;
			return false;
		}
		stateModel5 = stateModel6;
		return true;
	}

	internal static SubEntry ResolveSubEntry(uint value)
	{
		SubEntry subEntry = new SubEntry();
		subEntry.SetNumber(value);
		subEntry.SetFlag((value & 1) != 0);
		subEntry.SetFlagBoolean((value & 2) != 0);
		subEntry.SetFlag2((value & 4) != 0);
		subEntry.SetFlag3((value & 0x10) != 0);
		subEntry.SetFlag4((value & 0x80) != 0);
		subEntry.SetFlag5((value & 0x100) != 0);
		subEntry.SetNumberUInt32(value & 0x68u);
		return subEntry;
	}

	internal static string SetFirmwareCapability(uint value)
	{
		SubEntry subEntry = ResolveSubEntry(value);
		return $"raw=0x{value:X8}; manual_oc={FormatText(subEntry.GetFlag())}; limits={FormatText(subEntry.GetFlag2())}; " + "co_scalar_boost=" + FormatText(subEntry.GetFlag3()) + "; gfx_oc=" + FormatText(subEntry.GetFlag4()) + "; core_reconfig=" + FormatText(subEntry.GetFlag5()) + "; ln2=" + FormatText(subEntry.GetFlag6()) + "; " + $"unresolved_bits=0x{subEntry.GetUInt322():X8}";
	}

	private static string FormatText(bool enabled)
	{
		if (!enabled)
		{
			return "0";
		}
		return "1";
	}

	private static StateModel5 ResolveStateModel5(int value, string text, State4 state4, StateKind stateKind, string text4)
	{
		StateModel5 stateModel = new StateModel5();
		stateModel.SetNumber(value);
		stateModel.SetText(text);
		stateModel.State = state4;
		stateModel.SetStateKind(stateKind);
		stateModel.SetTextString(text4);
		return stateModel;
	}
}
