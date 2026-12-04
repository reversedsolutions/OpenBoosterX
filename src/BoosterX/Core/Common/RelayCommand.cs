using System;
using System.Windows.Input;

namespace BoosterX.Core;

public sealed class RelayCommand : ICommand
{
	private readonly Action<object> _callback;

	private readonly Func<object, bool> _selector;

	public event EventHandler CanExecuteChanged
	{
		add
		{
			CommandManager.RequerySuggested += value;
		}
		remove
		{
			CommandManager.RequerySuggested -= value;
		}
	}

	public RelayCommand(Action<object> callback, Func<object, bool> selector = null)
	{
		_callback = callback;
		_selector = selector;
	}

	public RelayCommand()
	{
	}

	public bool CanExecute(object value)
	{
		if (_selector != null)
		{
			return _selector(value);
		}
		return true;
	}

	bool ICommand.CanExecute(object value)
	{

		return this.CanExecute(value);
	}

	public void Execute(object value)
	{
		_callback(value);
	}

	void ICommand.Execute(object value)
	{

		this.Execute(value);
	}
}
