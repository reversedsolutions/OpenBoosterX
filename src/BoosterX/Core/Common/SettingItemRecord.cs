using System.Collections.Generic;
using System.Linq;
using BoosterX.Modules.Tweaking.Modules.Nvidia;
using BoosterX.UI;

namespace BoosterX.Core;

public struct SettingItemRecord
{
	private BoosterX.Modules.Tweaking.Modules.Nvidia.DescriptionModel _descriptionModel;

	public SettingTextLocModel SettingItem { get; set; }

	public List<IValueModel2> Values
	{
		get
		{
			List<IValueModel2> list = new List<IValueModel2>(GetDescriptionModel().Values);
			object state = SettingItem.Value;
			IValueModel2 valueModel23 = list.FirstOrDefault((IValueModel2 valueModel22) => valueModel22.Compute().ToString() == state.ToString());
			if (valueModel23 == null)
			{
				BoosterX.Core.ValueModel2<string> valueModel24 = new BoosterX.Core.ValueModel2<string>(CustomSettingsMode.CustomSettings);
				valueModel24.SetText("[ NONE ]");
				list.Insert(0, valueModel24);
				CurrentValue = list.First();
			}
			else
			{
				CurrentValue = valueModel23;
			}
			return list;
		}
	}

	public IValueModel2 CurrentValue { get; private set; }

	public readonly BoosterX.Modules.Tweaking.Modules.Nvidia.DescriptionModel GetDescriptionModel()
	{
		return _descriptionModel;
	}

	public void SetDescriptionModel(BoosterX.Modules.Tweaking.Modules.Nvidia.DescriptionModel descriptionModel)
	{
		_descriptionModel = descriptionModel;
	}

	public string GetText()
	{
		if (string.IsNullOrEmpty(SettingItem.GetText4()))
		{
			return "Unknown";
		}
		return SettingItem.GetText4();
	}
}
