using System.Windows;
using System.Windows.Media;
using BoosterX.Modules.Common.Utils.UI;

namespace BoosterX.Core;

internal sealed class DisplayValueModel
{
	private static class SubEntry
	{
		internal static readonly SolidColorBrush _solidColorBrush = VisualUtils.transparentFrozenBrush;

		internal static readonly SolidColorBrush _solidColorBrush2 = VisualUtils.whiteFrozenBrush;

		internal static readonly SolidColorBrush _solidColorBrush3 = VisualUtils.mainColorFrozenBrush;

		internal static readonly SolidColorBrush _solidColorBrush4 = VisualUtils.CreateSolidColorBrush(Color.FromRgb(224, 86, 86));

		internal static readonly SolidColorBrush _solidColorBrush5 = VisualUtils.CreateSolidColorBrush(Color.FromRgb(143, 150, 168));

		internal static readonly SolidColorBrush _solidColorBrush6 = VisualUtils.CreateSolidColorBrush(VisualUtils.darkComboColorAsColor);
	}

	private DisplayValueKind2 _displayValueKind2;

	private DisplayValueKind _displayValueKind;

	public string DisplayValue { get; set; } = "—";


	public string ToolTip { get; set; }

	public Brush Background
	{
		get
		{
			DisplayValueKind2 displayValueKind = GetDisplayValueKind2();
			if ((uint)(displayValueKind - 1) > 2u)
			{
				return SubEntry._solidColorBrush;
			}
			return SubEntry._solidColorBrush6;
		}
	}

	public Brush BorderBrush => SubEntry._solidColorBrush;

	public Thickness BorderThickness => new Thickness(0.0);

	public Brush ValueForeground
	{
		get
		{
			if (GetDisplayValueKind2() == (DisplayValueKind2)4)
			{
				return SubEntry._solidColorBrush5;
			}
			return GetDisplayValueKind() switch
			{
				(DisplayValueKind)2 => SubEntry._solidColorBrush4, 
				(DisplayValueKind)1 => SubEntry._solidColorBrush3, 
				_ => SubEntry._solidColorBrush2, 
			};
		}
	}

	public DisplayValueKind2 GetDisplayValueKind2()
	{
		return _displayValueKind2;
	}

	public void SetDisplayValueKind2(DisplayValueKind2 displayValueKind2)
	{
		_displayValueKind2 = displayValueKind2;
	}

	public DisplayValueKind GetDisplayValueKind()
	{
		return _displayValueKind;
	}

	public void SetDisplayValueKind(DisplayValueKind displayValueKind)
	{
		_displayValueKind = displayValueKind;
	}

	internal bool Validate()
	{
		if (Background.IsFrozen && BorderBrush.IsFrozen)
		{
			return ValueForeground.IsFrozen;
		}
		return false;
	}
}
