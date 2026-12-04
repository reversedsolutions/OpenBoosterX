using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;

namespace BoosterX.UI.Controls;

public sealed class CanHorizontallyScrollVirtualizingPanel : VirtualizingPanel, IScrollInfo
{
	private int _count = 1;

	private Size _size;

	private Size _size2;

	private double _verticalOffset;

	public bool CanHorizontallyScroll { get; set; }

	public bool CanVerticallyScroll { get; set; }

	public double ExtentWidth => _size.Width;

	public double ExtentHeight => _size.Height;

	public double ViewportWidth => _size2.Width;

	public double ViewportHeight => _size2.Height;

	public double HorizontalOffset => 0.0;

	public double VerticalOffset => _verticalOffset;

	public ScrollViewer ScrollOwner { get; set; }

	protected override Size MeasureOverride(Size size)
	{
		int num = ItemsControl.GetItemsOwner(this)?.Items.Count ?? 0;
		double num2 = (double.IsInfinity(size.Width) ? 195.0 : Math.Max(0.0, size.Width));
		double num3 = (double.IsInfinity(size.Height) ? 621.0 : Math.Max(0.0, size.Height));
		_count = Math.Max(1, (int)(num2 / 195.0));
		_size2 = new Size(num2, num3);
		_size = new Size(num2, Math.Ceiling((double)num / (double)_count) * 207.0);
		_verticalOffset = Math.Max(0.0, Math.Min(_verticalOffset, _size.Height - num3));
		ScrollOwner?.InvalidateScrollInfo();
		int num4 = Math.Max(0, ((int)(_verticalOffset / 207.0) - 1) * _count);
		int num5 = Math.Min(num - 1, ((int)Math.Ceiling((_verticalOffset + num3) / 207.0) + 1) * _count - 1);
		_ = base.InternalChildren;
		IItemContainerGenerator itemContainerGenerator = base.ItemContainerGenerator;
		for (int num6 = base.InternalChildren.Count - 1; num6 >= 0; num6--)
		{
			GeneratorPosition position = new GeneratorPosition(num6, 0);
			int num7 = itemContainerGenerator.IndexFromGeneratorPosition(position);
			if (num7 < num4 || num7 > num5)
			{
				itemContainerGenerator.Remove(position, 1);
				RemoveInternalChildRange(num6, 1);
			}
		}
		if (num > 0)
		{
			GeneratorPosition position2 = itemContainerGenerator.GeneratorPositionFromIndex(num4);
			int num8 = ((position2.Offset == 0) ? position2.Index : (position2.Index + 1));
			using (itemContainerGenerator.StartAt(position2, GeneratorDirection.Forward, allowStartAtRealizedItem: true))
			{
				int num9 = num4;
				while (num9 <= num5)
				{
					bool isNewlyRealized;
					UIElement uIElement = (UIElement)itemContainerGenerator.GenerateNext(out isNewlyRealized);
					if (isNewlyRealized)
					{
						InsertInternalChild(num8, uIElement);
						itemContainerGenerator.PrepareItemContainer(uIElement);
					}
					uIElement.Measure(new Size(195.0, 207.0));
					num9++;
					num8++;
				}
			}
		}
		return _size2;
	}

	protected override Size ArrangeOverride(Size size)
	{
		for (int i = 0; i < base.InternalChildren.Count; i++)
		{
			int num = base.ItemContainerGenerator.IndexFromGeneratorPosition(new GeneratorPosition(i, 0));
			base.InternalChildren[i].Arrange(new Rect((double)(num % _count) * 195.0, (double)(num / _count) * 207.0 - _verticalOffset, 195.0, 207.0));
		}
		return size;
	}

	protected override void OnItemsChanged(object sender, ItemsChangedEventArgs e)
	{
		base.ItemContainerGenerator.RemoveAll();
		RemoveInternalChildRange(0, base.InternalChildren.Count);
		InvalidateMeasure();
	}

	protected override void BringIndexIntoView(int value)
	{
		double num = (double)(value / _count) * 207.0;
		if (num < _verticalOffset)
		{
			SetVerticalOffset(num);
		}
		else if (num + 207.0 > _verticalOffset + ViewportHeight)
		{
			SetVerticalOffset(num + 207.0 - ViewportHeight);
		}
	}

	public Rect MakeVisible(Visual visual, Rect rect)
	{
		if (visual != null && IsAncestorOf(visual))
		{
			Rect result = visual.TransformToAncestor(this).TransformBounds(rect);
			if (result.Top < 0.0)
			{
				SetVerticalOffset(_verticalOffset + result.Top);
			}
			else if (result.Bottom > ViewportHeight)
			{
				SetVerticalOffset(_verticalOffset + result.Bottom - ViewportHeight);
			}
			return result;
		}
		return Rect.Empty;
	}

	Rect IScrollInfo.MakeVisible(Visual visual, Rect rect)
	{

		return this.MakeVisible(visual, rect);
	}

	public void SetVerticalOffset(double value)
	{
		if (!double.IsNaN(value))
		{
			double num = Math.Max(0.0, Math.Min(value, ExtentHeight - ViewportHeight));
			if (!(Math.Abs(num - _verticalOffset) < 0.1))
			{
				_verticalOffset = num;
				InvalidateMeasure();
				ScrollOwner?.InvalidateScrollInfo();
			}
		}
	}

	void IScrollInfo.SetVerticalOffset(double value)
	{

		this.SetVerticalOffset(value);
	}

	public void LineUp()
	{
		SetVerticalOffset(_verticalOffset - 40.0);
	}

	void IScrollInfo.LineUp()
	{

		this.LineUp();
	}

	public void LineDown()
	{
		SetVerticalOffset(_verticalOffset + 40.0);
	}

	void IScrollInfo.LineDown()
	{

		this.LineDown();
	}

	public void MouseWheelUp()
	{
		SetVerticalOffset(_verticalOffset - 120.0);
	}

	void IScrollInfo.MouseWheelUp()
	{

		this.MouseWheelUp();
	}

	public void MouseWheelDown()
	{
		SetVerticalOffset(_verticalOffset + 120.0);
	}

	void IScrollInfo.MouseWheelDown()
	{

		this.MouseWheelDown();
	}

	public void PageUp()
	{
		SetVerticalOffset(_verticalOffset - ViewportHeight);
	}

	void IScrollInfo.PageUp()
	{

		this.PageUp();
	}

	public void PageDown()
	{
		SetVerticalOffset(_verticalOffset + ViewportHeight);
	}

	void IScrollInfo.PageDown()
	{

		this.PageDown();
	}

	public void LineLeft()
	{
	}

	void IScrollInfo.LineLeft()
	{

		this.LineLeft();
	}

	public void LineRight()
	{
	}

	void IScrollInfo.LineRight()
	{

		this.LineRight();
	}

	public void MouseWheelLeft()
	{
	}

	void IScrollInfo.MouseWheelLeft()
	{

		this.MouseWheelLeft();
	}

	public void MouseWheelRight()
	{
	}

	void IScrollInfo.MouseWheelRight()
	{

		this.MouseWheelRight();
	}

	public void PageLeft()
	{
	}

	void IScrollInfo.PageLeft()
	{

		this.PageLeft();
	}

	public void PageRight()
	{
	}

	void IScrollInfo.PageRight()
	{

		this.PageRight();
	}

	public void SetHorizontalOffset(double value)
	{
	}

	void IScrollInfo.SetHorizontalOffset(double value)
	{

		this.SetHorizontalOffset(value);
	}
}
