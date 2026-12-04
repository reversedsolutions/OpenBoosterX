using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Threading;

namespace BoosterX.Core;

public abstract class ObservableViewModelBase : INotifyPropertyChanged
{
	[CompilerGenerated]
	private sealed class LocalClosure
	{
		public ObservableViewModelBase ObservableViewModelBase;

		public PropertyChangedEventArgs PropertyChangedEventArgs;

		internal void RunAction()
		{
			ObservableViewModelBase._propertyChangedHandlers?.Invoke(ObservableViewModelBase, PropertyChangedEventArgs);
		}

		internal void RunAction2(object value3)
		{
			RunAction();
		}
	}

	private PropertyChangedEventHandler _propertyChangedHandlers;

	private readonly SynchronizationContext _synchronizationContext;

	public event PropertyChangedEventHandler PropertyChanged
	{
		[CompilerGenerated]
		add
		{
			PropertyChangedEventHandler propertyChangedEventHandler = _propertyChangedHandlers;
			PropertyChangedEventHandler propertyChangedEventHandler2;
			do
			{
				propertyChangedEventHandler2 = propertyChangedEventHandler;
				PropertyChangedEventHandler value2 = (PropertyChangedEventHandler)Delegate.Combine(propertyChangedEventHandler2, value);
				propertyChangedEventHandler = Interlocked.CompareExchange(ref _propertyChangedHandlers, value2, propertyChangedEventHandler2);
			}
			while ((object)propertyChangedEventHandler != propertyChangedEventHandler2);
		}
		[CompilerGenerated]
		remove
		{
			PropertyChangedEventHandler propertyChangedEventHandler = _propertyChangedHandlers;
			PropertyChangedEventHandler propertyChangedEventHandler2;
			do
			{
				propertyChangedEventHandler2 = propertyChangedEventHandler;
				PropertyChangedEventHandler value2 = (PropertyChangedEventHandler)Delegate.Remove(propertyChangedEventHandler2, value);
				propertyChangedEventHandler = Interlocked.CompareExchange(ref _propertyChangedHandlers, value2, propertyChangedEventHandler2);
			}
			while ((object)propertyChangedEventHandler != propertyChangedEventHandler2);
		}
	}

	protected internal ObservableViewModelBase()
	{
		_synchronizationContext = SynchronizationContext.Current ?? new SynchronizationContext();
	}

	protected internal void OnPropertyChanged([CallerMemberName] string propertyName = null)
	{
		LocalClosure closure0 = new LocalClosure();
		closure0.ObservableViewModelBase = this;
		closure0.PropertyChangedEventArgs = new PropertyChangedEventArgs(propertyName);
		if (SynchronizationContext.Current == _synchronizationContext)
		{
			closure0.RunAction();
			return;
		}
		_synchronizationContext.Post(delegate
		{
			closure0.RunAction();
		}, null);
	}

	protected bool SetProperty<T>(ref T item, T item2, string text2, Action callback, string[] values)
	{
		if (EqualityComparer<T>.Default.Equals(item, item2))
		{
			return false;
		}
		item = item2;
		OnPropertyChanged(text2);
		if (values != null)
		{
			foreach (string propertyName in values)
			{
				OnPropertyChanged(propertyName);
			}
		}
		callback?.Invoke();
		return true;
	}

	protected internal void RunActionString(string[] values)
	{
		if (values != null)
		{
			foreach (string propertyName in values)
			{
				OnPropertyChanged(propertyName);
			}
		}
	}
}
