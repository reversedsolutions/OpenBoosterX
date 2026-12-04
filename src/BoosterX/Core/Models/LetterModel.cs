using System;

namespace BoosterX.Core;

public sealed class LetterModel : ObservableViewModelBase
{
	private string _letter;

	private string _type;

	private string _freeSize;

	private string _pFEnabled;

	private string _pFRecommended;

	public string Letter
	{
		get
		{
			return _letter;
		}
		set
		{
			SetProperty(ref _letter, value, "Letter", null, Array.Empty<string>());
		}
	}

	public string Type
	{
		get
		{
			return _type;
		}
		set
		{
			SetProperty(ref _type, value, "Type", null, Array.Empty<string>());
		}
	}

	public string FreeSize
	{
		get
		{
			return _freeSize;
		}
		set
		{
			SetProperty(ref _freeSize, value, "FreeSize", null, Array.Empty<string>());
		}
	}

	public string PFEnabled
	{
		get
		{
			return _pFEnabled;
		}
		set
		{
			SetProperty(ref _pFEnabled, value, "PFEnabled", null, Array.Empty<string>());
		}
	}

	public string PFRecommended
	{
		get
		{
			return _pFRecommended;
		}
		set
		{
			SetProperty(ref _pFRecommended, value, "PFRecommended", null, Array.Empty<string>());
		}
	}
}
