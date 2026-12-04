using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;
using Material.Icons;

namespace BoosterX.Core;

public sealed class ModelModel : ObservableViewModelBase
{
	public IsEnabledModel2 Model { get; }

	public MaterialIconKind Icon { get; set; }

	public string Name => Model.Name;

	public ObservableCollection<IsSelectedDefaultModel> Settings { get; }

	public ICommand ApplyCommand { get; }

	public ModelModel(IsEnabledModel2 isEnabledModel2)
	{
		Model = isEnabledModel2;
		RunActionString(isEnabledModel2.GetText4());
		Settings = new ObservableCollection<IsSelectedDefaultModel>(isEnabledModel2.GetList().Select((KeyModel3 keyModel34) => new IsSelectedDefaultModel(keyModel34, isEnabledModel2)));
	}

	private async void RunActionString(string value)
	{
		await Task.Run(delegate
		{
			MaterialIconKind icon = MaterialIconKind.Network;
			try
			{
				if (value != null && value != string.Empty && value != "CHANGE")
				{
					string text = string.Empty;
					value.Split('-').ToList().ForEach(delegate(string value2)
					{
						text += StringExtensions.FormatText2(value2);
					});
					if (Enum.TryParse<MaterialIconKind>(text, out var result))
					{
						icon = result;
					}
				}
			}
			catch (Exception exception)
			{
				AppLogger.WarnString("Failed to parse icon path: " + value, exception);
			}
			Icon = icon;
			OnPropertyChanged("Icon");
		});
	}
}
