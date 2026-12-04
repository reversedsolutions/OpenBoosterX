using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Windows.Media.Animation;
using BoosterX.Core;
using BoosterX.Modules.AppFeatures.Modules.AmdPboTuner;

namespace BoosterX.Modules.AppFeatures.Modules.BottleneckChecker;

public sealed class BottleneckCheckerViewModel : ObservableViewModelBase
{
	public sealed class WidthItem
	{
		private readonly string _text;

		private readonly bool _flag;

		public int Width { get; }

		public int Height { get; }

		public string DisplayName => LocalizationService.GetString(GetText());

		public WidthItem(string value, int count, int count2, bool flag3 = false)
		{
			_text = value;
			Width = count;
			Height = count2;
			_flag = flag3;
		}

		public string GetText()
		{
			return _text;
		}

		public bool GetFlag()
		{
			return _flag;
		}
	}

	internal sealed class NameItem
	{
		private readonly GeForceHelper.NameItem _nameItem;

		private readonly string _text;

		private readonly string[] __string;

		public string Name { get; }

		public NameItem(GeForceHelper.NameItem nameItem)
		{
			_nameItem = nameItem;
			string text;
			if (nameItem != null)
			{
				text = nameItem.Name;
				if (text != null)
				{
					goto IL_0023;
				}
			}
			text = string.Empty;
			goto IL_0023;
			IL_0023:
			Name = text;
			_text = IsAlphanumeric(Name);
			__string = GetText().Split(new char[1] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
		}

		public GeForceHelper.NameItem GetNameItem()
		{
			return _nameItem;
		}

		public string GetText()
		{
			return _text;
		}

		public string[] GetString()
		{
			return __string;
		}
	}

	private readonly BottleneckCheckerPage _bottleneckCheckerPage;

	private readonly List<GeForceHelper.NameItem> _list;

	private readonly List<GeForceHelper.NameItem> _list2;

	private readonly List<NameItem> _list3;

	private readonly List<NameItem> _list4;

	private bool _isEnabled;

	private bool _isEnabled2;

	private int _count = 1920;

	private int _count2 = 1080;

	private GeForceHelper.NameItem _selectedCpu;

	private GeForceHelper.NameItem _selectedGpu;

	private string _cpuSearchText = string.Empty;

	private string _gpuSearchText = string.Empty;

	private bool _isCpuSearchOpen;

	private bool _isGpuSearchOpen;

	private WidthItem _selectedResolution;

	private string _customWidth = "1920";

	private string _customHeight = "1080";

	private int _bottleneckPercent;

	private string _bottleneckMainText = LocalizationService.GetString("Loading");

	private string _bottleneckComment = LocalizationService.GetString("Loading");

	private string _bLToolTip = LocalizationService.GetString("Loading");

	private string _selectionSummary = string.Empty;

	private bool _analyzeFinished = true;

	public ObservableCollection<GeForceHelper.NameItem> CpuOptions { get; }

	public ObservableCollection<GeForceHelper.NameItem> GpuOptions { get; }

	public ObservableCollection<GeForceHelper.NameItem> CpuSearchResults { get; }

	public ObservableCollection<GeForceHelper.NameItem> GpuSearchResults { get; }

	public ObservableCollection<WidthItem> ResolutionPresets { get; }

	public GeForceHelper.NameItem SelectedCpu
	{
		get
		{
			return _selectedCpu;
		}
		set
		{
			SetProperty(ref _selectedCpu, value, "SelectedCpu", RunAction12, Array.Empty<string>());
		}
	}

	public GeForceHelper.NameItem SelectedGpu
	{
		get
		{
			return _selectedGpu;
		}
		set
		{
			SetProperty(ref _selectedGpu, value, "SelectedGpu", RunAction13, Array.Empty<string>());
		}
	}

	public string CpuSearchText
	{
		get
		{
			return _cpuSearchText;
		}
		set
		{
			SetProperty(ref _cpuSearchText, value, "CpuSearchText", SetIsCpuSearchOpen3, Array.Empty<string>());
		}
	}

	public string GpuSearchText
	{
		get
		{
			return _gpuSearchText;
		}
		set
		{
			SetProperty(ref _gpuSearchText, value, "GpuSearchText", SetIsGpuSearchOpen3, Array.Empty<string>());
		}
	}

	public bool IsCpuSearchOpen
	{
		get
		{
			return _isCpuSearchOpen;
		}
		set
		{
			SetProperty(ref _isCpuSearchOpen, value, "IsCpuSearchOpen", RunAction14, Array.Empty<string>());
		}
	}

	public bool IsGpuSearchOpen
	{
		get
		{
			return _isGpuSearchOpen;
		}
		set
		{
			SetProperty(ref _isGpuSearchOpen, value, "IsGpuSearchOpen", RunAction15, Array.Empty<string>());
		}
	}

	public WidthItem SelectedResolution
	{
		get
		{
			return _selectedResolution;
		}
		set
		{
			SetProperty(ref _selectedResolution, value, "SelectedResolution", RunAction10, new string[1] { "IsCustomResolution" });
		}
	}

	public bool IsCustomResolution => SelectedResolution?.GetFlag() ?? false;

	public string CustomWidth
	{
		get
		{
			return _customWidth;
		}
		set
		{
			string item = FormatTextString(value);
			SetProperty(ref _customWidth, item, "CustomWidth", RunAction16, Array.Empty<string>());
		}
	}

	public string CustomHeight
	{
		get
		{
			return _customHeight;
		}
		set
		{
			string item = FormatTextString(value);
			SetProperty(ref _customHeight, item, "CustomHeight", RunAction17, Array.Empty<string>());
		}
	}

	public int BottleneckPercent
	{
		get
		{
			return _bottleneckPercent;
		}
		set
		{
			SetProperty(ref _bottleneckPercent, value, "BottleneckPercent", null, Array.Empty<string>());
		}
	}

	public string BottleneckMainText
	{
		get
		{
			return _bottleneckMainText;
		}
		set
		{
			SetProperty(ref _bottleneckMainText, value, "BottleneckMainText", null, Array.Empty<string>());
		}
	}

	public string BottleneckComment
	{
		get
		{
			return _bottleneckComment;
		}
		set
		{
			SetProperty(ref _bottleneckComment, value, "BottleneckComment", null, Array.Empty<string>());
		}
	}

	public string BLToolTip
	{
		get
		{
			return _bLToolTip;
		}
		set
		{
			SetProperty(ref _bLToolTip, value, "BLToolTip", null, Array.Empty<string>());
		}
	}

	public string SelectionSummary
	{
		get
		{
			return _selectionSummary;
		}
		set
		{
			SetProperty(ref _selectionSummary, value, "SelectionSummary", null, Array.Empty<string>());
		}
	}

	public bool AnalyzeFinished
	{
		get
		{
			return _analyzeFinished;
		}
		set
		{
			SetProperty(ref _analyzeFinished, value, "AnalyzeFinished", null, Array.Empty<string>());
		}
	}

	public RelayCommand ResetToCurrentSetupCommand { get; }

	public BottleneckCheckerViewModel(BottleneckCheckerPage bottleneckCheckerPage)
	{
		_bottleneckCheckerPage = bottleneckCheckerPage;
		_list = GeForceHelper.ResolveNameItem(CpuModel.Cpu);
		_list2 = GeForceHelper.ResolveNameItem(CpuModel.Gpu);
		CpuOptions = new ObservableCollection<GeForceHelper.NameItem>(_list.OrderBy((GeForceHelper.NameItem nameItem15) => nameItem15.Name));
		GpuOptions = new ObservableCollection<GeForceHelper.NameItem>(_list2.OrderBy((GeForceHelper.NameItem nameItem16) => nameItem16.Name));
		CpuSearchResults = new ObservableCollection<GeForceHelper.NameItem>();
		GpuSearchResults = new ObservableCollection<GeForceHelper.NameItem>();
		_list3 = ResolveNameItem2(CpuOptions);
		_list4 = ResolveNameItem2(GpuOptions);
		ResolutionPresets = new ObservableCollection<WidthItem>(CreateWidthItem());
		ResetToCurrentSetupCommand = new RelayCommand(ExecuteResetToCurrentSetup);
		ResetToCurrentSetup();
	}

	public void SetIsCpuSearchOpen()
	{
		RunAction6();
		IsCpuSearchOpen = true;
	}

	public void SetIsGpuSearchOpen()
	{
		RunAction7();
		IsGpuSearchOpen = true;
	}

	public void SetIsCpuSearchOpen2()
	{
		IsCpuSearchOpen = false;
	}

	public void SetIsGpuSearchOpen2()
	{
		IsGpuSearchOpen = false;
	}

	public void RunAction2()
	{
		ApplyNameItem(CpuSearchResults.FirstOrDefault());
	}

	public void RunAction3()
	{
		ApplyNameItem2(GpuSearchResults.FirstOrDefault());
	}

	public void ApplyNameItem(GeForceHelper.NameItem nameItem)
	{
		if (nameItem != null)
		{
			SelectedCpu = nameItem;
			IsCpuSearchOpen = false;
		}
	}

	public void ApplyNameItem2(GeForceHelper.NameItem nameItem)
	{
		if (nameItem != null)
		{
			SelectedGpu = nameItem;
			IsGpuSearchOpen = false;
		}
	}

	private void RunAction4()
	{
		ref string cpuSearchText = ref _cpuSearchText;
		GeForceHelper.NameItem selectedCpu = SelectedCpu;
		string text;
		if (selectedCpu != null)
		{
			text = selectedCpu.Name;
			if (text != null)
			{
				goto IL_0028;
			}
		}
		text = string.Empty;
		goto IL_0028;
		IL_0028:
		RunActionString(ref cpuSearchText, "CpuSearchText", text);
	}

	private void RunAction5()
	{
		ref string gpuSearchText = ref _gpuSearchText;
		GeForceHelper.NameItem selectedGpu = SelectedGpu;
		string text;
		if (selectedGpu != null)
		{
			text = selectedGpu.Name;
			if (text != null)
			{
				goto IL_0028;
			}
		}
		text = string.Empty;
		goto IL_0028;
		IL_0028:
		RunActionString(ref gpuSearchText, "GpuSearchText", text);
	}

	private void RunActionString(ref string value, string text, string text2)
	{
		_isEnabled2 = true;
		try
		{
			if (value != text2)
			{
				value = text2;
				OnPropertyChanged(text);
			}
		}
		finally
		{
			_isEnabled2 = false;
		}
	}

	private void RunAction6()
	{
		ResetState(CpuSearchResults, ResolveNameItem(_list3, CpuSearchText));
	}

	private void RunAction7()
	{
		ResetState(GpuSearchResults, ResolveNameItem(_list4, GpuSearchText));
	}

	private static void ResetState(ObservableCollection<GeForceHelper.NameItem> observableCollection, IEnumerable<GeForceHelper.NameItem> items)
	{
		observableCollection.Clear();
		foreach (GeForceHelper.NameItem item in items)
		{
			observableCollection.Add(item);
		}
	}

	private static IEnumerable<GeForceHelper.NameItem> ResolveNameItem(List<NameItem> items, string text)
	{
		string text2 = IsAlphanumeric(text);
		if (string.IsNullOrWhiteSpace(text2))
		{
			return items.Take(120).Select((NameItem nameItem17) => nameItem17.GetNameItem()).ToList();
		}
		return items.Select((NameItem nameItem26) => new
		{
			Entry = nameItem26,
			Score = CalculateValue(nameItem26, text2)
		}).Where(input18 => input18.Score < int.MaxValue).OrderBy(input19 => input19.Score)
			.ThenBy(input20 => input20.Entry.Name)
			.Take(120)
			.Select(input21 => input21.Entry.GetNameItem())
			.ToList();
	}

	private static List<NameItem> ResolveNameItem2(IEnumerable<GeForceHelper.NameItem> items)
	{
		return items.Select((GeForceHelper.NameItem nameItem22) => new NameItem(nameItem22)).OrderBy((NameItem nameItem23) => nameItem23.Name).ToList();
	}

	private static int CalculateValue(NameItem nameItem, string text)
	{
		if (nameItem.GetText() == text)
		{
			return 0;
		}
		if (nameItem.GetText().StartsWith(text, StringComparison.Ordinal))
		{
			return 1;
		}
		if (nameItem.GetString().Any((string value12) => value12.StartsWith(text, StringComparison.Ordinal)))
		{
			return 10;
		}
		int num = nameItem.GetText().IndexOf(text, StringComparison.Ordinal);
		if (num >= 0)
		{
			return 30 + num;
		}
		int num2 = CalculateValueString(nameItem.GetString(), text);
		if (num2 < int.MaxValue)
		{
			return 100 + num2;
		}
		return int.MaxValue;
	}

	private static int CalculateValueString(string[] values, string text)
	{
		if (text.Length < 2)
		{
			return int.MaxValue;
		}
		int num = Math.Max(1, text.Length / 3);
		int num2 = int.MaxValue;
		foreach (string text2 in values)
		{
			if (Math.Abs(text2.Length - text.Length) <= num)
			{
				int num3 = CalculateValue2(text2, text);
				if (num3 < num2)
				{
					num2 = num3;
				}
			}
		}
		if (num2 > num)
		{
			return int.MaxValue;
		}
		return num2;
	}

	private static string IsAlphanumeric(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return string.Empty;
		}
		StringBuilder stringBuilder = new StringBuilder(value.Length);
		bool flag = true;
		string text = value.ToLowerInvariant();
		foreach (char c in text)
		{
			if (char.IsLetterOrDigit(c))
			{
				stringBuilder.Append(c);
				flag = false;
			}
			else if (!flag)
			{
				stringBuilder.Append(' ');
				flag = true;
			}
		}
		return stringBuilder.ToString().Trim();
	}

	private static int CalculateValue2(string value, string text)
	{
		if (string.IsNullOrEmpty(value))
		{
			if (!string.IsNullOrEmpty(text))
			{
				return text.Length;
			}
			return 0;
		}
		if (string.IsNullOrEmpty(text))
		{
			return value.Length;
		}
		int[,] array = new int[value.Length + 1, text.Length + 1];
		for (int i = 0; i <= value.Length; i++)
		{
			array[i, 0] = i;
		}
		for (int j = 0; j <= text.Length; j++)
		{
			array[0, j] = j;
		}
		for (int k = 1; k <= value.Length; k++)
		{
			for (int l = 1; l <= text.Length; l++)
			{
				int num = ((value[k - 1] != text[l - 1]) ? 1 : 0);
				int val = array[k - 1, l] + 1;
				int val2 = array[k, l - 1] + 1;
				int val3 = array[k - 1, l - 1] + num;
				array[k, l] = Math.Min(val, Math.Min(val2, val3));
				if (k > 1 && l > 1 && value[k - 1] == text[l - 2] && value[k - 2] == text[l - 1])
				{
					array[k, l] = Math.Min(array[k, l], array[k - 2, l - 2] + num);
				}
			}
		}
		return array[value.Length, text.Length];
	}

	private void ResetToCurrentSetup()
	{
		string value = FastHWUtilsService.ReadRegistryValue();
		string value2 = FastHWUtilsService.ReadRegistryValue2();
		string value3 = FastHWUtilsService.QueryWmi2();
		_isEnabled = true;
		SelectedCpu = ResolveNameItemString(value, _list) ?? CpuOptions.FirstOrDefault();
		SelectedGpu = ResolveNameItemString(value2, _list2) ?? GpuOptions.FirstOrDefault();
		var (num, num2) = ResolveValueTuple(value3, _count, _count2);
		if (!ValidateInt32(num, num2))
		{
			SelectedResolution = ResolutionPresets.First((WidthItem widthItem24) => widthItem24.GetFlag());
			RunActionInt32(num, num2);
		}
		_count = num;
		_count2 = num2;
		_isEnabled = false;
		RunAction9();
	}

	private void RunAction8()
	{
		if (!_isEnabled)
		{
			RunAction9();
		}
	}

	private void RunAction9()
	{
		if (SelectedCpu == null || SelectedGpu == null)
		{
			return;
		}
		AnalyzeFinished = false;
		try
		{
			string text = GetText();
			(int, int) tuple = GeForceHelper.ResolveValueTuple3(SelectedCpu.Score, SelectedGpu.Score, text);
			int item = tuple.Item1;
			int item2 = tuple.Item2;
			CoreController40 coreController = new CoreController40();
			coreController.SetNumber(item);
			coreController.SetNumberInt32(item2);
			coreController.SetText(SelectedCpu.Name);
			coreController.SetTextString(SelectedGpu.Name);
			coreController.SetText2(text);
			CoreController40 coreController2 = coreController;
			if (coreController2.GetNumber() > coreController2.GetNumber2())
			{
				BottleneckMainText = "CPU";
				BottleneckPercent = coreController2.GetNumber();
			}
			else if (coreController2.GetNumber() < coreController2.GetNumber2())
			{
				BottleneckMainText = "GPU";
				BottleneckPercent = coreController2.GetNumber2();
			}
			else
			{
				BottleneckMainText = "NO BOTTLENECK";
				BottleneckPercent = 0;
			}
			BottleneckComment = BoosterXCanNotCalculateBnHelper.FormatText(coreController2);
			BLToolTip = LocalizationService.GetString("BottleneckComment") + "\n\nCPU: " + coreController2.GetText() + "\nGPU: " + coreController2.GetText2() + "\nResolution: " + coreController2.GetText3();
			SelectionSummary = FormatText(text);
			AnimateLayout();
		}
		catch (Exception)
		{
			BottleneckMainText = LocalizationService.GetString("Unknown");
			BottleneckPercent = 0;
			BottleneckComment = LocalizationService.GetString("BoosterXCanNotCalculateBn");
		}
		finally
		{
			AnalyzeFinished = true;
		}
	}

	private void AnimateLayout()
	{
		if (_bottleneckCheckerPage != null)
		{
			string resourceKey = ((BottleneckPercent < 6) ? "AnimateLevelBackgroundGreen" : ((BottleneckPercent < 15) ? "AnimateLevelBackgroundYellow" : "AnimateLevelBackgroundRed"));
			if (_bottleneckCheckerPage.FindResource(resourceKey) is Storyboard storyboard)
			{
				storyboard.Begin(_bottleneckCheckerPage.SmoothBorderGradient);
			}
		}
	}

	private void RunAction10()
	{
		if (SelectedResolution != null)
		{
			RunActionInt32(SelectedResolution.Width, SelectedResolution.Height);
			if (!SelectedResolution.GetFlag())
			{
				_count = SelectedResolution.Width;
				_count2 = SelectedResolution.Height;
			}
		}
		if (!_isEnabled)
		{
			RunAction9();
		}
	}

	private void RunActionInt32(int value, int count)
	{
		_isEnabled = true;
		CustomWidth = ((value > 0) ? value.ToString() : string.Empty);
		CustomHeight = ((count > 0) ? count.ToString() : string.Empty);
		_isEnabled = false;
	}

	private void RunAction11()
	{
		if (int.TryParse(CustomWidth, out var result) && result > 0)
		{
			_count = result;
		}
		if (int.TryParse(CustomHeight, out var result2) && result2 > 0)
		{
			_count2 = result2;
		}
	}

	private string GetText()
	{
		if (IsCustomResolution)
		{
			int result;
			int num = ((!int.TryParse(CustomWidth, out result) || result <= 0) ? _count : result);
			int result2;
			int num2 = ((!int.TryParse(CustomHeight, out result2) || result2 <= 0) ? _count2 : result2);
			return $"{num}x{num2}";
		}
		if (SelectedResolution != null)
		{
			return $"{SelectedResolution.Width}x{SelectedResolution.Height}";
		}
		return $"{_count}x{_count2}";
	}

	private string FormatText(string value)
	{
		string[] obj = new string[11]
		{
			LocalizationService.GetString("CPU"),
			": ",
			null,
			null,
			null,
			null,
			null,
			null,
			null,
			null,
			null
		};
		GeForceHelper.NameItem selectedCpu = SelectedCpu;
		object obj2;
		if (selectedCpu != null)
		{
			obj2 = selectedCpu.Name;
			if (obj2 != null)
			{
				goto IL_0039;
			}
		}
		obj2 = "-";
		goto IL_0039;
		IL_0074:
		object obj3;
		obj[6] = (string)obj3;
		obj[7] = "\n";
		obj[8] = LocalizationService.GetString("BottleneckCheckerResolutionLabel");
		obj[9] = ": ";
		obj[10] = value;
		return string.Concat(obj);
		IL_0039:
		obj[2] = (string)obj2;
		obj[3] = "\n";
		obj[4] = LocalizationService.GetString("GPU");
		obj[5] = ": ";
		GeForceHelper.NameItem selectedGpu = SelectedGpu;
		if (selectedGpu != null)
		{
			obj3 = selectedGpu.Name;
			if (obj3 != null)
			{
				goto IL_0074;
			}
		}
		obj3 = "-";
		goto IL_0074;
	}

	private bool ValidateInt32(int value, int count)
	{
		WidthItem widthItem3 = ResolutionPresets.FirstOrDefault((WidthItem widthItem2) => !widthItem2.GetFlag() && widthItem2.Width == value && widthItem2.Height == count);
		if (widthItem3 != null)
		{
			SelectedResolution = widthItem3;
			return true;
		}
		return false;
	}

	private static GeForceHelper.NameItem ResolveNameItemString(string value, List<GeForceHelper.NameItem> items)
	{
		if (items != null && items.Count != 0)
		{
			try
			{
				return GeForceHelper.ResolveValueTuple2(value, items).Item1;
			}
			catch
			{
				return ByteHelper.Compute(items);
			}
		}
		return null;
	}

	private static (int, int) ResolveValueTuple(string value, int count, int count2)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return (count, count2);
		}
		string[] array = value.Replace('×', 'x').Split(new char[2] { 'x', 'X' }, StringSplitOptions.RemoveEmptyEntries);
		if (array.Length < 2)
		{
			return (count, count2);
		}
		string s = FormatTextString(array[0]);
		string s2 = FormatTextString(array[1]);
		if (int.TryParse(s, out var result) && int.TryParse(s2, out var result2) && result > 0 && result2 > 0)
		{
			return (result, result2);
		}
		return (count, count2);
	}

	private static string FormatTextString(string value)
	{
		if (string.IsNullOrEmpty(value))
		{
			return string.Empty;
		}
		return new string(value.Where(char.IsDigit).ToArray());
	}

	private IEnumerable<WidthItem> CreateWidthItem()
	{
		yield return new WidthItem("BottleneckCheckerPresetFullHD", 1920, 1080);
		yield return new WidthItem("BottleneckCheckerPreset1440p", 2560, 1440);
		yield return new WidthItem("BottleneckCheckerPreset4K", 3840, 2160);
		yield return new WidthItem("BottleneckCheckerPresetUltrawide", 3440, 1440);
		yield return new WidthItem("BottleneckCheckerPreset5K", 5120, 2880);
		yield return new WidthItem("BottleneckCheckerPresetCustom", _count, _count2, flag3: true);
	}

	private void RunAction12()
	{
		RunAction4();
		RunAction8();
	}

	private void RunAction13()
	{
		RunAction5();
		RunAction8();
	}

	private void SetIsCpuSearchOpen3()
	{
		if (!_isEnabled2)
		{
			RunAction6();
			IsCpuSearchOpen = true;
		}
	}

	private void SetIsGpuSearchOpen3()
	{
		if (!_isEnabled2)
		{
			RunAction7();
			IsGpuSearchOpen = true;
		}
	}

	private void RunAction14()
	{
		if (!_isCpuSearchOpen)
		{
			RunAction4();
		}
	}

	private void RunAction15()
	{
		if (!_isGpuSearchOpen)
		{
			RunAction5();
		}
	}

	private void RunAction16()
	{
		if (!_isEnabled && IsCustomResolution)
		{
			RunAction11();
			RunAction9();
		}
	}

	private void RunAction17()
	{
		if (!_isEnabled && IsCustomResolution)
		{
			RunAction11();
			RunAction9();
		}
	}

	private void ExecuteResetToCurrentSetup(object value)
	{
		ResetToCurrentSetup();
	}
}
