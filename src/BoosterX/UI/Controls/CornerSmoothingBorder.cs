using System;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using BoosterX.Core;

namespace BoosterX.UI.Controls;

public class CornerSmoothingBorder : Border
{
	private Geometry _geometry;

	public static readonly DependencyProperty DependencyProperty = DependencyProperty.Register("CornerSmoothing", typeof(double), typeof(CornerSmoothingBorder), new FrameworkPropertyMetadata(0.2, FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsRender), (object value3) => (double)value3 >= 0.0 && (double)value3 <= 1.0);

	public static readonly DependencyProperty DependencyProperty2 = DependencyProperty.Register("ClipContent", typeof(bool), typeof(CornerSmoothingBorder), new FrameworkPropertyMetadata(true, FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsRender));

	[TypeConverter(typeof(DoubleConverter))]
	public double CornerSmoothing
	{
		get
		{
			return (double)GetValue(DependencyProperty);
		}
		set
		{
			SetValue(DependencyProperty, value);
		}
	}

	public bool ClipContent
	{
		get
		{
			return (bool)GetValue(DependencyProperty2);
		}
		set
		{
			SetValue(DependencyProperty2, value);
		}
	}

	protected override Geometry GetLayoutClip(Size size)
	{
		if (ClipContent && !(size.Width <= 0.0) && size.Height > 0.0)
		{
			Rect rect = new Rect(0.0, 0.0, size.Width, size.Height);
			Geometry geometry = ResolveGeometry(rect, base.CornerRadius, CornerSmoothing);
			if (geometry.CanFreeze)
			{
				geometry.Freeze();
			}
			return geometry;
		}
		return base.GetLayoutClip(size);
	}

	protected override Size MeasureOverride(Size size)
	{
		double width = (double.IsNaN(base.Width) ? size.Width : base.Width);
		double height = (double.IsNaN(base.Height) ? size.Height : base.Height);
		Size size2 = new Size(width, height);
		if (Child == null)
		{
			return new Size(double.IsNaN(base.Width) ? 0.0 : base.Width, double.IsNaN(base.Height) ? 0.0 : base.Height);
		}
		Size size3 = base.Padding.CreateSize();
		Size size4 = base.BorderThickness.CreateSize();
		Size availableSize = new Size(Math.Max(0.0, size2.Width - size3.Width - size4.Width), Math.Max(0.0, size2.Height - size3.Height - size4.Height));
		Child.Measure(availableSize);
		Size desiredSize = Child.DesiredSize;
		Size size5 = new Size(desiredSize.Width + size3.Width + size4.Width, desiredSize.Height + size3.Height + size4.Height);
		return new Size(double.IsNaN(base.Width) ? size5.Width : base.Width, double.IsNaN(base.Height) ? size5.Height : base.Height);
	}

	protected override Size ArrangeOverride(Size size)
	{
		if (Child != null)
		{
			Rect finalRect = new Rect(size).ResolveRect(base.Padding).ResolveRect(base.BorderThickness);
			Child.Arrange(finalRect);
		}
		if (size.Width > 0.0 && size.Height > 0.0)
		{
			Rect rect = new Rect(size);
			_geometry = ResolveGeometry(rect, base.CornerRadius, CornerSmoothing);
			if (_geometry.CanFreeze)
			{
				_geometry.Freeze();
			}
		}
		else
		{
			_geometry = null;
		}
		return size;
	}

	protected virtual Geometry ResolveGeometry(Rect rect, CornerRadius cornerRadius, double amount2)
	{
		Geometry geometry = GeometryHelper.ResolveGeometry(rect.Width, rect.Height, cornerRadius.TopLeft, amount2);
		geometry.Freeze();
		return geometry;
	}

	protected override void OnRender(DrawingContext drawingContext)
	{
		if (_geometry == null)
		{
			return;
		}
		if (base.Background != null)
		{
			drawingContext.DrawGeometry(base.Background, null, _geometry);
		}
		if (base.BorderBrush != null && base.BorderThickness.Top > 0.0)
		{
			Pen pen = new Pen(base.BorderBrush, base.BorderThickness.Top)
			{
				LineJoin = PenLineJoin.Round
			};
			if (pen.CanFreeze)
			{
				pen.Freeze();
			}
			drawingContext.DrawGeometry(null, pen, _geometry);
		}
	}
}
