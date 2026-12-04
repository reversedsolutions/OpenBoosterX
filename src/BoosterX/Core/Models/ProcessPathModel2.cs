using System;
using System.Threading.Tasks;
using System.Windows.Input;
using System.Windows.Media.Imaging;

namespace BoosterX.Core;

internal sealed class ProcessPathModel2 : ObservableViewModelBase
{
	private readonly Action<ProcessPathModel2> _callback;

	private bool _isAdded;

	private string _name = string.Empty;

	private BitmapSource _icon;

	public string ProcessPath { get; set; } = string.Empty;


	public string ExeName { get; set; } = string.Empty;


	public string Name
	{
		get
		{
			return _name;
		}
		set
		{
			if (SetProperty(ref _name, value, "Name", null, Array.Empty<string>()))
			{
				RunAction2();
			}
		}
	}

	public string FoundIn { get; set; } = string.Empty;


	public AppMode ProcessType { get; }

	public string ProcessTypeDisplay => ProcessType.ToString();

	public BitmapSource Icon
	{
		get
		{
			return _icon;
		}
		set
		{
			SetProperty(ref _icon, value, "Icon", null, Array.Empty<string>());
		}
	}

	public bool IsAdded
	{
		get
		{
			return _isAdded;
		}
		set
		{
			SetProperty(ref _isAdded, value, "IsAdded", CommandManager.InvalidateRequerySuggested, Array.Empty<string>());
		}
	}

	public RelayCommand AddCommand { get; }

	public ProcessPathModel2(Action<ProcessPathModel2> callback, AppMode appMode)
	{
		_callback = callback ?? throw new ArgumentNullException("addCallback");
		ProcessType = appMode;
		AddCommand = new RelayCommand(ExecuteAdd, CanExecuteAdd);
	}

	public void RunAction2()
	{
		UpdateAsync3().ApplyTask(flag: false);
	}

	private async Task UpdateAsync3()
	{
		try
		{
			Icon = await FileUtilsService.UpdateUiAsync(ProcessPath);
			if (ProcessType == AppMode.Game)
			{
				string text = await HttpService3.WriteFileAsync(Name);
				if (text != null)
				{
					Icon = FileUtilsService.UpdateUi(text);
				}
			}
		}
		catch
		{
		}
	}

	private void ExecuteAdd(object value)
	{
		_callback(this);
	}

	private bool CanExecuteAdd(object value)
	{
		return !IsAdded;
	}
}
