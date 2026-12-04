using System.Windows.Media;

namespace BoosterX.Core;

internal sealed class QuestionModel : ObservableViewModelBase
{
	private string _image;

	private bool _isChecked;

	private string _mainButton;

	private string _redButton;

	public string Name { get; set; }

	public string Question => LocalizationService.GetString(Name);

	public string Description => LocalizationService.GetString(Name + "Desc");

	public string Nuance => LocalizationService.GetString(Name + "Nuances");

	public string Image
	{
		get
		{
			return _image;
		}
		set
		{
			_image = value;
			OnPropertyChanged("Image");
		}
	}

	public bool IsChecked
	{
		get
		{
			return _isChecked;
		}
		set
		{
			_isChecked = value;
			OnPropertyChanged("IsChecked");
		}
	}

	public string MainButton
	{
		get
		{
			return LocalizationService.GetString(_mainButton);
		}
		set
		{
			_mainButton = value;
			OnPropertyChanged("MainButton");
		}
	}

	public string RedButton
	{
		get
		{
			return LocalizationService.GetString(_redButton);
		}
		set
		{
			_redButton = value;
			OnPropertyChanged("RedButton");
		}
	}

	public Color Grad1 { get; set; }

	public Color Grad2 { get; set; }

	public Color Grad3 { get; set; }
}
