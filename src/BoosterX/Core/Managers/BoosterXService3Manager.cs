using System;

namespace BoosterX.Core;

public abstract class BoosterXService3Manager<T> : BoosterX.Core.IBoosterXService3<T>, IBoosterXService4
{
	private Action<BoosterX.Core.IBoosterXService3<T>, T> _callback;

	private Action<string, ProcessOption> _callback2;

	private string _text;

	private bool? _boolean;

	public bool? GetBoolean()
	{
		return _boolean;
	}

	private void SetNullable(bool? enabled)
	{
		_boolean = enabled;
	}

	protected void SetAction(Action<BoosterX.Core.IBoosterXService3<T>, T> callback)
	{
		_callback = callback;
	}

	public void RunAction(T item)
	{
		Validate(item);
	}

	void BoosterX.Core.IBoosterXService3<T>.RunAction(T item)
	{

		this.RunAction(item);
	}

	public bool Validate(T item)
	{
		using (AppLogger.BeginSuppressedScope())
		{
			SetNullable(false);
			string text = "Tweak.Run; type=" + GetType().FullName + "; name=" + (GetText() ?? "<none>");
			using (AppLogger.LogErrorString(text))
			{
				try
				{
					if (_callback == null)
					{
						throw new InvalidOperationException("Tweak has no execution function.");
					}
					_callback(this, item);
					SetNullable(true);
				}
				catch (Exception ex)
				{
					AppLogger.LogTiming("FAILED " + text + "; exception=" + ex.GetType().FullName + "; message=" + ex.Message);
					AppLogger.LogError(ex, "Tweak error");
				}
				return GetBoolean().GetValueOrDefault();
			}
		}
	}

	public void SetString(Action<string, ProcessOption> callback)
	{
		_callback2 = callback;
	}

	void IBoosterXService4.SetString(Action<string, ProcessOption> callback)
	{

		this.SetString(callback);
	}

	protected void SetText(string value)
	{
		_text = value;
	}

	public string GetText()
	{
		return _text;
	}

	string IBoosterXService4.GetText()
	{

		return this.GetText();
	}

	public void RunAction2(string value, ProcessOption processOption = (ProcessOption)1)
	{
		_callback2?.Invoke(value, processOption);
	}

	void IBoosterXService4.RunAction2(string value, ProcessOption processOption = (ProcessOption)1)
	{

		this.RunAction2(value, processOption);
	}
}
