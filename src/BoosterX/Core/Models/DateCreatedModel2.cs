using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using BoosterX.Modules.Common.Utils.UI;

namespace BoosterX.Core;

internal sealed class DateCreatedModel2 : ObservableViewModelBase
{
	private readonly DateCreatedModel _dateCreated;

	private readonly LanguageModel _content;

	private Visibility _buttonsVisibility;

	public string DateCreated
	{
		get
		{
			_ = _dateCreated.DateCreated;
			return _dateCreated.DateCreated.ToString("dd/MM/yyyy").Replace('/', '.');
		}
	}

	public string Name
	{
		get
		{
			if (_dateCreated.Name != null && _dateCreated.Name != string.Empty)
			{
				return _dateCreated.Name;
			}
			return "UPDATE";
		}
	}

	public string Creator
	{
		get
		{
			if (_dateCreated.Creator != null && _dateCreated.Creator != string.Empty)
			{
				return _dateCreated.Creator;
			}
			return "Developer";
		}
	}

	public string Content
	{
		get
		{
			if (_content != null && _content.Content != string.Empty)
			{
				return _content.Content;
			}
			return LocalizationService.GetString("unknownerror");
		}
	}

	public SolidColorBrush Color
	{
		get
		{
			if (_content != null && _content.Color != null && _content.Color != string.Empty)
			{
				return new SolidColorBrush((Color)ColorConverter.ConvertFromString(_content.Color));
			}
			return VisualUtils.mainColor3;
		}
	}

	public Visibility ButtonsVisibility
	{
		get
		{
			return _buttonsVisibility;
		}
		set
		{
			_buttonsVisibility = value;
			OnPropertyChanged("ButtonsVisibility");
		}
	}

	public List<StyleModel2> Buttons
	{
		get
		{
			if (_dateCreated.Buttons != null && _dateCreated.Buttons.Count() != 0)
			{
				List<StyleModel2> list = new List<StyleModel2>();
				_dateCreated.Buttons.ForEach(delegate(StyleModel styleModel5)
				{
					list.Add(new StyleModel2(styleModel5));
				});
				return list;
			}
			_buttonsVisibility = Visibility.Collapsed;
			return new List<StyleModel2>();
		}
	}

	public DateCreatedModel2(DateCreatedModel dateCreatedModel)
	{
		_dateCreated = dateCreatedModel;
		_content = dateCreatedModel.Contents.FirstOrDefault((LanguageModel languageModel3) => languageModel3.Language == LocalizationService.GetString("CurrentLocalization"));
		OnPropertyChanged(".ctor");
	}
}
