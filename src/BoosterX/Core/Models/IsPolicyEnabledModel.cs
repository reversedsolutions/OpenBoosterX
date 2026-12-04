using System;
using System.IO;
using System.Windows.Media.Imaging;
using ImageProcessor;

namespace BoosterX.Core;

public sealed class IsPolicyEnabledModel : ObservableViewModelBase
{
	private BitmapSource _bitmapSource;

	private BitmapSource _bitmapSource2;

	private BitmapSource _background;

	public string Text;

	private string _backgroundMain;

	public string Stroke2;

	private byte[] _backgroundMain2;

	public bool IsPolicyEnabled { get; internal set; } = true;

	public string PolicyReason { get; internal set; } = string.Empty;

	public BitmapSource Background
	{
		get
		{
			return _background;
		}
		set
		{
			_background = value;
			OnPropertyChanged("Background");
		}
	}

	public string BackgroundMain
	{
		get
		{
			return _backgroundMain;
		}
		set
		{
			_backgroundMain = value;
			RunAction2();
			_backgroundMain2 = null;
		}
	}

	public string Stroke
	{
		get
		{
			return Stroke2;
		}
		set
		{
			Stroke2 = "pack://application:,,,/BoosterX;component" + value;
			OnPropertyChanged("Stroke");
		}
	}

	public RelayCommand NavigateTo { get; set; }

	public void RunAction2()
	{
		if (_bitmapSource2 != null)
		{
			Background = _bitmapSource;
			return;
		}
		_bitmapSource = new BitmapImage(new Uri("pack://application:,,,/BoosterX;component" + _backgroundMain));
		_bitmapSource.Freeze();
		Background = _bitmapSource;
	}

	public void SetBackground()
	{
		if (_bitmapSource2 != null)
		{
			Background = _bitmapSource2;
		}
		else
		{
			SetBackgroundInt32(-80);
		}
	}

	private void SetBackgroundInt32(int value)
	{
		if (_backgroundMain2 == null)
		{
			BitmapImage bitmapImage = new BitmapImage(new Uri("pack://application:,,,/BoosterX;component" + _backgroundMain));
			bitmapImage.Freeze();
			PngBitmapEncoder pngBitmapEncoder = new PngBitmapEncoder();
			pngBitmapEncoder.Frames.Add(BitmapFrame.Create(bitmapImage));
			MemoryStream memoryStream = new MemoryStream();
			try
			{
				pngBitmapEncoder.Save(memoryStream);
				_backgroundMain2 = memoryStream.ToArray();
			}
			finally
			{
				((IDisposable)memoryStream).Dispose();
			}
		}
		MemoryStream memoryStream2 = new MemoryStream(_backgroundMain2);
		try
		{
			MemoryStream memoryStream3 = new MemoryStream();
			try
			{
				ImageFactory imageFactory = new ImageFactory(preserveExifData: true);
				try
				{
					imageFactory.Load(memoryStream2).Saturation(value).Save(memoryStream3);
				}
				finally
				{
					((IDisposable)imageFactory).Dispose();
				}
				BitmapImage bitmapImage2 = new BitmapImage();
				bitmapImage2.BeginInit();
				bitmapImage2.CacheOption = BitmapCacheOption.OnLoad;
				bitmapImage2.StreamSource = new MemoryStream(memoryStream3.ToArray());
				bitmapImage2.EndInit();
				bitmapImage2.Freeze();
				_bitmapSource2 = bitmapImage2;
				Background = _bitmapSource2;
			}
			finally
			{
				((IDisposable)memoryStream3).Dispose();
			}
		}
		finally
		{
			((IDisposable)memoryStream2).Dispose();
		}
	}
}
