using System.Windows.Media;
using BoosterX.Modules.Common.Utils.UI;

namespace BoosterX.Core;

internal sealed class IsCurrentModel : ObservableViewModelBase
{
	private bool _isCurrent;

	private ValueTypesDto _valueHandler;

	private bool _myFontFamily;

	public bool IsCurrent
	{
		get
		{
			return _isCurrent;
		}
		internal set
		{
			_isCurrent = value;
			OnPropertyChanged("IsCurrent");
		}
	}

	public FontFamily MyFontFamily
	{
		get
		{
			if (!_myFontFamily)
			{
				return VisualUtils.HiddenFontFamily;
			}
			return VisualUtils.GetGlobalFontFamily();
		}
	}

	public string ValueHandler => _valueHandler.Name;

	public bool ContainsOpt => _valueHandler.IsEnabled;

	public bool ContainsOn => _valueHandler.IsEnabled2;

	public bool ContainsOff => _valueHandler.IsEnabled3;

	public bool ContainsBest => _valueHandler.IsEnabled4;

	public bool ContainsDefault => _valueHandler.IsEnabled5;

	internal IsCurrentModel(ValueTypesDto valueTypesDto, bool flag)
	{
		_valueHandler = valueTypesDto;
		_myFontFamily = flag;
	}
}
