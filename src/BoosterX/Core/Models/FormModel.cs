using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace BoosterX.Core;

[CompilerGenerated]
internal sealed class FormModel<T, T1, T2, T3, T4, T5>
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

	public T Form => __value;

	public T1 Prompt => _t1;

	public T2 TargetFormId => _t2;

	public T3 TargetQuestionId => _t3;

	public T4 TargetFormSetGuid => _t4;

	public T5 Conditions => _t5;

	[DebuggerHidden]
	public FormModel(T Form, T1 Prompt, T2 TargetFormId, T3 TargetQuestionId, T4 TargetFormSetGuid, T5 Conditions)
	{
		__value = Form;
		_t1 = Prompt;
		_t2 = TargetFormId;
		_t3 = TargetQuestionId;
		_t4 = TargetFormSetGuid;
		_t5 = Conditions;
	}

	[DebuggerHidden]
	public override bool Equals(object value)
	{
		BoosterX.Core.FormModel<T, T1, T2, T3, T4, T5> formModel = value as BoosterX.Core.FormModel<T, T1, T2, T3, T4, T5>;
		if (this != formModel)
		{
			if (formModel != null && EqualityComparer<T>.Default.Equals(__value, formModel.__value) && EqualityComparer<T1>.Default.Equals(_t1, formModel._t1) && EqualityComparer<T2>.Default.Equals(_t2, formModel._t2) && EqualityComparer<T3>.Default.Equals(_t3, formModel._t3) && EqualityComparer<T4>.Default.Equals(_t4, formModel._t4))
			{
				return EqualityComparer<T5>.Default.Equals(_t5, formModel._t5);
			}
			return false;
		}
		return true;
	}

	[DebuggerHidden]
	public override int GetHashCode()
	{
		return (((((1739801022 + EqualityComparer<T>.Default.GetHashCode(__value)) * -1521134295 + EqualityComparer<T1>.Default.GetHashCode(_t1)) * -1521134295 + EqualityComparer<T2>.Default.GetHashCode(_t2)) * -1521134295 + EqualityComparer<T3>.Default.GetHashCode(_t3)) * -1521134295 + EqualityComparer<T4>.Default.GetHashCode(_t4)) * -1521134295 + EqualityComparer<T5>.Default.GetHashCode(_t5);
	}

	[DebuggerHidden]
	public override string ToString()
	{
		object[] array = new object[6];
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
		return string.Format(null, "{{ Form = {0}, Prompt = {1}, TargetFormId = {2}, TargetQuestionId = {3}, TargetFormSetGuid = {4}, Conditions = {5} }}", array);
	}
}
