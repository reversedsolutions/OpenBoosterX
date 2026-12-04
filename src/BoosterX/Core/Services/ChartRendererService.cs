using System;
using System.ComponentModel;
using System.IO;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using SkiaSharp;

namespace BoosterX.Core;

internal sealed class ChartRendererService
{
	public static async Task<BitmapSource> ResolveBitmapSourceAsync(Uri uri, int count)
	{
		if (!DesignerProperties.GetIsInDesignMode(new DependencyObject()))
		{
			try
			{
				return await Task.Run(() => ResolveBitmapSourceUri(uri, count)).ConfigureAwait(continueOnCapturedContext: false);
			}
			catch (Exception exception)
			{
				AppLogger.WarnString($"Failed to load WebP resource: {uri}", exception);
				return new BitmapImage();
			}
		}
		return ResolveBitmapSource(uri, count);
	}

	public static BitmapSource ResolveBitmapSource(Uri uri, int count)
	{
		try
		{
			return ResolveBitmapSourceUri(uri, count);
		}
		catch (Exception exception)
		{
			AppLogger.WarnString($"Failed to synchronously load WebP resource: {uri}", exception);
			return new BitmapImage();
		}
	}

	public static async Task<ImageBrush> ResolveImageBrushAsync(Uri uri, int count)
	{
		try
		{
			ImageBrush imageBrush = new ImageBrush(await Task.Run(() => ResolveBitmapSourceUri(uri, count)).ConfigureAwait(continueOnCapturedContext: false));
			imageBrush.Freeze();
			return imageBrush;
		}
		catch (Exception exception)
		{
			AppLogger.WarnString($"Failed to load WebP brush resource: {uri}", exception);
			return null;
		}
	}

	private static BitmapSource ResolveBitmapSourceUri(Uri uri, int count)
	{
		using SKBitmap sKBitmap = ResolveSKBitmap(uri);
		if (count > 0)
		{
			using (SKBitmap sKBitmap2 = ResolveSKBitmap2(sKBitmap, count))
			{
				return ResolveBitmapSourceSKBitmap(sKBitmap2);
			}
		}
		return ResolveBitmapSourceSKBitmap(sKBitmap);
	}

	private static SKBitmap ResolveSKBitmap(Uri uri)
	{
		using Stream stream = (Application.GetResourceStream(uri) ?? throw new FileNotFoundException($"Resource not found: {uri}")).Stream;
		return SKBitmap.Decode(stream) ?? throw new InvalidDataException($"Unable to decode WebP resource: {uri}");
	}

	private static SKBitmap ResolveSKBitmap2(SKBitmap sKBitmap, int count)
	{
		using SKSurface sKSurface = SKSurface.Create(new SKImageInfo(sKBitmap.Width, sKBitmap.Height)) ?? throw new InvalidOperationException("Unable to create Skia blur surface.");
		SKCanvas canvas = sKSurface.Canvas;
		canvas.Clear(SKColors.Transparent);
		SKPaint sKPaint = new SKPaint();
		try
		{
			sKPaint.ImageFilter = SKImageFilter.CreateBlur(count, count);
			canvas.DrawBitmap(sKBitmap, new SKPoint(0f, 0f), sKPaint);
		}
		finally
		{
			((IDisposable)sKPaint).Dispose();
		}
		canvas.Flush();
		using SKImage image = sKSurface.Snapshot();
		return SKBitmap.FromImage(image) ?? throw new InvalidOperationException("Unable to create blurred bitmap.");
	}

	private static BitmapSource ResolveBitmapSourceSKBitmap(SKBitmap sKBitmap)
	{
		using SKImage sKImage = SKImage.FromBitmap(sKBitmap);
		using SKData sKData = sKImage.Encode(SKEncodedImageFormat.Png, 100);
		MemoryStream memoryStream = new MemoryStream(sKData.ToArray(), writable: false);
		try
		{
			BitmapImage bitmapImage = new BitmapImage();
			bitmapImage.BeginInit();
			bitmapImage.CacheOption = BitmapCacheOption.OnLoad;
			bitmapImage.StreamSource = memoryStream;
			bitmapImage.EndInit();
			bitmapImage.Freeze();
			return bitmapImage;
		}
		finally
		{
			((IDisposable)memoryStream).Dispose();
		}
	}
}
