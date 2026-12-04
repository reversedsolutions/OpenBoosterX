using System;
using System.Threading.Tasks;
using System.Windows.Media.Imaging;
using FamFamFam.Flags.Wpf;

namespace BoosterX.Core;

internal sealed class CityModel2 : ObservableViewModelBase
{
	private BitmapSource _icon;

	private string _iP;

	public string City { get; set; }

	public string Country { get; set; }

	public BitmapSource Icon
	{
		get
		{
			if (_icon == null)
			{
				_icon = new CountryIdToFlagImageSourceConverter().Convert(Country.ToLower(), null, null, null) as BitmapImage;
			}
			return _icon;
		}
	}

	public string IP
	{
		get
		{
			return _iP;
		}
		set
		{
			_iP = value;
			if (_iP != null)
			{
				RunAction2();
			}
		}
	}

	public int Port { get; set; }

	public string Ping { get; set; } = " ";


	public void RunAction2()
	{
		UpdateAsync3().ApplyTask(flag: false);
	}

	private async Task UpdateAsync3()
	{
		await Task.Run((Action)SetPing);
	}

	private void SetPing()
	{
		Ping = (int)DoubleHandler2.CreateDouble(IP) + " ms";
		OnPropertyChanged("Ping");
	}
}
