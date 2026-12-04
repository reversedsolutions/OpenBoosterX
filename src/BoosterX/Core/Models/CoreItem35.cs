using System;
using System.Collections.Generic;
using System.IO;
using BoosterX.Modules.AppFeatures.Modules.Cs2;
using BoosterX.Modules.Common.Utils.GameFinder;
using Material.Icons;

namespace BoosterX.Core;

internal sealed class CoreItem35
{
	public sealed class NameItem : ObservableViewModelBase
	{
		public bool IsChecked2 = true;

		private MaterialIconKind _materialIconKind;

		public string _Name { get; set; }

		public string Name
		{
			get
			{
				return LocalizationService.GetString(_Name);
			}
			set
			{
				_Name = value;
				OnPropertyChanged("Name");
			}
		}

		public string Description => LocalizationService.GetString(_Name + "Desc");

		public bool _IsChecked { get; set; }

		public bool IsChecked
		{
			get
			{
				return _IsChecked;
			}
			set
			{
				_IsChecked = value;
				OnPropertyChanged("IsChecked");
				if (IsChecked2)
				{
					IsChecked2 = false;
				}
				else if (value)
				{
					Checked();
				}
				else
				{
					Unchecked();
				}
			}
		}

		public Action Checked { get; set; }

		public Action Unchecked { get; set; }

		public Func<bool> Checker
		{
			set
			{
				SetIsChecked(value);
			}
		}

		public MaterialIconKind Icon
		{
			get
			{
				return GetMaterialIconKind();
			}
			set
			{
				SetMaterialIconKind(value);
				OnPropertyChanged("Icon");
			}
		}

		public void SetIsChecked(Func<bool> selector)
		{
			IsChecked = !selector();
		}

		private MaterialIconKind GetMaterialIconKind()
		{
			return _materialIconKind;
		}

		private void SetMaterialIconKind(MaterialIconKind materialIconKind)
		{
			_materialIconKind = materialIconKind;
		}
	}

	public static List<NameItem> GetNameItem()
	{
		return new List<NameItem>
		{
			new NameItem
			{
				Name = "Panorama",
				Icon = MaterialIconKind.PanoramaHorizontalOutline,
				Checker = () => Directory.Exists(BoosterX.Modules.Common.Utils.GameFinder.RegistryService2.GetInstance().GetText2() + "\\game\\csgo\\panorama\\fonts") && Directory.Exists(BoosterX.Modules.Common.Utils.GameFinder.RegistryService2.GetInstance().GetText2() + "\\game\\csgo\\panorama\\videos"),
				Unchecked = delegate
				{
					try
					{
						FileUtilsService.RunAction(FileUtilsService.FormatTextString(BoosterX.Modules.Common.Utils.GameFinder.RegistryService2.GetInstance().GetText2() + "\\game\\csgo\\panorama", "fonts"), "fonts");
						FileUtilsService.RunAction(FileUtilsService.FormatTextString(BoosterX.Modules.Common.Utils.GameFinder.RegistryService2.GetInstance().GetText2() + "\\game\\csgo\\panorama", "videos"), "videos");
					}
					catch (Exception exception5)
					{
						AppLogger.WarnString("Failed to restore panorama fonts/videos folders", exception5);
					}
				},
				Checked = delegate
				{
					try
					{
						foreach (ProfileVMService profile in new ProfilesModel().Profiles)
						{
							NameModel23 nameModel = new NameModel23(profile);
							nameModel.Param = "-novid";
							nameModel.RunAction2();
						}
					}
					catch (Exception exception)
					{
						AppLogger.WarnString("Failed to set -novid launch option for profiles", exception);
					}
					try
					{
						FileUtilsService.RunAction(BoosterX.Modules.Common.Utils.GameFinder.RegistryService2.GetInstance().GetText2() + "\\game\\csgo\\panorama\\fonts", "fonts_");
						FileUtilsService.RunAction(BoosterX.Modules.Common.Utils.GameFinder.RegistryService2.GetInstance().GetText2() + "\\game\\csgo\\panorama\\videos", "videos_");
					}
					catch
					{
						try
						{
							Directory.Delete(BoosterX.Modules.Common.Utils.GameFinder.RegistryService2.GetInstance().GetText2() + "\\game\\csgo\\panorama\\fonts_", recursive: true);
						}
						catch (Exception exception2)
						{
							AppLogger.WarnString("Failed to delete panorama fonts_ folder", exception2);
						}
						try
						{
							Directory.Delete(BoosterX.Modules.Common.Utils.GameFinder.RegistryService2.GetInstance().GetText2() + "\\game\\csgo\\panorama\\videos_", recursive: true);
						}
						catch (Exception exception3)
						{
							AppLogger.WarnString("Failed to delete panorama videos_ folder", exception3);
						}
						try
						{
							FileUtilsService.RunAction(BoosterX.Modules.Common.Utils.GameFinder.RegistryService2.GetInstance().GetText2() + "\\game\\csgo\\panorama\\fonts", "fonts_");
							FileUtilsService.RunAction(BoosterX.Modules.Common.Utils.GameFinder.RegistryService2.GetInstance().GetText2() + "\\game\\csgo\\panorama\\videos", "videos_");
						}
						catch (Exception exception4)
						{
							AppLogger.WarnString("Failed to rename panorama fonts/videos folders on second attempt", exception4);
						}
					}
				}
			}
		};
	}
}
