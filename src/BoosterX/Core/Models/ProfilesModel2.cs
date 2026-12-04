using System.Collections.Generic;
using BoosterX.Modules.AppFeatures.Modules.Cs2;
using BoosterX.Modules.Common.Utils.GameFinder;

namespace BoosterX.Core;

internal sealed class ProfilesModel2 : ObservableViewModelBase
{
	private List<ProfileVMService> _profiles;

	private ProfileVMService _profileVMService;

	public List<ProfileVMService> Profiles
	{
		get
		{
			if (_profiles != null)
			{
				return _profiles;
			}
			List<ProfileVMService> list = new List<ProfileVMService>();
			foreach (KeyValuePair<string, string> item in BoosterX.Modules.Common.Utils.GameFinder.RegistryService2.GetInstance().GetDictionary())
			{
				list.Add(new ProfileVMService(item));
			}
			_profiles = list;
			return _profiles;
		}
	}

	public ProfileVMService SelectedProfile
	{
		get
		{
			if (GetProfileVMService() == null)
			{
				SetProfileVMService(Profiles[0]);
				OnPropertyChanged("SelectedProfile");
			}
			return GetProfileVMService();
		}
		set
		{
			SetProfileVMService(value);
			OnPropertyChanged("SelectedProfile");
		}
	}

	private ProfileVMService GetProfileVMService()
	{
		return _profileVMService;
	}

	private void SetProfileVMService(ProfileVMService profileVMService)
	{
		_profileVMService = profileVMService;
	}
}
