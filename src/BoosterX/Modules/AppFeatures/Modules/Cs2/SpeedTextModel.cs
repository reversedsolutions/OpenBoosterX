using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using BoosterX.Core;
using BoosterX.Internal.Json;
using BoosterX.Modules.AppFeatures.Modules.InternetTest.Pages;
using BoosterX.Modules.AppFeatures.Modules.InternetTest.UserControls;
using BoosterX.Modules.AppFeatures.Modules.StoreX;
using BoosterX.Modules.Common.Utils.UI;
using LiveChartsCore;
using LiveChartsCore.Defaults;
using LiveChartsCore.Drawing;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using SkiaSharp;
using SkiaSharp.Views.WPF;

namespace BoosterX.Modules.AppFeatures.Modules.Cs2;

internal sealed class SpeedTextModel : ObservableViewModelBase
{
	internal sealed class SubEntry
	{
		private readonly double _amount;

		private readonly double _amount2;

		private readonly double _amount3;

		private readonly double _amount4;

		private readonly double _amount5;

		private readonly int _number;

		private readonly int _number2;

		private readonly bool _flag;

		public SubEntry(double value, double amount, double amount2, double amount3, double amount4, int count5, int count6, bool flag7)
		{
			_amount = value;
			_amount2 = amount;
			_amount3 = amount2;
			_amount4 = amount3;
			_amount5 = amount4;
			_number = count5;
			_number2 = count6;
			_flag = flag7;
		}

		public double GetAmount()
		{
			return _amount;
		}

		public double GetAmount2()
		{
			return _amount2;
		}

		public double GetAmount3()
		{
			return _amount3;
		}

		public double GetAmount4()
		{
			return _amount4;
		}

		public double GetAmount5()
		{
			return _amount5;
		}

		public int GetNumber()
		{
			return _number;
		}

		public int GetNumber2()
		{
			return _number2;
		}

		public bool GetFlag()
		{
			return _flag;
		}
	}

	private InternetTestUc _internetTestUc;

	private InternetTestOriginalViewModel __value;

	private UdpClientManager _udpClientManager = new UdpClientManager();

	private SpeedTestService _speedTestService = new SpeedTestService();

	private string _speedText = "0";

	private bool _isDownloading = true;

	private string _finalDownloadSpeed = "0 Mbps";

	private string _finalUploadSpeed = "0 Mbps";

	private object _state = new object();

	public bool IsChoosen2;

	private List<TickNameModel> _testingTickrates;

	private TickNameModel _choosenTickrate;

	private int _customTickrate;

	private List<CityModel2> _servers;

	private CityModel2 _choosenServer;

	private string _name;

	private string _name2;

	private readonly DispatcherTimer _timer = new DispatcherTimer
	{
		Interval = TimeSpan.FromMilliseconds(600.0)
	};

	private string _aTickRate;

	private string _aPacketSize;

	private string _aMaxPacketSize;

	private string _aMinPacketSize;

	private string _aChunkSize;

	private string _aTestTime;

	private bool _isAdvancedTest;

	private int _count = 64;

	private int _count2 = 1000;

	public bool IsRandomPacket2;

	private int _count3 = 999;

	private int _count4 = 1001;

	private int _count5 = 1301;

	private int _count6 = 10;

	private bool _aBufferbloat;

	private string _uploadLostPing;

	private string _downloadLostPing;

	private string _unloadedLostPing;

	private string _unloadedMeanPing;

	private string _unloadedMedianPing;

	private string _unloadedMaxPing;

	private string _unloadedMinPing;

	private string _unloadedJitterPing;

	private string _unloadedOverSyncCountPing;

	private string _downloadMeanPing;

	private string _downloadMedianPing;

	private string _downloadMaxPing;

	private string _downloadMinPing;

	private string _downloadJitterPing;

	private string _downloadOverSyncCountPing;

	private string _uploadMeanPing;

	private string _uploadMedianPing;

	private string _uploadMaxPing;

	private string _uploadMinPing;

	private string _uploadJitterPing;

	private string _uploadOverSyncCountPing;

	private int _count7;

	private CancellationTokenSource _cts;

	private bool _isEnabled;

	private RelayCommand _start;

	private RelayCommand _showAdvancedSettings;

	private RelayCommand _backToStartCommand;

	private RelayCommand _startAdv;

	private RelayCommand _forceStop;

	private RelayCommand _restart;

	private RelayCommand _deleteCommand;

	private RelayCommand _backToPageCommand;

	private RelayCommand _resultsCommand;

	private string _mainRes;

	private SolidColorBrush _mainResColor;

	private string _mainResDesc;

	private string _mainPingDesc;

	private string _bufferBloatMain;

	private SolidColorBrush _bufferBloatMainColor;

	private string _bufferBloatMain2;

	private SolidColorBrush _bufferBloatMain2Color;

	private string _downloadResDesc;

	private string _uploadResDesc;

	private string _statusText = string.Empty;

	private SolidColorBrush _statusColor = VisualUtils.mainColor;

	private double _statusOpacity;

	public string SpeedText
	{
		get
		{
			return _speedText;
		}
		set
		{
			_speedText = value;
			OnPropertyChanged("SpeedText");
		}
	}

	public bool IsDownloading
	{
		get
		{
			return _isDownloading;
		}
		set
		{
			_isDownloading = value;
			OnPropertyChanged("IsDownloading");
		}
	}

	public string FinalDownloadSpeed
	{
		get
		{
			return _finalDownloadSpeed;
		}
		set
		{
			_finalDownloadSpeed = value;
			OnPropertyChanged("FinalDownloadSpeed");
		}
	}

	public string FinalUploadSpeed
	{
		get
		{
			return _finalUploadSpeed;
		}
		set
		{
			_finalUploadSpeed = value;
			OnPropertyChanged("FinalUploadSpeed");
		}
	}

	public Axis[] XAxes { get; set; }

	public Axis[] YAxes { get; set; }

	public ISeries[] UnloadedSeries { get; set; }

	public ISeries[] DownloadSeries { get; set; }

	public ISeries[] UploadSeries { get; set; }

	public ULPDto Results { get; set; } = new ULPDto();

	public bool IsChoosen
	{
		get
		{
			return IsChoosen2;
		}
		set
		{
			if (!value)
			{
				if (__value.Models.Where((SpeedTextModel speedTextModel32) => speedTextModel32.IsChoosen).Count() > 1)
				{
					IsChoosen2 = value;
					if (__value.ByteValue != 1)
					{
					}
				}
			}
			else
			{
				IsChoosen2 = value;
				if (__value.ByteValue == 0)
				{
					foreach (SpeedTextModel model in __value.Models)
					{
						if (model != this)
						{
							model.IsChoosen = false;
						}
					}
					__value.Choosen = this;
					BackToPage(enabled: false);
				}
			}
			OnPropertyChanged("IsChoosen");
		}
	}

	public List<TickNameModel> TestingTickrates
	{
		get
		{
			if (_testingTickrates == null)
			{
				List<TickNameModel> list = new List<TickNameModel>();
				TickNameModel tickNameModel = new TickNameModel();
				tickNameModel.Name = "APEX, Fortnite, Dota2";
				tickNameModel.SetNumber(30);
				tickNameModel.Icon = new BitmapImage(new Uri("pack://application:,,,/BoosterX;component/Resources/Assets/Images/Games/GameLogo.png"));
				list.Add(tickNameModel);
				TickNameModel tickNameModel2 = new TickNameModel();
				tickNameModel2.Name = "PUBG";
				tickNameModel2.SetNumber(60);
				tickNameModel2.Icon = new BitmapImage(new Uri("pack://application:,,,/BoosterX;component/Resources/Assets/Images/Games/PUBGLogo.png"));
				list.Add(tickNameModel2);
				TickNameModel tickNameModel3 = new TickNameModel();
				tickNameModel3.Name = "CS2";
				tickNameModel3.SetNumber(64);
				tickNameModel3.Icon = new BitmapImage(new Uri("pack://application:,,,/BoosterX;component/Resources/Assets/Images/Games/CS2Logo.png"));
				list.Add(tickNameModel3);
				TickNameModel tickNameModel4 = new TickNameModel();
				tickNameModel4.Name = "Valorant";
				tickNameModel4.SetNumber(128);
				tickNameModel4.Icon = new BitmapImage(new Uri("pack://application:,,,/BoosterX;component/Resources/Assets/Images/Games/ValorantLogo.png"));
				list.Add(tickNameModel4);
				_testingTickrates = list;
			}
			return _testingTickrates;
		}
	}

	public TickNameModel ChoosenTickrate
	{
		get
		{
			if (_choosenTickrate == null)
			{
				_choosenTickrate = TestingTickrates[Convert.ToInt32(AppSettings.Stored.GetInternetChoosenTickrate())];
			}
			return _choosenTickrate;
		}
		set
		{
			if (value == null)
			{
				return;
			}
			int num = TestingTickrates.FindIndex((TickNameModel tickNameModel16) => tickNameModel16 == value);
			if (num < 0)
			{
				num = TestingTickrates.FindIndex((TickNameModel tickNameModel17) => tickNameModel17.Name == value.Name);
			}
			if (num < 0)
			{
				num = 0;
				value = TestingTickrates[0];
			}
			AppSettings.Stored.SetInternetChoosenTickrate(num);
			_choosenTickrate = value;
			OnPropertyChanged("ChoosenTickrate");
		}
	}

	public int CustomTickrate
	{
		get
		{
			if (_customTickrate == 0)
			{
				StoredSettingsService stored = AppSettings.Stored;
				int? internetCustomTickrate = stored.GetInternetCustomTickrate();
				int valueOrDefault = internetCustomTickrate.GetValueOrDefault();
				int customTickrate;
				if (!internetCustomTickrate.HasValue)
				{
					valueOrDefault = 50;
					int? internetCustomTickrate2 = 50;
					stored.SetInternetCustomTickrate(internetCustomTickrate2);
					customTickrate = 50;
				}
				else
				{
					customTickrate = valueOrDefault;
				}
				_customTickrate = customTickrate;
			}
			if (_customTickrate < 10)
			{
				return 10;
			}
			if (_customTickrate > 128)
			{
				return 128;
			}
			return _customTickrate;
		}
		set
		{
			AppSettings.Stored.SetInternetCustomTickrate(value);
			_customTickrate = value;
			OnPropertyChanged("CustomTickrate");
		}
	}

	public List<CityModel2> Servers
	{
		get
		{
			return _servers ?? (_servers = new List<CityModel2>());
		}
		set
		{
			_servers = value;
			OnPropertyChanged("Servers");
			if (_choosenServer == null || !_servers.Contains(_choosenServer))
			{
				string text = AppSettings.Stored.GetInternetChoosenServer();
				CityModel2 cityModel254 = ((_servers == null || _servers.Count <= 0) ? null : (_servers.FirstOrDefault((CityModel2 cityModel253) => cityModel253.City == text) ?? _servers.First()));
				if (cityModel254 != null)
				{
					ChoosenServer = cityModel254;
				}
				else
				{
					OnPropertyChanged("ChoosenServer");
				}
			}
		}
	}

	public CityModel2 ChoosenServer
	{
		get
		{
			return _choosenServer;
		}
		set
		{
			if (value != null)
			{
				AppSettings.Stored.SetInternetChoosenServer(value.City);
				_choosenServer = value;
			}
			OnPropertyChanged("ChoosenServer");
		}
	}

	public string Name
	{
		get
		{
			return _name2;
		}
		set
		{
			if (_name == null)
			{
				_name = value;
			}
			_name2 = value;
			OnPropertyChanged("Name");
		}
	}

	public DateTime Date { get; set; } = DateTime.Now;

	public string DateString => Date.ToString("dd.MM.yyyy HH:mm");

	public string ATickRate
	{
		get
		{
			return _aTickRate ?? _count.ToString();
		}
		set
		{
			_aTickRate = value;
			RunAction8();
			OnPropertyChanged("ATickRate");
		}
	}

	public string APacketSize
	{
		get
		{
			return _aPacketSize ?? _count2.ToString();
		}
		set
		{
			_aPacketSize = value;
			RunAction8();
			OnPropertyChanged("APacketSize");
		}
	}

	public string AMaxPacketSize
	{
		get
		{
			return _aMaxPacketSize ?? _count3.ToString();
		}
		set
		{
			_aMaxPacketSize = value;
			RunAction8();
			OnPropertyChanged("AMaxPacketSize");
		}
	}

	public string AMinPacketSize
	{
		get
		{
			return _aMinPacketSize ?? _count4.ToString();
		}
		set
		{
			_aMinPacketSize = value;
			RunAction8();
			OnPropertyChanged("AMinPacketSize");
		}
	}

	public string AChunkSize
	{
		get
		{
			return _aChunkSize ?? _count5.ToString();
		}
		set
		{
			_aChunkSize = value;
			RunAction8();
			OnPropertyChanged("AChunkSize");
		}
	}

	public string ATestTime
	{
		get
		{
			return _aTestTime ?? _count6.ToString();
		}
		set
		{
			_aTestTime = value;
			RunAction8();
			OnPropertyChanged("ATestTime");
		}
	}

	public bool IsRandomPacket
	{
		get
		{
			return IsRandomPacket2;
		}
		set
		{
			IsRandomPacket2 = value;
			AppSettings.Stored.SetInternetAIsRandomPacket(value);
			OnPropertyChanged("IsRandomPacket");
		}
	}

	public bool ABufferbloat
	{
		get
		{
			return _aBufferbloat;
		}
		set
		{
			_aBufferbloat = value;
			AppSettings.Stored.SetInternetABufferbloat(value);
			OnPropertyChanged("ABufferbloat");
		}
	}

	public bool IsAdvancedTest
	{
		get
		{
			return _isAdvancedTest;
		}
		set
		{
			bool isAdvancedTest = LicenseStateStore.IsProActive() && value;
			_isAdvancedTest = isAdvancedTest;
			AppSettings.Stored.SetInternetAIsAdvancedTest(_isAdvancedTest);
			OnPropertyChanged("IsAdvancedTest");
		}
	}

	public string UploadLostPing
	{
		get
		{
			return _uploadLostPing;
		}
		set
		{
			_uploadLostPing = value;
			OnPropertyChanged("UploadLostPing");
		}
	}

	public string DownloadLostPing
	{
		get
		{
			return _downloadLostPing;
		}
		set
		{
			_downloadLostPing = value;
			OnPropertyChanged("DownloadLostPing");
		}
	}

	public string UnloadedLostPing
	{
		get
		{
			return _unloadedLostPing;
		}
		set
		{
			_unloadedLostPing = value;
			OnPropertyChanged("UnloadedLostPing");
		}
	}

	public string UnloadedMeanPing
	{
		get
		{
			return _unloadedMeanPing;
		}
		set
		{
			_unloadedMeanPing = value;
			OnPropertyChanged("UnloadedMeanPing");
		}
	}

	public string UnloadedMedianPing
	{
		get
		{
			return _unloadedMedianPing;
		}
		set
		{
			_unloadedMedianPing = value;
			OnPropertyChanged("UnloadedMedianPing");
		}
	}

	public string UnloadedMaxPing
	{
		get
		{
			return _unloadedMaxPing;
		}
		set
		{
			_unloadedMaxPing = value;
			OnPropertyChanged("UnloadedMaxPing");
		}
	}

	public string UnloadedMinPing
	{
		get
		{
			return _unloadedMinPing;
		}
		set
		{
			_unloadedMinPing = value;
			OnPropertyChanged("UnloadedMinPing");
		}
	}

	public string UnloadedJitterPing
	{
		get
		{
			return _unloadedJitterPing;
		}
		set
		{
			_unloadedJitterPing = value;
			OnPropertyChanged("UnloadedJitterPing");
		}
	}

	public string UnloadedOverSyncCountPing
	{
		get
		{
			return _unloadedOverSyncCountPing;
		}
		set
		{
			_unloadedOverSyncCountPing = value;
			OnPropertyChanged("UnloadedOverSyncCountPing");
		}
	}

	public string DownloadMeanPing
	{
		get
		{
			return _downloadMeanPing;
		}
		set
		{
			_downloadMeanPing = value;
			OnPropertyChanged("DownloadMeanPing");
		}
	}

	public string DownloadMedianPing
	{
		get
		{
			return _downloadMedianPing;
		}
		set
		{
			_downloadMedianPing = value;
			OnPropertyChanged("DownloadMedianPing");
		}
	}

	public string DownloadMaxPing
	{
		get
		{
			return _downloadMaxPing;
		}
		set
		{
			_downloadMaxPing = value;
			OnPropertyChanged("DownloadMaxPing");
		}
	}

	public string DownloadMinPing
	{
		get
		{
			return _downloadMinPing;
		}
		set
		{
			_downloadMinPing = value;
			OnPropertyChanged("DownloadMinPing");
		}
	}

	public string DownloadJitterPing
	{
		get
		{
			return _downloadJitterPing;
		}
		set
		{
			_downloadJitterPing = value;
			OnPropertyChanged("DownloadJitterPing");
		}
	}

	public string DownloadOverSyncCountPing
	{
		get
		{
			return _downloadOverSyncCountPing;
		}
		set
		{
			_downloadOverSyncCountPing = value;
			OnPropertyChanged("DownloadOverSyncCountPing");
		}
	}

	public string UploadMeanPing
	{
		get
		{
			return _uploadMeanPing;
		}
		set
		{
			_uploadMeanPing = value;
			OnPropertyChanged("UploadMeanPing");
		}
	}

	public string UploadMedianPing
	{
		get
		{
			return _uploadMedianPing;
		}
		set
		{
			_uploadMedianPing = value;
			OnPropertyChanged("UploadMedianPing");
		}
	}

	public string UploadMaxPing
	{
		get
		{
			return _uploadMaxPing;
		}
		set
		{
			_uploadMaxPing = value;
			OnPropertyChanged("UploadMaxPing");
		}
	}

	public string UploadMinPing
	{
		get
		{
			return _uploadMinPing;
		}
		set
		{
			_uploadMinPing = value;
			OnPropertyChanged("UploadMinPing");
		}
	}

	public string UploadJitterPing
	{
		get
		{
			return _uploadJitterPing;
		}
		set
		{
			_uploadJitterPing = value;
			OnPropertyChanged("UploadJitterPing");
		}
	}

	public string UploadOverSyncCountPing
	{
		get
		{
			return _uploadOverSyncCountPing;
		}
		set
		{
			_uploadOverSyncCountPing = value;
			OnPropertyChanged("UploadOverSyncCountPing");
		}
	}

	public RelayCommand Start => _start ?? (_start = new RelayCommand(ExecuteStart));

	public RelayCommand ShowAdvancedSettings => _showAdvancedSettings ?? (_showAdvancedSettings = new RelayCommand(ExecuteShowAdvancedSettings));

	public RelayCommand BackToStartCommand => _backToStartCommand ?? (_backToStartCommand = new RelayCommand(ExecuteBackToStart));

	public RelayCommand StartAdv => _startAdv ?? (_startAdv = new RelayCommand(ExecuteStartAdv));

	public RelayCommand ForceStop => _forceStop ?? (_forceStop = new RelayCommand(ExecuteForceStop));

	public RelayCommand Restart => _restart ?? (_restart = new RelayCommand(ExecuteRestart));

	public RelayCommand Rename => new RelayCommand(ExecuteRename);

	public RelayCommand DeleteCommand => _deleteCommand ?? (_deleteCommand = new RelayCommand(ExecuteDelete));

	public RelayCommand BackToPageCommand => _backToPageCommand ?? (_backToPageCommand = new RelayCommand(ExecuteBackToPage));

	public RelayCommand ResultsCommand => _resultsCommand ?? (_resultsCommand = new RelayCommand(ExecuteResults));

	public string MainRes
	{
		get
		{
			return _mainRes;
		}
		set
		{
			_mainRes = value;
			OnPropertyChanged("MainRes");
		}
	}

	public SolidColorBrush MainResColor
	{
		get
		{
			return _mainResColor;
		}
		set
		{
			_mainResColor = value;
			OnPropertyChanged("MainResColor");
		}
	}

	public string MainResDesc
	{
		get
		{
			return _mainResDesc;
		}
		set
		{
			_mainResDesc = value;
			OnPropertyChanged("MainResDesc");
		}
	}

	public string MainPingDesc
	{
		get
		{
			return _mainPingDesc;
		}
		set
		{
			_mainPingDesc = value;
			OnPropertyChanged("MainPingDesc");
		}
	}

	public string BufferBloatMain
	{
		get
		{
			return _bufferBloatMain;
		}
		set
		{
			_bufferBloatMain = value;
			OnPropertyChanged("BufferBloatMain");
		}
	}

	public SolidColorBrush BufferBloatMainColor
	{
		get
		{
			return _bufferBloatMainColor;
		}
		set
		{
			_bufferBloatMainColor = value;
			OnPropertyChanged("BufferBloatMainColor");
		}
	}

	public string BufferBloatMain2
	{
		get
		{
			return _bufferBloatMain2;
		}
		set
		{
			_bufferBloatMain2 = value;
			OnPropertyChanged("BufferBloatMain2");
		}
	}

	public SolidColorBrush BufferBloatMain2Color
	{
		get
		{
			return _bufferBloatMain2Color;
		}
		set
		{
			_bufferBloatMain2Color = value;
			OnPropertyChanged("BufferBloatMain2Color");
		}
	}

	public string DownloadResDesc
	{
		get
		{
			return _downloadResDesc;
		}
		set
		{
			_downloadResDesc = value;
			OnPropertyChanged("DownloadResDesc");
		}
	}

	public string UploadResDesc
	{
		get
		{
			return _uploadResDesc;
		}
		set
		{
			_uploadResDesc = value;
			OnPropertyChanged("UploadResDesc");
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

	public SpeedTextModel(InternetTestUc internetTestUc, InternetTestOriginalViewModel input1, ATRDto aTRDto = null, string text3 = "")
	{
		RunAction3();
		_internetTestUc = internetTestUc;
		_internetTestUc.SizeChanged += OnSizeChanged;
		__value = input1;
		RunAction5();
		if (!text3.IsNullOrEmptyOrLiteralNull())
		{
			Name = text3;
		}
		_udpClientManager.Subscribe(UpdateUi2);
		_speedTestService.Subscribe(UpdateUi);
		if (aTRDto != null)
		{
			ApplyATRDto(aTRDto);
		}
		_timer.Tick += OnTick;
		_count2 = 1000;
		_count = CalculateValue(AppSettings.Stored.GetInternetATickRate().GetValueOrDefault(), _count, 1, 128);
		_count2 = CalculateValue(AppSettings.Stored.GetInternetAPacketSize().GetValueOrDefault(), _count2, 1, 2000);
		_count4 = CalculateValue(AppSettings.Stored.GetInternetAMinPacketSize().GetValueOrDefault(), _count4, 1, 2000);
		_count3 = CalculateValue(AppSettings.Stored.GetInternetAMaxPacketSize().GetValueOrDefault(), _count3, 1, 2000);
		_count5 = CalculateValue(AppSettings.Stored.GetInternetAChunkSize().GetValueOrDefault(), _count5, 256, 1450);
		_count6 = CalculateValue(AppSettings.Stored.GetInternetATestTime().GetValueOrDefault(), _count6, 5, 300);
		IsRandomPacket2 = AppSettings.Stored.GetInternetAIsRandomPacket() ?? IsRandomPacket2;
		_aBufferbloat = AppSettings.Stored.GetInternetABufferbloat() ?? _aBufferbloat;
		_isAdvancedTest = AppSettings.Stored.GetInternetAIsAdvancedTest() ?? _isAdvancedTest;
		_aTickRate = (_aPacketSize = (_aMinPacketSize = (_aMaxPacketSize = (_aChunkSize = (_aTestTime = null)))));
	}

	private static int CalculateValue(int value, int count, int count2, int count3)
	{
		if (value >= count2 && value <= count3)
		{
			return value;
		}
		return count;
	}

	private void OnSizeChanged(object sender, SizeChangedEventArgs e)
	{
	}

	private void UpdateUi(object value, double amount)
	{
		Application.Current.Dispatcher.Invoke(delegate
		{
			SpeedText = BoosterXStringExtensions.FormatText2(amount.ToString(), 2);
			int num = (((int)amount > 100) ? 100 : ((int)amount));
			ApplyTimeSpan(TimeSpan.FromMilliseconds(50.0), (double)num * 1.8);
		});
	}

	private void ApplyTimeSpan(TimeSpan timeout, double amount)
	{
		_internetTestUc.SpeedTestUCOrig.AnimateLayout(timeout, amount);
	}

	private void UpdateUi2(object value, PingModel pingModel)
	{
		if (_internetTestUc?.Dispatcher == null)
		{
			return;
		}
		_internetTestUc.Dispatcher.BeginInvoke((Action)delegate
		{
			lock (_state)
			{
				AddEntry(_count7, pingModel);
				RunActionInt32(_count7);
			}
		});
	}

	private void AddEntry(int value, PingModel pingModel)
	{
		if (_internetTestUc == null)
		{
			return;
		}
		List<PingModel> list = value switch
		{
			0 => Results.ULP,
			1 => Results.DP,
			2 => Results.UP,
			_ => null,
		};
		ISeries[] array = value switch
		{
			0 => UnloadedSeries,
			1 => DownloadSeries,
			2 => UploadSeries,
			_ => null,
		};
		if (list != null && array != null && array.Length != 0)
		{
			if (pingModel != null)
			{
				list.Add(pingModel);
			}
			double[] array2 = list.OrderBy((PingModel pingModel24) => pingModel24.SendTime).Select((PingModel pingModel25) => pingModel25.Ping).ToArray();
			if (array2.Length > 1000)
			{
				array2 = ResolveDouble(array2, 1000);
			}
			array[0].Values = array2;
		}
	}

	private void RunAction2()
	{
		UnloadedSeries.First().Values = new double[10] { 1.0, 1.0, 1.0, 1.0, 1.0, 1.0, 1.0, 1.0, 1.0, 1.0 };
		DownloadSeries.First().Values = new double[10] { 1.0, 1.0, 1.0, 1.0, 1.0, 1.0, 1.0, 1.0, 1.0, 1.0 };
		UploadSeries.First().Values = new double[10] { 1.0, 1.0, 1.0, 1.0, 1.0, 1.0, 1.0, 1.0, 1.0, 1.0 };
		UnloadedSeries.Last().Values = new ObservableCollection<ObservablePoint>();
		DownloadSeries.Last().Values = new ObservableCollection<ObservablePoint>();
		UploadSeries.Last().Values = new ObservableCollection<ObservablePoint>();
	}

	public void RunAction3()
	{
		RunAction4();
		LinearGradientPaint linearGradientPaint = new LinearGradientPaint(new SKColor[2]
		{
			VisualUtils.GetColorWithOpacity(VisualUtils.mainColorAsColor, 0.3f).ToSKColor(),
			new SKColor(0, 0, 0, 0)
		}, new SKPoint(0f, 0.49f), new SKPoint(0f, 0.51f), null, SKShaderTileMode.Clamp);
		LinearGradientPaint linearGradientPaint2 = new LinearGradientPaint(new SKColor[2]
		{
			VisualUtils.yellowColorAsColor.ToSKColor(),
			VisualUtils.mainColorAsColor.ToSKColor()
		}, new SKPoint(0f, 0f), new SKPoint(0f, 1f), new float[2] { 0f, 0.05f }, SKShaderTileMode.Clamp)
		{
			StrokeCap = SKStrokeCap.Round,
			StrokeThickness = 2f
		};
		UnloadedSeries = new ISeries[2]
		{
			ResolveSeries(linearGradientPaint2, linearGradientPaint),
			GetSeries()
		};
		DownloadSeries = new ISeries[2]
		{
			ResolveSeries(linearGradientPaint2, linearGradientPaint),
			GetSeries()
		};
		UploadSeries = new ISeries[2]
		{
			ResolveSeries(linearGradientPaint2, linearGradientPaint),
			GetSeries()
		};
		OnPropertyChanged("CreateSeries");
	}

	private ISeries ResolveSeries(LinearGradientPaint linearGradientPaint, LinearGradientPaint linearGradientPaint2)
	{
		LineSeries<double> lineSeries = new LineSeries<double>();
		lineSeries.Stroke = linearGradientPaint;
		lineSeries.Values = new BoosterX.Core.ArrayReadOnlyList<double>(new double[10] { 1.0, 1.0, 1.0, 1.0, 1.0, 1.0, 1.0, 1.0, 1.0, 1.0 });
		lineSeries.Fill = linearGradientPaint2;
		lineSeries.GeometrySize = 0.0;
		lineSeries.DataLabelsSize = 0.0;
		return lineSeries;
	}

	private ISeries GetSeries()
	{
		return new ScatterSeries<ObservablePoint>
		{
			Values = new ObservableCollection<ObservablePoint>(),
			GeometrySize = 2.0,
			Stroke = new SolidColorPaint(VisualUtils.redColorAsColor.ToSKColor())
			{
				StrokeThickness = 2f
			},
			Fill = null
		};
	}

	public void RunAction4()
	{
		XAxes = new Axis[1]
		{
			new Axis
			{
				TextSize = 0.0,
				TicksPaint = null,
				ShowSeparatorLines = false,
				IsVisible = false,
				Padding = new Padding(0.0, 0.0, 0.0, 0.0)
			}
		};
		YAxes = new Axis[1]
		{
			new Axis
			{
				Padding = new Padding(0.0, 0.0, 0.0, 0.0),
				IsVisible = false,
				TextSize = 0.0,
				TicksPaint = null,
				ShowSeparatorLines = false
			}
		};
	}

	private static double[] ResolveDouble(IReadOnlyList<double> items, int count)
	{
		int count2 = items.Count;
		if (count2 > 2 && count > 0 && count < count2)
		{
			List<double> list = new List<double>(count);
			double num = (double)(count2 - 2) / (double)(count - 2);
			int num2 = 0;
			list.Add(items[0]);
			for (int i = 0; i < count - 2; i++)
			{
				int num3 = (int)Math.Floor((double)(i + 1) * num) + 1;
				int num4 = (int)Math.Floor((double)(i + 2) * num) + 1;
				if (num4 > count2)
				{
					num4 = count2;
				}
				double num5 = 0.0;
				double num6 = 0.0;
				int num7 = 0;
				for (int j = num3; j < num4; j++)
				{
					num5 += (double)j;
					num6 += items[j];
					num7++;
				}
				if (num7 > 0)
				{
					num5 /= (double)num7;
					num6 /= (double)num7;
				}
				else
				{
					num5 = num3;
					num6 = items[Math.Min(num3, count2 - 1)];
				}
				int num8 = (int)Math.Floor((double)i * num) + 1;
				int num9 = num3;
				double num10 = num2;
				double num11 = items[num2];
				double num12 = -1.0;
				int num13 = num8;
				for (int k = num8; k < num9; k++)
				{
					double num14 = Math.Abs((num10 - num5) * (items[k] - num11) - (num10 - (double)k) * (num6 - num11)) * 0.5;
					if (num14 > num12)
					{
						num12 = num14;
						num13 = k;
					}
				}
				list.Add(items[num13]);
				num2 = num13;
			}
			list.Add(items[count2 - 1]);
			return list.ToArray();
		}
		return items.ToArray();
	}

	private static int CalculateValueString(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return int.MaxValue;
		}
		if (!int.TryParse(new string(value.Where(char.IsDigit).ToArray()), out var result))
		{
			return int.MaxValue;
		}
		return result;
	}

	private void RunAction5()
	{
		UpdateAsync3().ApplyTask(flag: false);
	}

	private async Task UpdateAsync3()
	{
		List<CityModel2> source = await ListHelper.GetListAsync();
		await Task.Delay(500);
		Servers = source.OrderBy((CityModel2 cityModel226) => CalculateValueString(cityModel226.Ping)).ThenBy((CityModel2 cityModel227) => cityModel227.City).ToList();
		if (!AppSettings.Stored.GetInternetChoosenServer().IsNullOrEmptyOrLiteralNull() && Servers.Any((CityModel2 cityModel228) => cityModel228.City == AppSettings.Stored.GetInternetChoosenServer()))
		{
			ChoosenServer = Servers.First((CityModel2 cityModel229) => cityModel229.City == AppSettings.Stored.GetInternetChoosenServer());
			return;
		}
		List<CityModel2> servers = Servers;
		if (servers != null && servers.Count > 0)
		{
			ChoosenServer = Servers[0];
		}
	}

	private void ApplyATRDto(ATRDto aTRDto)
	{
		Name = aTRDto.Name;
		Date = aTRDto.Date;
		if (TestingTickrates.Any((TickNameModel tickNameModel38) => tickNameModel38.Name == aTRDto.Name2))
		{
			ChoosenTickrate = TestingTickrates.First((TickNameModel tickNameModel39) => tickNameModel39.Name == aTRDto.Name2);
		}
		else
		{
			ChoosenTickrate = TestingTickrates[0];
		}
		IsAdvancedTest = aTRDto.AT;
		ATickRate = aTRDto.ATickRate;
		APacketSize = aTRDto.APacketSize;
		IsRandomPacket = aTRDto.IsRandomPacket;
		AMaxPacketSize = aTRDto.AMaxPacketSize;
		AMinPacketSize = aTRDto.AMinPacketSize;
		ATestTime = aTRDto.ATestTime;
		AChunkSize = aTRDto.AChunkSize;
		FinalDownloadSpeed = aTRDto.ISU;
		FinalUploadSpeed = aTRDto.ISD;
		Results = aTRDto.ULPDto;
		AddEntry(0, null);
		AddEntry(1, null);
		AddEntry(2, null);
		ApplyATRDto2(aTRDto);
	}

	private void ApplyATRDto2(ATRDto aTRDto)
	{
		ApplyATRDtoAsync(aTRDto).ApplyTask(flag: false);
	}

	private async Task ApplyATRDtoAsync(ATRDto aTRDto)
	{
		int num = 0;
		while (Servers.Count == 1)
		{
			await Task.Delay(20);
			if (num++ > 100)
			{
				break;
			}
		}
		if (Servers.Any((CityModel2 cityModel255) => cityModel255.City == aTRDto.ChoosenServer))
		{
			ChoosenServer = Servers.First((CityModel2 cityModel256) => cityModel256.City == aTRDto.ChoosenServer);
		}
		else
		{
			ChoosenTickrate = TestingTickrates[0];
		}
	}

	private void BackToPage(bool enabled)
	{
		UpdateAsyncBoolean(enabled).ApplyTask(flag: false);
	}

	private async Task UpdateAsyncBoolean(bool enabled)
	{
		await VisualUtils.GoDarkCollapsed(_internetTestUc.ResultsGrid);
		await VisualUtils.GoDarkCollapsed(_internetTestUc.TestingGrid);
		await VisualUtils.GoDarkCollapsed(_internetTestUc.AdvancedGrid);
		await VisualUtils.GoDarkCollapsed(_internetTestUc.StartGrid);
		if (Results.ULP.Count > 0)
		{
			await VisualUtils.GoDarkCollapsed(_internetTestUc.CancelButton);
			VisualUtils.GoVisibleVisNoWait(_internetTestUc.ResultsButton);
			ForceStopString(LocalizationService.GetString("InetTestResultsDesc"), Brushes.White);
			if (AppSettings.Stored.GetShowInternetResultsInstantly().GetValueOrDefault() && !enabled)
			{
				await VisualUtils.GoVisibleVis(_internetTestUc.ResultsGrid);
				Results2();
			}
			else
			{
				await VisualUtils.GoVisibleVis(_internetTestUc.TestingGrid);
				RunAction6();
			}
		}
		else
		{
			await VisualUtils.GoDarkCollapsed(_internetTestUc.ResultsButton);
			VisualUtils.GoVisibleVisNoWait(_internetTestUc.CancelButton);
			VisualUtils.GoVisibleVisNoWait(_internetTestUc.StartGrid);
		}
		await Task.Delay(300);
	}

	private void RunAction6()
	{
		RunActionInt32(0);
		RunActionInt32(1);
		RunActionInt32(2);
	}

	private void RunActionInt32(int value)
	{
		Task.Run(delegate
		{
			List<PingModel> list = value switch
			{
				0 => Results.ULP,
				1 => Results.DP,
				2 => Results.UP,
				_ => null,
			};
			if (list != null && list.Count >= 2)
			{
				SubEntry subEntry = ResolveSubEntry(list);
				_internetTestUc.Dispatcher.Invoke(delegate
				{
					RunAction7(value, subEntry);
				});
			}
		});
		OnPropertyChanged("Calculate");
	}

	private SubEntry ResolveSubEntry(List<PingModel> items)
	{
		List<double> list = items.Select((PingModel pingModel30) => pingModel30.Ping).ToList();
		double num = DoubleExtensions.CalculateValue(list);
		double amount = DoubleExtensions.CalculateValueDouble(list);
		double num2 = list.Min();
		double num3 = list.Max();
		double amount2 = DoubleExtensions.CalculateValue2(list);
		int count = items.Count((PingModel pingModel31) => !pingModel31.Success);
		bool flag = num3 - num2 > 40.0;
		double num4 = (IsAdvancedTest ? (1000.0 / (double)_count) : (1000.0 / (double)ChoosenTickrate.GetNumber()));
		double num5 = 0.0 - num4;
		int num6 = 0;
		for (int i = 0; i < items.Count; i++)
		{
			double num7 = ((i > 0) ? (items[i].Ping - items[i - 1].Ping) : 0.0);
			double num8 = items[i].Ping - num;
			if ((num7 >= num4 || num7 <= num5 || num8 >= num4 || num8 <= num5 || !items[i].Success) && (num7 >= num4 || num7 <= num5))
			{
				num6++;
			}
		}
		return new SubEntry(num, amount, num2, num3, amount2, count, num6, flag);
	}

	private void RunAction7(int value, SubEntry subEntry)
	{
		switch (value)
		{
		case 0:
			UnloadedMeanPing = ((int)subEntry.GetAmount()).ToString();
			UnloadedMedianPing = ((int)subEntry.GetAmount2()).ToString();
			UnloadedMaxPing = ((int)subEntry.GetAmount4()).ToString();
			UnloadedMinPing = ((int)subEntry.GetAmount3()).ToString();
			UnloadedJitterPing = BoosterXStringExtensions.FormatText2(subEntry.GetAmount5().ToString(), 2);
			UnloadedLostPing = subEntry.GetNumber().ToString();
			UnloadedOverSyncCountPing = subEntry.GetNumber2().ToString();
			break;
		case 1:
			DownloadMeanPing = ((int)subEntry.GetAmount()).ToString();
			DownloadMedianPing = ((int)subEntry.GetAmount2()).ToString();
			DownloadMaxPing = ((int)subEntry.GetAmount4()).ToString();
			DownloadMinPing = ((int)subEntry.GetAmount3()).ToString();
			DownloadJitterPing = BoosterXStringExtensions.FormatText2(subEntry.GetAmount5().ToString(), 2);
			DownloadLostPing = subEntry.GetNumber().ToString();
			DownloadOverSyncCountPing = subEntry.GetNumber2().ToString();
			break;
		case 2:
			UploadMeanPing = ((int)subEntry.GetAmount()).ToString();
			UploadMedianPing = ((int)subEntry.GetAmount2()).ToString();
			UploadMaxPing = ((int)subEntry.GetAmount4()).ToString();
			UploadMinPing = ((int)subEntry.GetAmount3()).ToString();
			UploadJitterPing = BoosterXStringExtensions.FormatText2(subEntry.GetAmount5().ToString(), 2);
			UploadLostPing = subEntry.GetNumber().ToString();
			UploadOverSyncCountPing = subEntry.GetNumber2().ToString();
			break;
		}
	}

	private void RunAction8()
	{
		_timer.Stop();
		_timer.Start();
	}

	private void RunAction9()
	{
		_timer.Stop();
		bool flag = false;
		bool flag2 = false;
		if (_aTickRate != null)
		{
			int value = DoubleExtensions.CalculateValueString(_aTickRate);
			_count = DoubleHelper.CalculateValue(value, 1, 128);
			_aTickRate = null;
			OnPropertyChanged("ATickRate");
		}
		if (_aPacketSize != null)
		{
			int value2 = DoubleExtensions.CalculateValueString(_aPacketSize);
			_count2 = DoubleHelper.CalculateValue(value2, 1, 2000);
			_aPacketSize = null;
			OnPropertyChanged("APacketSize");
		}
		AppSettings.Stored.SetInternetAPacketSize(_count2);
		if (_aMinPacketSize != null)
		{
			int value3 = DoubleExtensions.CalculateValueString(_aMinPacketSize);
			_count4 = DoubleHelper.CalculateValue(value3, 1, 2000);
			_aMinPacketSize = null;
			flag = true;
		}
		if (_aMaxPacketSize != null)
		{
			int value4 = DoubleExtensions.CalculateValueString(_aMaxPacketSize);
			_count3 = DoubleHelper.CalculateValue(value4, 1, 2000);
			_aMaxPacketSize = null;
			flag2 = true;
		}
		if (_count4 > _count3)
		{
			_count3 = _count4;
		}
		if (_count3 < _count4)
		{
			_count4 = _count3;
		}
		AppSettings.Stored.SetInternetAMinPacketSize(_count4);
		AppSettings.Stored.SetInternetAMaxPacketSize(_count3);
		if (flag)
		{
			OnPropertyChanged("AMinPacketSize");
		}
		if (flag2)
		{
			OnPropertyChanged("AMaxPacketSize");
		}
		if (_aChunkSize != null)
		{
			int value5 = DoubleExtensions.CalculateValueString(_aChunkSize);
			_count5 = DoubleHelper.CalculateValue(value5, 256, 1450);
			AppSettings.Stored.SetInternetAChunkSize(_count5);
			_aChunkSize = null;
			OnPropertyChanged("AChunkSize");
		}
		if (_aTestTime != null)
		{
			int value6 = DoubleExtensions.CalculateValueString(_aTestTime);
			_count6 = DoubleHelper.CalculateValue(value6, 5, 300);
			AppSettings.Stored.SetInternetATestTime(_count6);
			_aTestTime = null;
			OnPropertyChanged("ATestTime");
		}
	}

	private Task ApplyCancellationTokenAsync(CancellationToken cancellationToken, TimeSpan timeout)
	{
		return ApplyCancellationTokenAsyncCancellationToken(cancellationToken, timeout);
	}

	private async Task ApplyCancellationTokenAsyncCancellationToken(CancellationToken cancellationToken, TimeSpan timeout)
	{
		IsDownloading = true;
		FinalDownloadSpeed = BoosterXStringExtensions.FormatText2((await _speedTestService.CancelOperationAsync(cancellationToken, timeout, 5)).ToString(), 2) + " Mbps";
		SpeedText = "0";
		ApplyTimeSpan(TimeSpan.FromSeconds(0.5), 180.0);
	}

	private Task ApplyCancellationTokenAsync2(CancellationToken cancellationToken, TimeSpan timeout)
	{
		return ApplyCancellationTokenAsync3(cancellationToken, timeout);
	}

	private async Task ApplyCancellationTokenAsync3(CancellationToken cancellationToken, TimeSpan timeout)
	{
		IsDownloading = false;
		FinalUploadSpeed = BoosterXStringExtensions.FormatText2((await _speedTestService.CancelOperationAsyncCancellationToken(cancellationToken, timeout, 5)).ToString(), 2) + " Mbps";
		SpeedText = "0";
		ApplyTimeSpan(TimeSpan.FromSeconds(0.5), 180.0);
	}

	private async Task ApplyCancellationTokenAsync4(CancellationToken cancellationToken)
	{
		try
		{
			CityModel cityModel = await CityModelHelper.RunSynchronizedAsync(enabled: false, cancellationToken);
			_speedTestService.ApplyCityModel(cityModel);
		}
		catch
		{
			_speedTestService.ApplyCityModel(CityModelHelper.GetCityModel());
		}
	}

	private void ResetState()
	{
		Results.ULP.Clear();
		Results.DP.Clear();
		Results.UP.Clear();
	}

	private void Rename2()
	{
		string path = Path.Combine(DisabledDevicesService.Text16, _name + ".ix");
		if (File.Exists(path))
		{
			File.Delete(path);
			_name = Name;
		}
		string contents = PinCryptoService.Encrypt(JsonConvert.FormatText13(new ATRDto
		{
			Name = Name,
			Date = Date,
			AT = IsAdvancedTest,
			ChoosenServer = ChoosenServer.City,
			ATickRate = ATickRate,
			AMaxPacketSize = AMaxPacketSize,
			AMinPacketSize = AMinPacketSize,
			APacketSize = APacketSize,
			ATestTime = ATestTime,
			AChunkSize = AChunkSize,
			Name2 = ChoosenTickrate.Name,
			IsRandomPacket = IsRandomPacket,
			ULPDto = Results,
			ISD = FinalUploadSpeed,
			ISU = FinalDownloadSpeed
		}, (JsonSerializerResult3)1));
		path = Path.Combine(DisabledDevicesService.Text16, Name + ".ix");
		File.WriteAllText(path, contents);
	}

	private void DeletePath()
	{
		File.Delete(Path.Combine(DisabledDevicesService.Text16, Name + ".ix"));
	}

	public void Results2()
	{
		UpdateAsync4().ApplyTask(flag: false);
	}

	private async Task UpdateAsync4()
	{
		RunAction6();
		int num = 0;
		while (UploadMeanPing == null)
		{
			await Task.Delay(20);
			if (num++ > 250)
			{
				break;
			}
		}
		int num2 = Convert.ToInt32(UnloadedOverSyncCountPing);
		int num3 = Convert.ToInt32(UnloadedLostPing);
		int num4 = Convert.ToInt32(UnloadedMeanPing);
		int num5 = Convert.ToInt32(UnloadedMinPing);
		int num6 = Convert.ToInt32(UnloadedMaxPing);
		bool flag = Math.Abs(num4 - num5) > 30 || Math.Abs(num4 - num6) > 30;
		int num7 = Convert.ToInt32(DownloadOverSyncCountPing);
		int num8 = Convert.ToInt32(DownloadLostPing);
		int num9 = Convert.ToInt32(DownloadMeanPing);
		int num10 = Convert.ToInt32(DownloadMinPing);
		int num11 = Convert.ToInt32(DownloadMaxPing);
		bool flag2 = Math.Abs(num9 - num10) > 30 || Math.Abs(num9 - num11) > 30;
		int num12 = Convert.ToInt32(UploadOverSyncCountPing);
		int num13 = Convert.ToInt32(UploadLostPing);
		int num14 = Convert.ToInt32(UploadMeanPing);
		int num15 = Convert.ToInt32(UploadMinPing);
		int num16 = Convert.ToInt32(UploadMaxPing);
		bool flag3 = Math.Abs(num14 - num15) > 30 || Math.Abs(num14 - num16) > 30;
		MainResDesc = LocalizationService.GetString("CurrentMoment") + DateString + " " + LocalizationService.GetString("InternetFor") + " " + ChoosenTickrate.Name + " ";
		if (num2 < 5 && num3 == 0 && !flag)
		{
			MainRes = LocalizationService.GetString("godlike");
			MainResColor = VisualUtils.mainColor;
			MainResDesc += LocalizationService.GetString("INETperfect");
		}
		else if (num2 < 40 && num3 < 2)
		{
			MainRes = LocalizationService.GetString("Optimall");
			MainResColor = VisualUtils.greenColor;
			MainResDesc += LocalizationService.GetString("INETnormal");
		}
		else
		{
			MainRes = LocalizationService.GetString("Bad");
			MainResColor = VisualUtils.redColor;
			MainResDesc += LocalizationService.GetString("INETbad");
		}
		if (num2 > 40)
		{
			MainPingDesc = LocalizationService.GetString("PingHighNotStable") + ChoosenServer.City + ".";
		}
		else if (num4 < 50)
		{
			MainPingDesc = LocalizationService.GetString("PingPerfect") + ChoosenServer.City + ".";
		}
		else if (num4 < 100)
		{
			MainPingDesc = LocalizationService.GetString("PingNormal") + ChoosenServer.City + ".";
		}
		else
		{
			MainPingDesc = LocalizationService.GetString("PingHighStable") + ChoosenServer.City + ". " + LocalizationService.GetString("PingHighStable2");
		}
		if (num7 < 5 && num8 == 0 && !flag2 && num4 - num9 < 30)
		{
			BufferBloatMain = LocalizationService.GetString("godlike");
			BufferBloatMainColor = VisualUtils.mainColor;
			DownloadResDesc = LocalizationService.GetString("BufferbloatPerfectDownload");
		}
		else if (num7 < 40 && num8 < 2 && num4 - num9 < 30)
		{
			BufferBloatMain = LocalizationService.GetString("Optimall");
			BufferBloatMainColor = VisualUtils.greenColor;
			DownloadResDesc = LocalizationService.GetString("BufferbloatNormalDownload");
		}
		else
		{
			BufferBloatMain = LocalizationService.GetString("Bad");
			BufferBloatMainColor = VisualUtils.redColor;
			DownloadResDesc = LocalizationService.GetString("BufferbloatBadDownload");
		}
		if (num12 == 0 && num13 == 0 && !flag3)
		{
			BufferBloatMain2 = LocalizationService.GetString("godlike");
			BufferBloatMain2Color = VisualUtils.mainColor;
			UploadResDesc = LocalizationService.GetString("BufferbloatPerfectUpload");
		}
		else if (num12 < 40 && num13 < 2 && num4 - num14 < 30)
		{
			BufferBloatMain2 = LocalizationService.GetString("Optimall");
			BufferBloatMain2Color = VisualUtils.greenColor;
			UploadResDesc = LocalizationService.GetString("BufferbloatNormalUpload");
		}
		else
		{
			BufferBloatMain2 = LocalizationService.GetString("Bad");
			BufferBloatMain2Color = VisualUtils.redColor;
			UploadResDesc = LocalizationService.GetString("BufferbloatBadUpload");
		}
	}

	private void ForceStopString(string value, SolidColorBrush brush)
	{
		UpdateAsyncString(value, brush).ApplyTask(flag: false);
	}

	private async Task UpdateAsyncString(string value, SolidColorBrush brush)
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

	private void OnTick(object sender, EventArgs e)
	{
		RunAction9();
	}

	private async void ExecuteStart(object value)
	{
		if (_isEnabled)
		{
			return;
		}
		_isEnabled = true;
		IsAdvancedTest = false;
		_cts = new CancellationTokenSource();
		CancellationToken token = _cts.Token;
		Task task = ApplyCancellationTokenAsync4(token);
		ForceStopString(LocalizationService.GetString("StartOptim"), Brushes.White);
		await VisualUtils.GoDarkCollapsed(_internetTestUc.StartGrid);
		await VisualUtils.GoVisibleVis(_internetTestUc.TestingGrid);
		VisualUtils.GoDarkCollapsedNoWait(_internetTestUc.ResultsButton);
		VisualUtils.GoVisibleVisNoWait(_internetTestUc.CancelButton);
		ForceStopString(LocalizationService.GetString("InetTestStatus1"), Brushes.White);
		FinalDownloadSpeed = "0 Mbps";
		FinalUploadSpeed = "0 Mbps";
		_count7 = 0;
		Results.ULP.Clear();
		_udpClientManager.RunActionString(ChoosenServer.IP, ChoosenServer.Port, 12, ChoosenTickrate.GetNumber(), 200);
		await Task.Delay(13000);
		_udpClientManager.CancelOperation();
		Results.ULP = _udpClientManager.GetPingModel2();
		RunAction6();
		if (token.IsCancellationRequested)
		{
			_isEnabled = false;
			return;
		}
		ForceStopString(LocalizationService.GetString("InetTestStatus2"), Brushes.White);
		ApplyTimeSpan(TimeSpan.FromSeconds(0.5), 0.0);
		await Task.Delay(1000);
		if (token.IsCancellationRequested)
		{
			_isEnabled = false;
			return;
		}
		ForceStopString(LocalizationService.GetString("InetTestStatus3"), Brushes.White);
		await task;
		_count7 = 1;
		Task task2 = ApplyCancellationTokenAsync(token, TimeSpan.FromSeconds(14.0));
		await Task.Delay(2000);
		ForceStopString(LocalizationService.GetString("InetTestStatus4"), Brushes.White);
		Results.DP.Clear();
		_udpClientManager.RunActionString(ChoosenServer.IP, ChoosenServer.Port, 12, ChoosenTickrate.GetNumber(), 200);
		await Task.Delay(13000);
		_udpClientManager.CancelOperation();
		Results.DP = _udpClientManager.GetPingModel2();
		await task2;
		RunAction6();
		if (token.IsCancellationRequested)
		{
			_isEnabled = false;
			return;
		}
		ForceStopString(LocalizationService.GetString("InetTestStatus5"), Brushes.White);
		_count7 = 2;
		Task task3 = ApplyCancellationTokenAsync2(token, TimeSpan.FromSeconds(14.0));
		if (token.IsCancellationRequested)
		{
			_isEnabled = false;
			return;
		}
		await Task.Delay(2000);
		ForceStopString(LocalizationService.GetString("InetTestStatus6"), Brushes.White);
		Results.UP.Clear();
		_udpClientManager.RunActionString(ChoosenServer.IP, ChoosenServer.Port, 12, ChoosenTickrate.GetNumber(), 200);
		await Task.Delay(13000);
		_udpClientManager.CancelOperation();
		Results.UP = _udpClientManager.GetPingModel2();
		await task3;
		if (token.IsCancellationRequested)
		{
			_isEnabled = false;
			return;
		}
		RunAction6();
		await VisualUtils.GoDarkCollapsed(_internetTestUc.CancelButton);
		VisualUtils.GoVisibleVisNoWait(_internetTestUc.ResultsButton);
		ForceStopString(LocalizationService.GetString("InetTestResultsDesc"), Brushes.White);
		Rename2();
		_isEnabled = false;
	}

	private async void ExecuteShowAdvancedSettings(object value)
	{
		await VisualUtils.GoDarkCollapsed(_internetTestUc.StartGrid);
		await VisualUtils.GoVisibleVis(_internetTestUc.AdvancedGrid);
	}

	private async void ExecuteBackToStart(object value)
	{
		await VisualUtils.GoDarkCollapsed(_internetTestUc.TestingGrid);
		await VisualUtils.GoDarkCollapsed(_internetTestUc.AdvancedGrid);
		await VisualUtils.GoVisibleVis(_internetTestUc.StartGrid);
	}

	private async void ExecuteStartAdv(object value)
	{
		if (!LicenseStateStore.IsProActive() || _isEnabled)
		{
			return;
		}
		_isEnabled = true;
		IsAdvancedTest = true;
		_cts = new CancellationTokenSource();
		CancellationToken token = _cts.Token;
		Task task = ApplyCancellationTokenAsync4(token);
		ForceStopString(LocalizationService.GetString("StartOptim"), Brushes.White);
		await VisualUtils.GoDarkCollapsed(_internetTestUc.StartGrid);
		await VisualUtils.GoDarkCollapsed(_internetTestUc.AdvancedGrid);
		await VisualUtils.GoVisibleVis(_internetTestUc.TestingGrid);
		VisualUtils.GoDarkCollapsedNoWait(_internetTestUc.ResultsButton);
		VisualUtils.GoVisibleVisNoWait(_internetTestUc.CancelButton);
		FinalDownloadSpeed = "0 Mbps";
		FinalUploadSpeed = "0 Mbps";
		ApplyTimeSpan(TimeSpan.FromSeconds(0.5), 0.0);
		_udpClientManager.RunAction(_count5);
		int num = Math.Max(1, _count6);
		int count = ((_count > 0) ? _count : ChoosenTickrate.GetNumber());
		int count2 = Math.Max(1, _count2);
		int num2 = Math.Max(1, _count4);
		int count3 = Math.Max(num2, _count3);
		ForceStopString(LocalizationService.GetString("InetTestStatus1"), Brushes.White);
		_count7 = 0;
		Results.ULP.Clear();
		if (IsRandomPacket)
		{
			_udpClientManager.RunAction2(ChoosenServer.IP, ChoosenServer.Port, num, count, num2, count3);
		}
		else
		{
			_udpClientManager.RunActionString(ChoosenServer.IP, ChoosenServer.Port, num, count, count2);
		}
		await Task.Delay(TimeSpan.FromSeconds(num));
		_udpClientManager.CancelOperation();
		Results.ULP = _udpClientManager.GetPingModel2();
		RunAction6();
		if (token.IsCancellationRequested)
		{
			_isEnabled = false;
			return;
		}
		if (_aBufferbloat)
		{
			ForceStopString(LocalizationService.GetString("InetTestStatus2"), Brushes.White);
			ApplyTimeSpan(TimeSpan.FromSeconds(0.5), 0.0);
			await Task.Delay(1000);
			if (token.IsCancellationRequested)
			{
				_isEnabled = false;
				return;
			}
			ForceStopString(LocalizationService.GetString("InetTestStatus3"), Brushes.White);
			await task;
			_count7 = 1;
			Task task2 = ApplyCancellationTokenAsync(token, TimeSpan.FromSeconds(num + 1));
			await Task.Delay(2000);
			ForceStopString(LocalizationService.GetString("InetTestStatus4"), Brushes.White);
			Results.DP.Clear();
			if (IsRandomPacket)
			{
				_udpClientManager.RunAction2(ChoosenServer.IP, ChoosenServer.Port, num, count, num2, count3);
			}
			else
			{
				_udpClientManager.RunActionString(ChoosenServer.IP, ChoosenServer.Port, num, count, count2);
			}
			await Task.Delay(TimeSpan.FromSeconds(num));
			_udpClientManager.CancelOperation();
			Results.DP = _udpClientManager.GetPingModel2();
			await task2;
			RunAction6();
			if (token.IsCancellationRequested)
			{
				_isEnabled = false;
				return;
			}
			ForceStopString(LocalizationService.GetString("InetTestStatus5"), Brushes.White);
			_count7 = 2;
			Task task3 = ApplyCancellationTokenAsync2(token, TimeSpan.FromSeconds(num + 1));
			if (token.IsCancellationRequested)
			{
				_isEnabled = false;
				return;
			}
			await Task.Delay(2000);
			ForceStopString(LocalizationService.GetString("InetTestStatus6"), Brushes.White);
			Results.UP.Clear();
			if (IsRandomPacket)
			{
				_udpClientManager.RunAction2(ChoosenServer.IP, ChoosenServer.Port, num, count, num2, count3);
			}
			else
			{
				_udpClientManager.RunActionString(ChoosenServer.IP, ChoosenServer.Port, num, count, count2);
			}
			await Task.Delay(TimeSpan.FromSeconds(num));
			_udpClientManager.CancelOperation();
			Results.UP = _udpClientManager.GetPingModel2();
			await task3;
			if (token.IsCancellationRequested)
			{
				_isEnabled = false;
				return;
			}
			RunAction6();
		}
		await task;
		await VisualUtils.GoDarkCollapsed(_internetTestUc.CancelButton);
		VisualUtils.GoVisibleVisNoWait(_internetTestUc.ResultsButton);
		ForceStopString(LocalizationService.GetString("InetTestResultsDesc"), Brushes.White);
		Rename2();
		_isEnabled = false;
	}

	private void ExecuteForceStop(object value)
	{
		if (_cts != null)
		{
			_udpClientManager.CancelOperation();
			_cts.Cancel();
			ForceStopString(LocalizationService.GetString("InetTestStatusCancel"), Brushes.Red);
		}
	}

	private async void ExecuteRestart(object value)
	{
		if (_cts != null)
		{
			_udpClientManager.CancelOperation();
			_cts.Cancel();
		}
		ResetState();
		RunAction2();
		DeletePath();
		await VisualUtils.GoDarkCollapsed(_internetTestUc.ResultsGrid);
		await VisualUtils.GoDarkCollapsed(_internetTestUc.TestingGrid);
		await VisualUtils.GoDarkCollapsed(_internetTestUc.AdvancedGrid);
		VisualUtils.GoVisibleVisNoWait(_internetTestUc.StartGrid);
	}

	private void ExecuteRename(object value)
	{
		Rename2();
	}

	private void ExecuteDelete(object value)
	{
		ResetState();
		DeletePath();
		__value.Models.Remove(this);
		if (__value.Models.Count == 0)
		{
			__value.NewTestCommand.Execute(null);
		}
	}

	private void ExecuteBackToPage(object value)
	{
		BackToPage(enabled: true);
	}

	private async void ExecuteResults(object value)
	{
		await VisualUtils.GoDarkCollapsed(_internetTestUc.StartGrid);
		await VisualUtils.GoDarkCollapsed(_internetTestUc.TestingGrid);
		await VisualUtils.GoDarkCollapsed(_internetTestUc.AdvancedGrid);
		await VisualUtils.GoVisibleVis(_internetTestUc.ResultsGrid);
		Results2();
	}
}
