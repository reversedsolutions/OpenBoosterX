using System;
using System.ComponentModel;
using System.IO;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using BoosterX.Core;

namespace BoosterX.UI.Controls;

public sealed class WebpImage : Image
{
	public static readonly DependencyProperty DependencyProperty = DependencyProperty.Register("WebpSource", typeof(Uri), typeof(WebpImage), new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender, ApplyDependencyObject));

	public static readonly DependencyProperty DependencyProperty2 = DependencyProperty.Register("CornerRadius", typeof(CornerRadius), typeof(WebpImage), new FrameworkPropertyMetadata(default(CornerRadius), FrameworkPropertyMetadataOptions.AffectsRender, ApplyDependencyObject3));

	public static readonly DependencyProperty DependencyProperty3 = DependencyProperty.Register("Blur", typeof(int), typeof(WebpImage), new FrameworkPropertyMetadata(0, FrameworkPropertyMetadataOptions.AffectsRender, ApplyDependencyObject2));

	public Uri WebpSource
	{
		get
		{
			return (Uri)GetValue(DependencyProperty);
		}
		set
		{
			SetValue(DependencyProperty, value);
		}
	}

	public CornerRadius CornerRadius
	{
		get
		{
			return (CornerRadius)GetValue(DependencyProperty2);
		}
		set
		{
			SetValue(DependencyProperty2, value);
		}
	}

	public int Blur
	{
		get
		{
			return (int)GetValue(DependencyProperty3);
		}
		set
		{
			SetValue(DependencyProperty3, value);
		}
	}

	private static void ApplyDependencyObject(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs e)
	{
		WebpImage webpImage = dependencyObject as WebpImage;
		Uri uri = e.NewValue as Uri;
		if (uri == null)
		{
			webpImage.Source = null;
			return;
		}
		if (DesignerProperties.GetIsInDesignMode(webpImage))
		{
			try
			{
				webpImage.Source = ChartRendererService.ResolveBitmapSource(uri, webpImage.Blur);
				return;
			}
			catch
			{
				webpImage.Source = null;
				return;
			}
		}
		ApplyWebpImageAsync(webpImage);
	}

	private static void ApplyDependencyObject2(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs e)
	{
		WebpImage webpImage = dependencyObject as WebpImage;
		if (!(webpImage?.WebpSource != null))
		{
			return;
		}
		if (DesignerProperties.GetIsInDesignMode(webpImage))
		{
			try
			{
				webpImage.Source = ChartRendererService.ResolveBitmapSource(webpImage.WebpSource, webpImage.Blur);
				return;
			}
			catch
			{
				webpImage.Source = null;
				return;
			}
		}
		ApplyWebpImageAsync(webpImage);
	}

	private static async Task ApplyWebpImageAsync(WebpImage webpImage)
	{
		Uri webpSource = webpImage.WebpSource;
		int blur = webpImage.Blur;
		if (!Path.GetExtension(webpSource.ToString()).Equals(".webp", StringComparison.OrdinalIgnoreCase))
		{
			try
			{
				BitmapImage bitmapImage = new BitmapImage();
				bitmapImage.BeginInit();
				bitmapImage.UriSource = webpSource;
				bitmapImage.CacheOption = BitmapCacheOption.OnLoad;
				bitmapImage.EndInit();
				bitmapImage.Freeze();
				webpImage.Source = bitmapImage;
				return;
			}
			catch
			{
				webpImage.Source = null;
				return;
			}
		}
		try
		{
			webpImage.Source = await ChartRendererService.ResolveBitmapSourceAsync(webpSource, blur);
		}
		catch
		{
			webpImage.Source = null;
		}
	}

	private static void ApplyDependencyObject3(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs e)
	{
		(dependencyObject as WebpImage)?.RunAction();
	}

	protected override void OnRenderSizeChanged(SizeChangedInfo sizeChangedInfo)
	{
		base.OnRenderSizeChanged(sizeChangedInfo);
		RunAction();
	}

	private void RunAction()
	{
		Rect rect = new Rect(0.0, 0.0, base.ActualWidth, base.ActualHeight);
		double topLeft = CornerRadius.TopLeft;
		base.Clip = new RectangleGeometry(rect, topLeft, topLeft);
	}
}
