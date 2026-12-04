using System.Collections.Generic;

namespace BoosterX.Core;

internal sealed class ServicesViewGroupModelsModel : ObservableViewModelBase
{
	private string _headerText;

	private string _descText;

	private List<ServicesViewGroupNameViewModel> _servicesViewGroupModels;

	public List<ServicesViewGroupNameViewModel> ServicesViewGroupModels
	{
		get
		{
			return _servicesViewGroupModels;
		}
		set
		{
			if (!object.Equals(value, _servicesViewGroupModels))
			{
				_servicesViewGroupModels = value;
				OnPropertyChanged("ServicesViewGroupModels");
			}
		}
	}

	public string HeaderText
	{
		get
		{
			return _headerText;
		}
		set
		{
			if (!value.IsNullOrEmptyOrLiteralNull())
			{
				_headerText = LocalizationService.GetString(value);
				OnPropertyChanged("HeaderText");
			}
		}
	}

	public string DescText
	{
		get
		{
			return _descText;
		}
		set
		{
			if (!value.IsNullOrEmptyOrLiteralNull())
			{
				_descText = LocalizationService.GetString(value);
				OnPropertyChanged("DescText");
			}
		}
	}
}
