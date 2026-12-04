using System;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Media;
using BoosterX.Modules.Common.Utils.UI;

namespace BoosterX.Core;

internal sealed class SecondaryTextModel2 : ObservableViewModelBase
{
	private readonly string _name;

	private int _count;

	private string _secondaryText;

	private SolidColorBrush _secondaryColor = VisualUtils.mainColor3;

	private double _secondaryOpacity = 1.0;

	private readonly HistoryService _historyService;

	public string Name => GetHistoryService().Name;

	public string SecondaryText
	{
		get
		{
			return _secondaryText;
		}
		private set
		{
			SetProperty(ref _secondaryText, value, "SecondaryText", null, Array.Empty<string>());
		}
	}

	public SolidColorBrush SecondaryColor
	{
		get
		{
			return _secondaryColor;
		}
		private set
		{
			SetProperty(ref _secondaryColor, value, "SecondaryColor", null, Array.Empty<string>());
		}
	}

	public double SecondaryOpacity
	{
		get
		{
			return _secondaryOpacity;
		}
		private set
		{
			SetProperty(ref _secondaryOpacity, value, "SecondaryOpacity", null, Array.Empty<string>());
		}
	}

	public SecondaryTextModel2(HistoryService historyService)
	{
		_historyService = historyService;
		_name = historyService.DateCreated;
		_secondaryText = _name;
	}

	internal HistoryService GetHistoryService()
	{
		return _historyService;
	}

	internal async Task UpdateAsyncString(string value, SolidColorBrush brush)
	{
		int num = Interlocked.Increment(ref _count);
		if (!(await IsValidDoubleAsync(0.0, num)))
		{
			return;
		}
		SecondaryText = value;
		SecondaryColor = brush;
		if (await IsValidDoubleAsync(1.0, num))
		{
			await Task.Delay(1500);
			if (num == Volatile.Read(ref _count) && await IsValidDoubleAsync(0.0, num))
			{
				SecondaryText = _name;
				SecondaryColor = VisualUtils.mainColor3;
				await IsValidDoubleAsync(1.0, num);
			}
		}
	}

	private async Task<bool> IsValidDoubleAsync(double value, int count)
	{
		double secondaryOpacity = SecondaryOpacity;
		double num = (value - secondaryOpacity) / 5.0;
		int num2 = 1;
		while (true)
		{
			if (num2 <= 5)
			{
				if (count != Volatile.Read(ref _count))
				{
					break;
				}
				SecondaryOpacity = ((num2 == 5) ? value : (secondaryOpacity + num * (double)num2));
				await Task.Delay(20);
				num2++;
				continue;
			}
			return true;
		}
		return false;
	}
}
