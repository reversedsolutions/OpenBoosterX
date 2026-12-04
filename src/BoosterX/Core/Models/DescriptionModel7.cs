using System;
using System.Windows.Media;
using BoosterX.Modules.PcBenchmark.Community;

namespace BoosterX.Core;

internal sealed class DescriptionModel7 : ObservableViewModelBase
{
	private CommunityBadge _communityBadge;

	private bool _selected;

	public string Name => GetCommunityBadge().Name;

	public string Description => GetCommunityBadge().Name + (string.IsNullOrEmpty(GetCommunityBadge().Description) ? string.Empty : (" · " + GetCommunityBadge().Description));

	public ImageSource Icon { get; set; }

	public string Color => GetCommunityBadge().Color;

	public bool Selected
	{
		get
		{
			return _selected;
		}
		set
		{
			SetProperty(ref _selected, value, "Selected", null, Array.Empty<string>());
		}
	}

	internal CommunityBadge GetCommunityBadge()
	{
		return _communityBadge;
	}

	internal void SetCommunityBadge(CommunityBadge communityBadge)
	{
		_communityBadge = communityBadge;
	}
}
