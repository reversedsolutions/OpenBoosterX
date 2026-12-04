using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace BoosterX.Core;

internal sealed class ServicesModel
{
	private string _text;

	private ObservableCollection<WinServiceWrapperViewModelService> _observableCollection;

	public string Name { get; set; }

	public List<string> Services { get; set; }

	public string GetText()
	{
		return _text;
	}

	public void SetText(string value)
	{
		_text = value;
	}

	public ObservableCollection<WinServiceWrapperViewModelService> GetObservableCollection()
	{
		return _observableCollection;
	}

	public void SetObservableCollection(ObservableCollection<WinServiceWrapperViewModelService> observableCollection)
	{
		_observableCollection = observableCollection;
	}
}
