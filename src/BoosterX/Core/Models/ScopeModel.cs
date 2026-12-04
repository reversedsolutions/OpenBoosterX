using System;

namespace BoosterX.Core;

internal sealed class ScopeModel
{
	private int? _nullable;

	private string _text = "Unavailable";

	private DateTime? _timestamp;

	private string _text2 = "Unknown";

	public State6 State { get; set; }

	public string Scope { get; set; }

	public int? GetNullable()
	{
		return _nullable;
	}

	public void SetInt32(int? value)
	{
		_nullable = value;
	}

	public string GetText()
	{
		return _text;
	}

	public void SetText(string value)
	{
		_text = value;
	}

	public DateTime? GetNullable2()
	{
		return _timestamp;
	}

	public void SetDateTime(DateTime? timestamp)
	{
		_timestamp = timestamp;
	}

	public string GetText2()
	{
		return _text2;
	}

	public void SetTextString(string value)
	{
		_text2 = value;
	}

	internal bool Validate()
	{
		State6 state = State;
		bool flag = (uint)state <= 1u;
		return !flag;
	}

	internal static ScopeModel Create(string value, string text, string text2)
	{
		ScopeModel scopeModel = new ScopeModel();
		scopeModel.State = (State6)0;
		scopeModel.SetText(value);
		scopeModel.Scope = text2;
		scopeModel.SetTextString(text);
		return scopeModel;
	}

	internal static ScopeModel CreateInt32(int value, string text, string text2, DateTime? timestamp, string text4)
	{
		ScopeModel scopeModel = new ScopeModel();
		scopeModel.State = ((value == 0) ? ((State6)5) : ((State6)6));
		scopeModel.SetInt32(value);
		scopeModel.SetText(text);
		scopeModel.Scope = text2;
		scopeModel.SetDateTime(timestamp);
		scopeModel.SetTextString(text4);
		return scopeModel;
	}

	internal static ScopeModel CreateState6(State6 state6, string text, string text2, string text3)
	{
		ScopeModel scopeModel = new ScopeModel();
		scopeModel.State = state6;
		scopeModel.SetText(text);
		scopeModel.Scope = text2;
		scopeModel.SetTextString(text3);
		return scopeModel;
	}
}
