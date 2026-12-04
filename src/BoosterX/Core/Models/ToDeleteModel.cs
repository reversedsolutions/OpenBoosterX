using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Media;
using BoosterX.Modules.Common.Utils.UI;

namespace BoosterX.Core;

internal sealed class ToDeleteModel<T> : ObservableViewModelBase where T : CleanUpService
{
	private readonly ObservableCollection<T> _items;

	private readonly Func<string> _selector;

	private CancellationTokenSource _cts = new CancellationTokenSource();

	private bool _toDelete;

	private bool _isEnabled2;

	private string _text;

	private SolidColorBrush _statusForeground;

	private double _amount;

	public bool ToDelete
	{
		get
		{
			return _toDelete;
		}
		set
		{
			if (_isEnabled2 || _toDelete == value)
			{
				return;
			}
			if (value && _items.Count == 0)
			{
				OnPropertyChanged("ToDelete");
				return;
			}
			_toDelete = value;
			OnPropertyChanged("ToDelete");
			T[] array = _items.ToArray();
			for (int i = 0; i < array.Length; i++)
			{
				array[i].ToDelete = value;
			}
			RunAction2();
		}
	}

	public string Status
	{
		get
		{
			return _text;
		}
		private set
		{
			SetProperty(ref _text, value, "Status", null, Array.Empty<string>());
		}
	}

	public SolidColorBrush StatusForeground
	{
		get
		{
			return _statusForeground;
		}
		private set
		{
			SetProperty(ref _statusForeground, value, "StatusForeground", null, Array.Empty<string>());
		}
	}

	public double StatusOpacity
	{
		get
		{
			return _amount;
		}
		private set
		{
			SetProperty(ref _amount, value, "StatusOpacity", null, Array.Empty<string>());
		}
	}

	internal ToDeleteModel(ObservableCollection<T> observableCollection, Func<string> selector)
	{
		_items = observableCollection;
		_selector = selector;
		_text = _selector();
		_statusForeground = VisualUtils.grayColor;
		_amount = 1.0;
	}

	internal void RunAction2()
	{
		if (_items.Count == 0 && _toDelete)
		{
			_isEnabled2 = true;
			_toDelete = false;
			OnPropertyChanged("ToDelete");
			_isEnabled2 = false;
		}
		string value = (_toDelete ? LocalizationService.GetString("willbecleanedplural") : _selector());
		SolidColorBrush brush = (_toDelete ? VisualUtils.mainColor : VisualUtils.grayColor);
		UpdateAsyncString(value, brush);
	}

	private async Task UpdateAsyncString(string value, SolidColorBrush brush)
	{
		_cts.Cancel();
		_cts.Dispose();
		_cts = new CancellationTokenSource();
		CancellationToken token = _cts.Token;
		try
		{
			while (!(StatusOpacity <= 0.0))
			{
				StatusOpacity = Math.Max(0.0, StatusOpacity - 0.1);
				await Task.Delay(10, token);
			}
			StatusForeground = brush;
			Status = value;
			while (StatusOpacity < 1.0)
			{
				StatusOpacity = Math.Min(1.0, StatusOpacity + 2.0 / 15.0);
				await Task.Delay(10, token);
			}
		}
		catch (OperationCanceledException) when (token.IsCancellationRequested)
		{
		}
	}
}
