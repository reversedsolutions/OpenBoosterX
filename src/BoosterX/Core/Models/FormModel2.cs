using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace BoosterX.Core;

[CompilerGenerated]
internal sealed class FormModel2<T, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14>
{
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private readonly T __value;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private readonly T1 _t1;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private readonly T2 _t2;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private readonly T3 _t3;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private readonly T4 _t4;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private readonly T5 _t5;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private readonly T6 _t6;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private readonly T7 _t7;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private readonly T8 _t8;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private readonly T9 _t9;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private readonly T10 _t10;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private readonly T11 _t11;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private readonly T12 _t12;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private readonly T13 _t13;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private readonly T14 _t14;

	public T Form => __value;

	public T1 QuestionId => _t1;

	public T2 QuestionType => _t2;

	public T3 Prompt => _t3;

	public T4 Help => _t4;

	public T5 VarStoreId => _t5;

	public T6 VarStoreInfo => _t6;

	public T7 WidthBits => _t7;

	public T8 Min => _t8;

	public T9 Max => _t9;

	public T10 Step => _t10;

	public T11 SchemaWritable => _t11;

	public T12 Options => _t12;

	public T13 Defaults => _t13;

	public T14 Conditions => _t14;

	[DebuggerHidden]
	public FormModel2(T Form, T1 QuestionId, T2 QuestionType, T3 Prompt, T4 Help, T5 VarStoreId, T6 VarStoreInfo, T7 WidthBits, T8 Min, T9 Max, T10 Step, T11 SchemaWritable, T12 Options, T13 Defaults, T14 Conditions)
	{
		__value = Form;
		_t1 = QuestionId;
		_t2 = QuestionType;
		_t3 = Prompt;
		_t4 = Help;
		_t5 = VarStoreId;
		_t6 = VarStoreInfo;
		_t7 = WidthBits;
		_t8 = Min;
		_t9 = Max;
		_t10 = Step;
		_t11 = SchemaWritable;
		_t12 = Options;
		_t13 = Defaults;
		_t14 = Conditions;
	}

	[DebuggerHidden]
	public override bool Equals(object value)
	{
		BoosterX.Core.FormModel2<T, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14> formModel = value as BoosterX.Core.FormModel2<T, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14>;
		if (this != formModel)
		{
			if (formModel != null && EqualityComparer<T>.Default.Equals(__value, formModel.__value) && EqualityComparer<T1>.Default.Equals(_t1, formModel._t1) && EqualityComparer<T2>.Default.Equals(_t2, formModel._t2) && EqualityComparer<T3>.Default.Equals(_t3, formModel._t3) && EqualityComparer<T4>.Default.Equals(_t4, formModel._t4) && EqualityComparer<T5>.Default.Equals(_t5, formModel._t5) && EqualityComparer<T6>.Default.Equals(_t6, formModel._t6) && EqualityComparer<T7>.Default.Equals(_t7, formModel._t7) && EqualityComparer<T8>.Default.Equals(_t8, formModel._t8) && EqualityComparer<T9>.Default.Equals(_t9, formModel._t9) && EqualityComparer<T10>.Default.Equals(_t10, formModel._t10) && EqualityComparer<T11>.Default.Equals(_t11, formModel._t11) && EqualityComparer<T12>.Default.Equals(_t12, formModel._t12) && EqualityComparer<T13>.Default.Equals(_t13, formModel._t13))
			{
				return EqualityComparer<T14>.Default.Equals(_t14, formModel._t14);
			}
			return false;
		}
		return true;
	}

	[DebuggerHidden]
	public override int GetHashCode()
	{
		return ((((((((((((((2035727794 + EqualityComparer<T>.Default.GetHashCode(__value)) * -1521134295 + EqualityComparer<T1>.Default.GetHashCode(_t1)) * -1521134295 + EqualityComparer<T2>.Default.GetHashCode(_t2)) * -1521134295 + EqualityComparer<T3>.Default.GetHashCode(_t3)) * -1521134295 + EqualityComparer<T4>.Default.GetHashCode(_t4)) * -1521134295 + EqualityComparer<T5>.Default.GetHashCode(_t5)) * -1521134295 + EqualityComparer<T6>.Default.GetHashCode(_t6)) * -1521134295 + EqualityComparer<T7>.Default.GetHashCode(_t7)) * -1521134295 + EqualityComparer<T8>.Default.GetHashCode(_t8)) * -1521134295 + EqualityComparer<T9>.Default.GetHashCode(_t9)) * -1521134295 + EqualityComparer<T10>.Default.GetHashCode(_t10)) * -1521134295 + EqualityComparer<T11>.Default.GetHashCode(_t11)) * -1521134295 + EqualityComparer<T12>.Default.GetHashCode(_t12)) * -1521134295 + EqualityComparer<T13>.Default.GetHashCode(_t13)) * -1521134295 + EqualityComparer<T14>.Default.GetHashCode(_t14);
	}

	[DebuggerHidden]
	public override string ToString()
	{
		object[] array = new object[15];
		T _value = __value;
		array[0] = ((_value != null) ? _value.ToString() : null);
		T1 t = _t1;
		array[1] = ((t != null) ? t.ToString() : null);
		T2 t2 = _t2;
		array[2] = ((t2 != null) ? t2.ToString() : null);
		T3 t3 = _t3;
		array[3] = ((t3 != null) ? t3.ToString() : null);
		T4 t4 = _t4;
		array[4] = ((t4 != null) ? t4.ToString() : null);
		T5 t5 = _t5;
		array[5] = ((t5 != null) ? t5.ToString() : null);
		T6 t6 = _t6;
		array[6] = ((t6 != null) ? t6.ToString() : null);
		T7 t7 = _t7;
		array[7] = ((t7 != null) ? t7.ToString() : null);
		T8 t8 = _t8;
		array[8] = ((t8 != null) ? t8.ToString() : null);
		T9 t9 = _t9;
		array[9] = ((t9 != null) ? t9.ToString() : null);
		T10 t10 = _t10;
		array[10] = ((t10 != null) ? t10.ToString() : null);
		T11 t11 = _t11;
		array[11] = ((t11 != null) ? t11.ToString() : null);
		T12 t12 = _t12;
		array[12] = ((t12 != null) ? t12.ToString() : null);
		T13 t13 = _t13;
		array[13] = ((t13 != null) ? t13.ToString() : null);
		T14 t14 = _t14;
		array[14] = ((t14 != null) ? t14.ToString() : null);
		return string.Format(null, "{{ Form = {0}, QuestionId = {1}, QuestionType = {2}, Prompt = {3}, Help = {4}, VarStoreId = {5}, VarStoreInfo = {6}, WidthBits = {7}, Min = {8}, Max = {9}, Step = {10}, SchemaWritable = {11}, Options = {12}, Defaults = {13}, Conditions = {14} }}", array);
	}
}
