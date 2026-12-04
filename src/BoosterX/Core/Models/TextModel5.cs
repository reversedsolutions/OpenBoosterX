using System.Windows;

namespace BoosterX.Core;

internal sealed class TextModel5 : ObservableViewModelBase
{
	public string Text { get; set; } = string.Empty;


	public string PathText { get; set; } = string.Empty;


	public string DetailsText
	{
		get
		{
			if (!string.IsNullOrWhiteSpace(PathText))
			{
				return Text + "\n" + PathText;
			}
			return Text;
		}
	}

	public Visibility PathVisibility
	{
		get
		{
			if (!string.IsNullOrWhiteSpace(PathText))
			{
				return Visibility.Visible;
			}
			return Visibility.Collapsed;
		}
	}

	public string OpenPath { get; set; } = string.Empty;


	public TweakingStateOption OpenTargetKind { get; set; }

	public RelayCommand OpenCommand { get; set; }

	public Visibility OpenVisibility
	{
		get
		{
			if (OpenTargetKind != 0)
			{
				return Visibility.Visible;
			}
			return Visibility.Collapsed;
		}
	}
}
