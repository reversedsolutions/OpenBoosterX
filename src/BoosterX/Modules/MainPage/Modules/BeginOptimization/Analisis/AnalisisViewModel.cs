using System;
using System.Threading.Tasks;
using System.Windows.Media.Animation;
using BoosterX.Core;

namespace BoosterX.Modules.MainPage.Modules.BeginOptimization.Analisis;

public sealed class AnalisisViewModel : ObservableViewModelBase
{
	private bool _analyzeFinished;

	private int _bottleneckPercent;

	private string _bottleneckMainText = LocalizationService.GetString("Loading");

	private string _bLToolTip = LocalizationService.GetString("Loading");

	private string _bottleneckComment = LocalizationService.GetString("Loading");

	private int _boostEstimate;

	private string _boostEstimateComment = LocalizationService.GetString("Loading");

	private string _boostEstimatePercent = "0%";

	private int _privacyPercent;

	private string _privacyComment;

	private int _futureProofPercent;

	private string _futureProofComment;

	private int _performanceOverSecurity;

	private int _optimizationLevel;

	private string _performanceOverSecurityComment;

	private AnalisisPage _analisisPage;

	private bool _isEnabled;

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

	public int BoostEstimate
	{
		get
		{
			return _boostEstimate;
		}
		set
		{
			SetProperty(ref _boostEstimate, value, "BoostEstimate", null, Array.Empty<string>());
		}
	}

	public string BoostEstimateComment
	{
		get
		{
			return _boostEstimateComment;
		}
		set
		{
			SetProperty(ref _boostEstimateComment, value, "BoostEstimateComment", null, Array.Empty<string>());
		}
	}

	public string BoostEstimatePercent
	{
		get
		{
			return _boostEstimatePercent;
		}
		set
		{
			SetProperty(ref _boostEstimatePercent, value, "BoostEstimatePercent", null, Array.Empty<string>());
		}
	}

	public int PrivacyPercent
	{
		get
		{
			return _privacyPercent;
		}
		set
		{
			SetProperty(ref _privacyPercent, value, "PrivacyPercent", null, Array.Empty<string>());
		}
	}

	public string PrivacyComment
	{
		get
		{
			return _privacyComment;
		}
		set
		{
			SetProperty(ref _privacyComment, value, "PrivacyComment", null, Array.Empty<string>());
		}
	}

	public int FutureProofPercent
	{
		get
		{
			return _futureProofPercent;
		}
		set
		{
			SetProperty(ref _futureProofPercent, value, "FutureProofPercent", null, Array.Empty<string>());
		}
	}

	public string FutureProofComment
	{
		get
		{
			return _futureProofComment;
		}
		set
		{
			SetProperty(ref _futureProofComment, value, "FutureProofComment", null, Array.Empty<string>());
		}
	}

	public int PerformanceOverSecurity
	{
		get
		{
			return _performanceOverSecurity;
		}
		set
		{
			SetProperty(ref _performanceOverSecurity, value, "PerformanceOverSecurity", null, Array.Empty<string>());
		}
	}

	public int OptimizationLevel
	{
		get
		{
			return _optimizationLevel;
		}
		set
		{
			SetProperty(ref _optimizationLevel, value, "OptimizationLevel", null, Array.Empty<string>());
		}
	}

	public string PerformanceOverSecurityComment
	{
		get
		{
			return _performanceOverSecurityComment;
		}
		set
		{
			SetProperty(ref _performanceOverSecurityComment, value, "PerformanceOverSecurityComment", null, Array.Empty<string>());
		}
	}

	public AnalisisViewModel(AnalisisPage analisisPage)
	{
		_analisisPage = analisisPage;
	}

	public async void RunAction2()
	{
		if (_isEnabled)
		{
			return;
		}
		_isEnabled = true;
		AnalyzeFinished = false;
		try
		{
			OptimizationLevelModel optimizationLevelModel = await FontCacheService.CreateOptimizationLevelModelAsync();
			if (optimizationLevelModel.GetNumber() > optimizationLevelModel.GetNumber2())
			{
				BottleneckMainText = "CPU";
				BottleneckPercent = optimizationLevelModel.GetNumber();
			}
			else if (optimizationLevelModel.GetNumber() < optimizationLevelModel.GetNumber2())
			{
				BottleneckMainText = "GPU";
				BottleneckPercent = optimizationLevelModel.GetNumber2();
			}
			else
			{
				BottleneckMainText = "NO BOTTLENECK";
				BottleneckPercent = 0;
			}
			if (_analisisPage.IsLoaded)
			{
				AnimateLayout();
			}
			BLToolTip = LocalizationService.GetString("BottleneckComment") + "\n\nCPU: " + optimizationLevelModel.GetText() + "\nGPU: " + optimizationLevelModel.GetText2() + "\nResolution: " + optimizationLevelModel.GetText3();
			BoostEstimate = optimizationLevelModel.GetNumber3();
			BoostEstimateComment = optimizationLevelModel.BoostEstimateComment;
			RunAction3();
			BottleneckComment = optimizationLevelModel.GetText4();
			FutureProofPercent = optimizationLevelModel.FutureProofPercent;
			PrivacyPercent = optimizationLevelModel.PrivacyPercent;
			OptimizationLevel = optimizationLevelModel.OptimizationLevel;
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("Failed to load system analisis", exception);
		}
		finally
		{
			_isEnabled = false;
			AnalyzeFinished = true;
		}
	}

	private void AnimateLayout()
	{
		if (BottleneckPercent < 6)
		{
			((Storyboard)_analisisPage.FindResource("AnimateLevelBackgroundGreen")).Begin(_analisisPage.SmoothBorderGradient);
		}
		else if (BottleneckPercent < 15)
		{
			((Storyboard)_analisisPage.FindResource("AnimateLevelBackgroundYellow")).Begin(_analisisPage.SmoothBorderGradient);
		}
		else
		{
			((Storyboard)_analisisPage.FindResource("AnimateLevelBackgroundRed")).Begin(_analisisPage.SmoothBorderGradient);
		}
	}

	private async void RunAction3()
	{
		int millisecondsDelay = 2500 / ((BoostEstimate <= 0) ? 1 : BoostEstimate);
		for (int i = 0; i <= BoostEstimate; i++)
		{
			BoostEstimatePercent = $"{i}%";
			await Task.Delay(millisecondsDelay);
		}
	}
}
