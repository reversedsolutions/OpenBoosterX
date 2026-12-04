using System;
using System.Windows.Markup;
using System.Windows.Media;

namespace BoosterX.Core;

[MarkupExtensionReturnType(typeof(Geometry))]
public sealed class WidthModel2 : MarkupExtension
{
	private double _amount;

	private double _amount2;

	private double _amount3;

	private double _amount4 = 0.2;

	public double Width { get; set; }

	public double Height { get; set; }

	public double GetAmount()
	{
		return _amount;
	}

	public void SetAmount(double value)
	{
		_amount = value;
	}

	public double GetAmount2()
	{
		return _amount2;
	}

	public void SetAmountDouble(double value)
	{
		_amount2 = value;
	}

	public double GetAmount3()
	{
		return _amount3;
	}

	public void SetAmount2(double value)
	{
		_amount3 = value;
	}

	public double GetAmount4()
	{
		return _amount4;
	}

	public void SetAmount3(double value)
	{
		_amount4 = value;
	}

	public override object ProvideValue(IServiceProvider serviceProvider)
	{
		Geometry geometry = GeometryHelper.ResolveGeometry(Width, Height, GetAmount3(), GetAmount4()).Clone();
		if (GetAmount() != 0.0 || GetAmount2() != 0.0)
		{
			geometry.Transform = new TranslateTransform(GetAmount(), GetAmount2());
		}
		if (geometry.CanFreeze)
		{
			geometry.Freeze();
		}
		return geometry;
	}
}
