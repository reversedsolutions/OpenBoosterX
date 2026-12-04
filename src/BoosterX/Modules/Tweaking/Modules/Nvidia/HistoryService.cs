using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Input;
using System.Windows.Media.Imaging;
using BoosterX.Core;
using Material.Icons;

namespace BoosterX.Modules.Tweaking.Modules.Nvidia;

internal sealed class HistoryService : ObservableViewModelBase
{
	private readonly SectionKeyModel _name;

	private readonly Action<SectionKeyModel> _callback;

	private readonly IReadOnlyDictionary<string, MaterialIconKind> _readOnlyDictionary;

	private readonly string _name2;

	private BitmapSource _imageIcon;

	private int _count;

	private bool _isFirstInGroup;

	private bool _isLastInGroup;

	public string Name => FormatTextString(_name.Name);

	public string Header
	{
		get
		{
			if (_name.Count <= 0)
			{
				return Name;
			}
			return $"{Name} ({_name.Count})";
		}
	}

	public bool IsHeader => _name.IsHeader;

	public bool IsExpanded => _name.IsExpanded;

	public bool IsFirstInGroup => _isFirstInGroup;

	public bool IsLastInGroup => _isLastInGroup;

	public MaterialIconKind Icon => GetMaterialIconKind();

	public BitmapSource ImageIcon => _imageIcon;

	public ObservableCollection<DisplayValueModel> Values => _name.Values;

	public ICommand ToggleHeaderCommand { get; }

	public HistoryService(SectionKeyModel sectionKeyModel, Action<SectionKeyModel> callback, IReadOnlyDictionary<string, MaterialIconKind> map, IReadOnlyDictionary<string, string> map2)
	{
		_name = sectionKeyModel ?? throw new ArgumentNullException("model");
		_callback = callback;
		_readOnlyDictionary = map;
		ToggleHeaderCommand = new RelayCommand(ExecuteToggleHeader);
		if (!IsHeader && map2 != null && map2.TryGetValue(FormatText2(_name.SectionKey, _name.Name), out var value) && ValidateString(value))
		{
			_name2 = value;
		}
	}

	internal string GetText()
	{
		return _name.SectionKey;
	}

	internal void RunAction2()
	{
		OnPropertyChanged("IsExpanded");
	}

	internal void RunActionBoolean(bool enabled, bool flag)
	{
		if (_isFirstInGroup != enabled)
		{
			_isFirstInGroup = enabled;
			OnPropertyChanged("IsFirstInGroup");
		}
		if (_isLastInGroup != flag)
		{
			_isLastInGroup = flag;
			OnPropertyChanged("IsLastInGroup");
		}
	}

	internal void RunAction3()
	{
		if (!string.IsNullOrWhiteSpace(_name2) && Interlocked.CompareExchange(ref _count, 1, 0) == 0)
		{
			UpdateAsyncString(_name2);
		}
	}

	private void ToggleHeader()
	{
		if (IsHeader)
		{
			_callback?.Invoke(_name);
			OnPropertyChanged("IsExpanded");
		}
	}

	private static string FormatText(string value)
	{
		string @string = LocalizationService.GetString(value);
		if (!string.IsNullOrWhiteSpace(@string))
		{
			return @string;
		}
		return value ?? string.Empty;
	}

	private static string FormatTextString(string value)
	{
		if (value != null && value.StartsWith("HistoryDiskFreeSpace|", StringComparison.Ordinal))
		{
			return string.Format(LocalizationService.GetString("HistoryDiskFreeSpace"), value.Substring(21));
		}
		return FormatText(value);
	}

	private MaterialIconKind GetMaterialIconKind()
	{
		if (!IsHeader && (string.Equals(_name.SectionKey, "BoosterX.Json", StringComparison.Ordinal) || string.Equals(_name.SectionKey, "BoosterX.MyTweaks", StringComparison.Ordinal)) && _readOnlyDictionary != null && _readOnlyDictionary.TryGetValue(_name.Name, out var value))
		{
			return value;
		}
		if (!IsHeader && _name.SectionKey.StartsWith("BoosterX.Network:", StringComparison.Ordinal) && LinkNegotiationProcessHelper.Cache.TryGetValue(_name.IconKey, out var value2))
		{
			return value2;
		}
		if (!IsHeader && !string.IsNullOrWhiteSpace(_name.IconKey) && Enum.TryParse<MaterialIconKind>(_name.IconKey, ignoreCase: true, out var result))
		{
			return result;
		}
		return ResolveMaterialIconKind(_name.SectionKey);
	}

	internal static string FormatText2(string value, string text)
	{
		return (value ?? string.Empty) + "|" + (text ?? string.Empty);
	}

	internal static bool ValidateString(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return false;
		}
		string text = Path.GetExtension(value).ToLowerInvariant();
		if (text != null)
		{
			int length = text.Length;
			if (length != 4)
			{
				if (length == 5 && text == ".jpeg")
				{
					goto IL_0131;
				}
			}
			else
			{
				switch (text[1])
				{
				case 's':
					break;
				case 'b':
					goto IL_00bb;
				case 'c':
					goto IL_00ca;
				case 'd':
					goto IL_00d9;
				case 'e':
					goto IL_00e8;
				case 'i':
					goto IL_00f7;
				case 'j':
					goto IL_0106;
				case 'o':
					goto IL_0115;
				case 'p':
					goto IL_0124;
				default:
					goto IL_0135;
				}
				if (text == ".sys" || text == ".scr")
				{
					goto IL_0131;
				}
			}
		}
		goto IL_0135;
		IL_0106:
		if (text == ".jpg")
		{
			goto IL_0131;
		}
		goto IL_0135;
		IL_00f7:
		if (text == ".ico")
		{
			goto IL_0131;
		}
		goto IL_0135;
		IL_00e8:
		if (text == ".exe")
		{
			goto IL_0131;
		}
		goto IL_0135;
		IL_00d9:
		if (text == ".dll")
		{
			goto IL_0131;
		}
		goto IL_0135;
		IL_00bb:
		if (text == ".bmp")
		{
			goto IL_0131;
		}
		goto IL_0135;
		IL_00ca:
		if (text == ".cpl")
		{
			goto IL_0131;
		}
		goto IL_0135;
		IL_0131:
		return true;
		IL_0135:
		return false;
		IL_0124:
		if (text == ".png")
		{
			goto IL_0131;
		}
		goto IL_0135;
		IL_0115:
		if (text == ".ocx")
		{
			goto IL_0131;
		}
		goto IL_0135;
	}

	private static bool Validate2(string value)
	{
		try
		{
			FileStream fileStream = new FileStream(value, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
			try
			{
				if (fileStream.Length < 64L)
				{
					return false;
				}
				byte[] array = new byte[64];
				if (fileStream.Read(array, 0, array.Length) == array.Length && array[0] == 77 && array[1] == 90)
				{
					int num = BitConverter.ToInt32(array, 60);
					if (num >= array.Length && num <= fileStream.Length - 4L)
					{
						fileStream.Position = num;
						byte[] array2 = new byte[4];
						return fileStream.Read(array2, 0, array2.Length) == array2.Length && array2[0] == 80 && array2[1] == 69 && array2[2] == 0 && array2[3] == 0;
					}
					return false;
				}
				return false;
			}
			finally
			{
				((IDisposable)fileStream).Dispose();
			}
		}
		catch (IOException)
		{
			return false;
		}
		catch (UnauthorizedAccessException)
		{
			return false;
		}
	}

	private async Task UpdateAsyncString(string value)
	{
		try
		{
			if (!ValidateString(value))
			{
				return;
			}
			bool flag;
			switch (Path.GetExtension(value).ToLowerInvariant())
			{
			default:
				flag = false;
				break;
			case ".ico":
			case ".png":
			case ".jpg":
			case ".jpeg":
			case ".bmp":
				flag = true;
				break;
			}
			bool isEnabled = flag;
			if (isEnabled || Validate2(value))
			{
				_imageIcon = await Task.Run(async () => isEnabled ? (await FileUtilsService.UpdateUiAsyncString(value)) : (await FileUtilsService.UpdateUiAsync(value)));
				OnPropertyChanged("ImageIcon");
			}
		}
		catch (Exception exception)
		{
			Interlocked.Exchange(ref _count, 0);
			AppLogger.WarnString("[History] Failed to load comparison icon for " + _name.Name, exception);
		}
	}

	private static MaterialIconKind ResolveMaterialIconKind(string value)
	{
		if (value != null && value.StartsWith("BoosterX.Network:", StringComparison.Ordinal))
		{
			return MaterialIconKind.Lan;
		}
		if (value != null && value.StartsWith("BoosterX.Nvidia:", StringComparison.Ordinal))
		{
			return MaterialIconKind.ExpansionCard;
		}
		if (value != null && value.StartsWith("Bios:", StringComparison.Ordinal))
		{
			return MaterialIconKind.Memory;
		}
		return value switch
		{
			"Games" => MaterialIconKind.ControllerClassic, 
			"Memory" => MaterialIconKind.Memory, 
			"Windows" => MaterialIconKind.MicrosoftWindows, 
			"Drivers" => MaterialIconKind.ExpansionCard, 
			"Monitors" => MaterialIconKind.Monitor, 
			"Hardware" => MaterialIconKind.Devices, 
			"BoosterX.Json" => MaterialIconKind.Tune, 
			"BoosterX.Appx" => MaterialIconKind.Apps, 
			"WindowsUpdates" => MaterialIconKind.Update, 
			"BoosterX.Power" => MaterialIconKind.Power, 
			"BoosterX.Audio" => MaterialIconKind.VolumeHigh, 
			"RunningProcesses" => MaterialIconKind.CogPlay, 
			"BoosterX.Devices" => MaterialIconKind.Devices, 
			"BoosterX.Features" => MaterialIconKind.Apps, 
			"BoosterX.Autoruns" => MaterialIconKind.RocketLaunch, 
			"BoosterX.Services" => MaterialIconKind.Cogs, 
			"InstalledPrograms" => MaterialIconKind.Apps, 
			"BoosterX.MyTweaks" => MaterialIconKind.TuneVariant, 
			"BoosterX.Interrupts" => MaterialIconKind.Cpu64Bit, 
			_ => MaterialIconKind.Cog, 
		};
	}

	private void ExecuteToggleHeader(object value)
	{
		ToggleHeader();
	}
}
