using System;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;
using BoosterX.Modules.Common.Utils.UI;
using BoosterX.Modules.Tweaking.Modules.Nvidia;

namespace BoosterX.Core;

internal sealed class MarginModel3 : ObservableViewModelBase
{
	public Type TargetType;

	public bool IsEnabled;

	public BasicSettingsSvgService.NameItem NameItem;

	public Thickness Margin2;

	public DrawingImage Icon2;

	private string _name;

	public string Desc2;

	private bool _toApply;

	private string _statusText = string.Empty;

	private SolidColorBrush _statusColor = VisualUtils.mainColor;

	private double _statusOpacity;

	public Thickness Margin
	{
		get
		{
			return Margin2;
		}
		set
		{
			Margin2 = value;
			OnPropertyChanged("Margin");
		}
	}

	public DrawingImage Icon
	{
		get
		{
			return Icon2;
		}
		set
		{
			Icon2 = value;
			OnPropertyChanged("Icon");
		}
	}

	public string Name
	{
		get
		{
			return _name;
		}
		set
		{
			_name = value;
			OnPropertyChanged("Name");
		}
	}

	public string Desc
	{
		get
		{
			return Desc2;
		}
		set
		{
			Desc2 = value;
			OnPropertyChanged("Desc");
		}
	}

	public bool ToApply
	{
		get
		{
			return _toApply;
		}
		set
		{
			_toApply = value;
			if (IsEnabled)
			{
				RunActionString(value ? LocalizationService.GetString("willbeinstalled") : LocalizationService.GetString("willnotbeinstalled"), value ? VisualUtils.mainColor : VisualUtils.redColor);
			}
			else
			{
				RunActionString(value ? LocalizationService.GetString("WillBeApplied") : LocalizationService.GetString("WillNotBeAppied"), value ? VisualUtils.mainColor : VisualUtils.redColor);
			}
			OnPropertyChanged("ToApply");
		}
	}

	public string StatusText
	{
		get
		{
			return _statusText;
		}
		set
		{
			_statusText = value;
			OnPropertyChanged("StatusText");
		}
	}

	public SolidColorBrush StatusColor
	{
		get
		{
			return _statusColor;
		}
		set
		{
			_statusColor = value;
			OnPropertyChanged("StatusColor");
		}
	}

	public double StatusOpacity
	{
		get
		{
			return _statusOpacity;
		}
		set
		{
			_statusOpacity = value;
			OnPropertyChanged("StatusOpacity");
		}
	}

	public MarginModel3(Type type, DrawingImage drawingImage = null, string text2 = "", string text3 = "", bool flag4 = false)
	{
		if (type != null)
		{
			TargetType = type;
			Margin = new Thickness(0.0, 0.0, 0.0, 0.0);
			NameItem = BasicSettingsSvgService.GetNameItem().First((BasicSettingsSvgService.NameItem nameItem2) => nameItem2.GetType() == type);
			Name = NameItem.Name;
			Icon = NameItem.Icon;
		}
		else
		{
			Margin = new Thickness(20.0, 0.0, 0.0, 0.0);
			Icon = drawingImage;
			Name = text2;
		}
		Desc = text3;
		IsEnabled = flag4;
		ToApply = true;
	}

	private async void RunActionString(string value, SolidColorBrush brush)
	{
		while (StatusOpacity != 0.0)
		{
			StatusOpacity -= 0.1;
			if (StatusOpacity < 0.05)
			{
				StatusOpacity = 0.0;
			}
			await Task.Delay(10);
		}
		StatusColor = brush;
		StatusText = value;
		while (StatusOpacity != 1.0)
		{
			StatusOpacity += 2.0 / 15.0;
			if (StatusOpacity > 0.95)
			{
				StatusOpacity = 1.0;
			}
			await Task.Delay(10);
		}
	}
}
