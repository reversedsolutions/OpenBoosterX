using System.Collections.Generic;
using System.Linq;
using Material.Icons;

namespace BoosterX.Core;

public sealed class DescriptionModel5 : ObservableViewModelBase
{
	private FilePathModel _filePathModel;

	private string _name;

	public bool IsChecked2 = true;

	private bool _isChecked;

	private List<NameModel7> _cVars;

	private MaterialIconKind _materialIconKind;

	public string Name
	{
		get
		{
			return LocalizationService.GetString(_name);
		}
		set
		{
			_name = value;
			OnPropertyChanged("Name");
		}
	}

	public string Description => LocalizationService.GetString(_name + "Desc");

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
			if (IsChecked2)
			{
				IsChecked2 = false;
			}
			else if (value)
			{
				RunAction2();
			}
			else
			{
				RunAction3();
			}
		}
	}

	public List<NameModel7> CVars
	{
		get
		{
			return _cVars;
		}
		set
		{
			_cVars = value;
			RunAction4();
			OnPropertyChanged("CVars");
		}
	}

	public MaterialIconKind Icon
	{
		get
		{
			return GetMaterialIconKind();
		}
		set
		{
			SetMaterialIconKind(value);
			OnPropertyChanged("Icon");
		}
	}

	public DescriptionModel5(FilePathModel filePathModel)
	{
		_filePathModel = filePathModel;
	}

	private void RunAction2()
	{
		CVars.ForEach(ApplyNameModel7);
	}

	private void RunAction3()
	{
		CVars.ForEach(ApplyNameModel72);
	}

	public void RunAction4()
	{
		List<NameModel7> list = _filePathModel.List;
		if (list != null && list.Count != 0)
		{
			IsChecked = CVars.Any((NameModel7 nameModel74) => list.Any((NameModel7 nameModel72) => nameModel72 == nameModel74));
		}
		else
		{
			IsChecked = false;
		}
	}

	private MaterialIconKind GetMaterialIconKind()
	{
		return _materialIconKind;
	}

	private void SetMaterialIconKind(MaterialIconKind materialIconKind)
	{
		_materialIconKind = materialIconKind;
	}

	private void ApplyNameModel7(NameModel7 nameModel7)
	{
		_filePathModel.AddEntry(nameModel7);
	}

	private void ApplyNameModel72(NameModel7 nameModel7)
	{
		_filePathModel.RemoveEntry(nameModel7);
	}
}
